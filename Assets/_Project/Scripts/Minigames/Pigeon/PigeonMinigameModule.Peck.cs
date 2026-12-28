using MiniParty.Input;
using UnityEngine;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        void TickPeck(int slotIndex, float dt)
        {
            switch (_peckPhase[slotIndex])
            {
                case PeckPhase.Idle:
                    if (_spicyStunRemaining[slotIndex] > 0)
                    {
                        StartPeckForward(slotIndex, playSfx: false);
                        break;
                    }

                    if (BoothUsbSlotInput.WasPathPressed(slotIndex, SlotGamepad.Get(slotIndex), BoothUsbGamepadLayout.FaceA))
                        StartPeckForward(slotIndex, playSfx: true);
                    break;
                case PeckPhase.Forward:
                    _peckElapsed[slotIndex] += dt;
                    if (_peckElapsed[slotIndex] >= _peckClipDuration[slotIndex])
                    {
                        if (_spicyStunRemaining[slotIndex] <= 0)
                            ResolvePeckHit(slotIndex);
                        StartPeckReverse(slotIndex);
                    }

                    break;
                case PeckPhase.Reverse:
                    _peckElapsed[slotIndex] += dt;
                    if (_peckElapsed[slotIndex] >= _peckClipDuration[slotIndex])
                        OnPeckReverseEnded(slotIndex);
                    break;
            }
        }

        void StartPeckForward(int slotIndex, bool playSfx)
        {
            Animator anim = GetPeckAnimator(slotIndex);
            if (anim == null)
            {
                if (_spicyStunRemaining[slotIndex] > 0 || _spicyStunPending[slotIndex])
                    EndSpicyStun(slotIndex);
                return;
            }

            _peckPhase[slotIndex] = PeckPhase.Forward;
            _peckElapsed[slotIndex] = 0f;
            float speed = ResolvePeckAnimSpeed(slotIndex);
            anim.speed = speed;
            _peckClipDuration[slotIndex] = ResolvePeckDuration(anim) / speed;
            _peckFromRight[slotIndex] = IsCursorRightOfScreenCenter(slotIndex);

            SetPeckVisuals(slotIndex, pigeonOn: true, mouthOn: false);
            anim.Play(_peckFromRight[slotIndex] ? PeckRightForwardState : PeckForwardState, 0, 0f);
            anim.Update(0f);
            if (playSfx)
                PlayPeckAppearSfx();
        }

        void PlayFireSfx()
        {
            if (peckSfxSource == null || fireSfxClip == null)
                return;

            peckSfxSource.PlayOneShot(fireSfxClip);
        }

        void PlayPeckAppearSfx()
        {
            if (peckSfxSource == null || peckSfxClips == null)
                return;

            int available = 0;
            for (var i = 0; i < peckSfxClips.Length; i++)
            {
                if (peckSfxClips[i] != null)
                    available++;
            }

            if (available == 0)
                return;

            int pick = Random.Range(0, available);
            for (var i = 0; i < peckSfxClips.Length; i++)
            {
                if (peckSfxClips[i] == null)
                    continue;
                if (pick == 0)
                {
                    peckSfxSource.PlayOneShot(peckSfxClips[i]);
                    return;
                }

                pick--;
            }
        }

        void StartPeckReverse(int slotIndex)
        {
            Animator anim = GetPeckAnimator(slotIndex);
            if (anim == null)
            {
                EndPeck(slotIndex);
                return;
            }

            _peckPhase[slotIndex] = PeckPhase.Reverse;
            _peckElapsed[slotIndex] = 0f;
            anim.Play(_peckFromRight[slotIndex] ? PeckRightReverseState : PeckReverseState, 0, 0f);
            anim.Update(0f);
        }

        void OnPeckReverseEnded(int slotIndex)
        {
            if (_spicyStunPending[slotIndex])
            {
                _spicyStunPending[slotIndex] = false;
                BeginSpicyStun(slotIndex);
                return;
            }

            if (_spicyStunRemaining[slotIndex] > 0)
            {
                _spicyStunRemaining[slotIndex]--;
                if (_spicyStunRemaining[slotIndex] > 0)
                {
                    StartPeckForward(slotIndex, playSfx: false);
                    return;
                }

                EndSpicyStun(slotIndex);
                return;
            }

            EndPeck(slotIndex);
        }

        void BeginSpicyStun(int slotIndex)
        {
            int count = Mathf.Max(0, spicyStunPeckCount);
            _spicyStunRemaining[slotIndex] = count;
            SetMouth(slotIndex, false, RamenKind.Shin);
            SetFire(slotIndex, true);
            PlayFireSfx();

            GameObject pigeon = GetAt(peckPigeons, slotIndex);
            if (pigeon != null)
                pigeon.SetActive(true);

            if (count <= 0)
            {
                EndSpicyStun(slotIndex);
                return;
            }

            StartPeckForward(slotIndex, playSfx: false);
        }

        void EndSpicyStun(int slotIndex)
        {
            _spicyStunPending[slotIndex] = false;
            _spicyStunRemaining[slotIndex] = 0;
            SetFire(slotIndex, false);
            EndPeck(slotIndex);
        }

        void EndPeck(int slotIndex)
        {
            _peckPhase[slotIndex] = PeckPhase.Idle;
            _spicyStunPending[slotIndex] = false;
            _spicyStunRemaining[slotIndex] = 0;
            Animator anim = GetPeckAnimator(slotIndex);
            if (anim != null)
                anim.speed = 1f;
            SetPeckVisuals(slotIndex, pigeonOn: false, mouthOn: false);
            SetFire(slotIndex, false);
        }

        void ResolvePeckHit(int slotIndex)
        {
            CircleCollider2D cursorCol = GetPeckCursorCollider(slotIndex);
            if (cursorCol == null)
            {
                SetMouth(slotIndex, false, RamenKind.Shin);
                return;
            }

            var filter = new ContactFilter2D();
            filter.NoFilter();
            filter.useTriggers = true;
            int hits = cursorCol.OverlapCollider(filter, _peckOverlap);

            int bestIndex = -1;
            int bestOrder = int.MinValue;

            for (var h = 0; h < hits; h++)
            {
                Collider2D hit = _peckOverlap[h];
                if (hit == null)
                    continue;

                int pileIndex = FindFloorPileIndex(hit);
                if (pileIndex < 0)
                    continue;

                SpriteRenderer sr = _floorPiles[pileIndex].Sr;
                int order = sr != null ? sr.sortingOrder : 0;
                if (order >= bestOrder)
                {
                    bestOrder = order;
                    bestIndex = pileIndex;
                }
            }

            if (bestIndex < 0)
            {
                SetMouth(slotIndex, false, RamenKind.Shin);
                return;
            }

            FloorPile pile = _floorPiles[bestIndex];
            _floorPiles.RemoveAt(bestIndex);
            if (pile.Go != null)
                Destroy(pile.Go);

            int scoreBefore = _score[slotIndex];
            ApplyPileScore(slotIndex, pile.Kind);
            RefreshScoreLabel(slotIndex);
            if (_score[slotIndex] != scoreBefore)
                TriggerScoreShake(slotIndex);
            SetMouth(slotIndex, true, pile.Kind);
            if (pile.Kind == RamenKind.Bul)
                _spicyStunPending[slotIndex] = true;
        }

        /// <summary>운영자 부여. 면 더미 1개분 점수만 더하고 더미는 지우지 않는다.</summary>
        void TickOperatorScoreGrant(int slotIndex)
        {
            if (!OperatorScoreGrantInput.WasPressed(slotIndex))
                return;

            int scoreBefore = _score[slotIndex];
            _score[slotIndex] += Mathf.Max(0, scorePerPile);
            RefreshScoreLabel(slotIndex);
            if (_score[slotIndex] != scoreBefore)
                TriggerScoreShake(slotIndex);
        }

        void ApplyPileScore(int slotIndex, RamenKind kind)
        {
            if (kind == RamenKind.Bul)
            {
                int penalty = Mathf.Max(0, buldakPenaltyScore);
                _score[slotIndex] = Mathf.Max(0, _score[slotIndex] - penalty);
                return;
            }

            _score[slotIndex] += Mathf.Max(0, scorePerPile);
        }

        int FindFloorPileIndex(Collider2D col)
        {
            for (var i = 0; i < _floorPiles.Count; i++)
            {
                if (_floorPiles[i].Col == col)
                    return i;
            }

            return -1;
        }

        void SetPeckVisuals(int slotIndex, bool pigeonOn, bool mouthOn)
        {
            GameObject pigeon = GetAt(peckPigeons, slotIndex);
            if (pigeon != null)
                pigeon.SetActive(pigeonOn);

            SetMouth(slotIndex, mouthOn, RamenKind.Shin);
        }

        void SetFire(int slotIndex, bool on)
        {
            GameObject fire = GetAt(fireEffects, slotIndex);
            if (fire != null)
                fire.SetActive(on);
        }

        void SetMouth(int slotIndex, bool on, RamenKind kind)
        {
            GameObject shinMouth = GetAt(mouthNoodles, slotIndex);
            GameObject bulMouth = GetAt(mouthBulNoodles, slotIndex);
            bool shinOn = on && kind != RamenKind.Bul;
            bool bulOn = on && kind == RamenKind.Bul;

            if (shinMouth != null)
                shinMouth.SetActive(shinOn);
            if (bulMouth != null)
                bulMouth.SetActive(bulOn);
        }

        static GameObject GetAt(GameObject[] arr, int i)
        {
            if (arr == null || i < 0 || i >= arr.Length)
                return null;

            return arr[i];
        }

        Animator GetPeckAnimator(int slotIndex)
        {
            if (peckAnimators == null || slotIndex < 0 || slotIndex >= peckAnimators.Length)
                return null;

            return peckAnimators[slotIndex];
        }

        CircleCollider2D GetPeckCursorCollider(int slotIndex)
        {
            if (peckCursorColliders == null || slotIndex < 0 || slotIndex >= peckCursorColliders.Length)
                return null;

            return peckCursorColliders[slotIndex];
        }


        bool IsCursorRightOfScreenCenter(int slotIndex)
        {
            Transform cursor = GetCursor(slotIndex);
            if (cursor == null)
                return false;

            float mid = playCamera != null ? playCamera.transform.position.x : 0f;
            return cursor.position.x > mid;
        }

        float ResolvePeckAnimSpeed(int slotIndex)
        {
            float speed = peckSpeed > 0f ? peckSpeed : 1f;
            if (_spicyStunRemaining[slotIndex] <= 0)
                return speed;

            float scale = spicyStunPeckSpeedScale > 0f ? spicyStunPeckSpeedScale : 1f;
            return speed * scale;
        }

        float ResolvePeckDuration(Animator anim)
        {
            if (peckDuration > 0f)
                return peckDuration;

            RuntimeAnimatorController ctrl = anim.runtimeAnimatorController;
            if (ctrl != null)
            {
                AnimationClip[] clips = ctrl.animationClips;
                if (clips != null && clips.Length > 0 && clips[0] != null && clips[0].length > 0f)
                    return clips[0].length;
            }

            return DefaultPeckDuration;
        }
    }
}
