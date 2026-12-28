using UnityEngine;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        bool TryArmPour()
        {
            if (shinNoodlePrefab == null || bulNoodlePrefab == null ||
                cupNoodleShin == null || cupAnimatorShin == null || shinNoodlePosition == null ||
                cupNoodleBul == null || cupAnimatorBul == null || bulNoodlePosition == null)
            {
                Debug.LogError("[PigeonMinigameModule] shinNoodlePrefab / bulNoodlePrefab / cupNoodleShin / cupAnimatorShin / shinNoodlePosition / cupNoodleBul / cupAnimatorBul / bulNoodlePosition 을 Inspector에 연결하세요.");
                return false;
            }

            HideBothCups();
            if (soup != null)
                soup.SetActive(false);
            return true;
        }

        void TickPour(float dt)
        {
            if (!_pourArmed)
                return;

            for (var cupIndex = 0; cupIndex < PourCupCount; cupIndex++)
                TickCupPour(cupIndex, dt);
        }

        void TickCupPour(int cupIndex, float dt)
        {
            _pourElapsed[cupIndex] += dt;

            switch (_pourPhase[cupIndex])
            {
                case PourPhase.Forward:
                    if (_pourElapsed[cupIndex] >= _pourClipDuration[cupIndex])
                        FinishForwardAndBeginPileWave(cupIndex);
                    break;
                case PourPhase.Spawning:
                    TickPileWave(cupIndex);
                    break;
                case PourPhase.Reverse:
                    if (_pourElapsed[cupIndex] >= _pourClipDuration[cupIndex])
                        FinishReverseAndCooldown(cupIndex);
                    break;
                case PourPhase.Cooldown:
                    if (_pourElapsed[cupIndex] >= _pourDelayWait[cupIndex])
                        StartPourForward(cupIndex);
                    break;
            }
        }

        void StartPourDelay(int cupIndex, bool includeCooldown)
        {
            _pourPhase[cupIndex] = PourPhase.Cooldown;
            _pourElapsed[cupIndex] = 0f;
            float cooldown = includeCooldown ? Mathf.Max(0f, pourCooldown) : 0f;
            _pourDelayWait[cupIndex] = cooldown + NextPourStartDelay();
        }

        float NextPourStartDelay()
        {
            float min = pourStartDelayMinSeconds;
            float max = pourStartDelayMaxSeconds;
            if (min > max)
            {
                float swap = min;
                min = max;
                max = swap;
            }

            min = Mathf.Max(0f, min);
            max = Mathf.Max(min, max);
            return Random.Range(min, max);
        }

        void StartPourForward(int cupIndex)
        {
            RamenKind kind = KindFromCupIndex(cupIndex);
            _pourPhase[cupIndex] = PourPhase.Forward;
            _pourElapsed[cupIndex] = 0f;

            if (kind == RamenKind.Shin && soup != null)
                soup.SetActive(false);

            Animator anim = GetCupAnimator(kind);
            GameObject cup = GetCup(kind);
            Transform position = GetNoodlePosition(kind);
            if (anim == null || cup == null || position == null)
                return;

            PlaceNoodlePositionOnScreen(position);
            cup.SetActive(true);
            anim.Play(GetPourForwardState(kind), 0, 0f);
            anim.Update(0f);
            _pourClipDuration[cupIndex] = ResolveCupPourDuration(anim, kind);
            PlayPourSfx();
        }

        void PlayPourSfx()
        {
            if (peckSfxSource == null || pourSfxClip == null)
                return;

            peckSfxSource.PlayOneShot(pourSfxClip);
        }

        void FinishForwardAndBeginPileWave(int cupIndex)
        {
            PreparePileWave(cupIndex);
            _pourPhase[cupIndex] = PourPhase.Spawning;
            _pourElapsed[cupIndex] = 0f;
            if (_pourJitterCount[cupIndex] > 0 && KindFromCupIndex(cupIndex) == RamenKind.Shin)
                PlaySoupOnce();
            SpawnNextPile(cupIndex);
            if (_pourJitterIndex[cupIndex] >= _pourJitterCount[cupIndex])
                StartPourReverse(cupIndex);
        }

        void TickPileWave(int cupIndex)
        {
            if (_pourJitterIndex[cupIndex] >= _pourJitterCount[cupIndex])
            {
                StartPourReverse(cupIndex);
                return;
            }

            float stagger = Mathf.Max(0f, pileSpawnStagger);
            if (stagger <= 0f)
            {
                while (_pourJitterIndex[cupIndex] < _pourJitterCount[cupIndex])
                    SpawnNextPile(cupIndex);
                StartPourReverse(cupIndex);
                return;
            }

            if (_pourElapsed[cupIndex] < stagger)
                return;

            _pourElapsed[cupIndex] = 0f;
            SpawnNextPile(cupIndex);
            if (_pourJitterIndex[cupIndex] >= _pourJitterCount[cupIndex])
                StartPourReverse(cupIndex);
        }

        void PlaySoupOnce()
        {
            if (soup != null)
                soup.SetActive(true);

            if (soupAnimator == null)
                return;

            soupAnimator.Play(SoupPlayState, 0, 0f);
            soupAnimator.Update(0f);
        }

        void StartPourReverse(int cupIndex)
        {
            _pourPhase[cupIndex] = PourPhase.Reverse;
            _pourElapsed[cupIndex] = 0f;
            RamenKind kind = KindFromCupIndex(cupIndex);
            Animator anim = GetCupAnimator(kind);
            if (anim == null)
            {
                FinishReverseAndCooldown(cupIndex);
                return;
            }

            anim.Play(GetPourReverseState(kind), 0, 0f);
            anim.Update(0f);
        }

        void FinishReverseAndCooldown(int cupIndex)
        {
            GameObject cup = GetCup(KindFromCupIndex(cupIndex));
            if (cup != null)
                cup.SetActive(false);
            StartPourDelay(cupIndex, includeCooldown: true);
        }

        float ResolveCupPourDuration(Animator anim, RamenKind kind)
        {
            if (cupPourDuration > 0f)
                return cupPourDuration;

            float length = DefaultCupPourDuration;
            if (anim != null)
            {
                RuntimeAnimatorController ctrl = anim.runtimeAnimatorController;
                if (ctrl != null)
                {
                    AnimationClip[] clips = ctrl.animationClips;
                    if (clips != null)
                    {
                        string clipName = kind == RamenKind.Bul ? BulPourForwardState : ShinPourForwardState;
                        bool found = false;
                        for (var i = 0; i < clips.Length; i++)
                        {
                            if (clips[i] != null && clips[i].name == clipName && clips[i].length > 0f)
                            {
                                length = clips[i].length;
                                found = true;
                                break;
                            }
                        }

                        if (!found && clips.Length > 0 && clips[0] != null && clips[0].length > 0f)
                            length = clips[0].length;
                    }
                }
            }

            float speed = 1f;
            if (anim != null)
            {
                speed = Mathf.Abs(anim.GetCurrentAnimatorStateInfo(0).speed);
                if (speed < 0.0001f)
                    speed = Mathf.Abs(anim.speed);
                if (speed < 0.0001f)
                    speed = 1f;
            }

            return length / speed;
        }

        void PlaceNoodlePositionOnScreen(Transform position)
        {
            if (position == null || playCamera == null || !playCamera.orthographic)
                return;

            float h = playCamera.orthographicSize;
            float w = h * playCamera.aspect;
            Vector3 cam = playCamera.transform.position;
            Vector3 p = position.position;
            p.x = Random.Range(cam.x - w, cam.x + w);
            p.y = Random.Range(cam.y - h, cam.y + h);
            position.position = p;
        }

        void PreparePileWave(int cupIndex)
        {
            int count = Mathf.Max(0, pilesPerPour);
            float radius = Mathf.Max(0f, spawnJitterRadius);

            if (_pourJitters[cupIndex] == null || _pourJitters[cupIndex].Length < count)
                _pourJitters[cupIndex] = new Vector2[Mathf.Max(count, 1)];

            _pourJitterCount[cupIndex] = count;
            _pourJitterIndex[cupIndex] = 0;

            Vector2[] jitters = _pourJitters[cupIndex];
            for (var i = 0; i < count; i++)
                jitters[i] = radius > 0f ? Random.insideUnitCircle * radius : Vector2.zero;

            for (var i = 1; i < count; i++)
            {
                Vector2 key = jitters[i];
                int j = i - 1;
                while (j >= 0 && jitters[j].sqrMagnitude > key.sqrMagnitude)
                {
                    jitters[j + 1] = jitters[j];
                    j--;
                }

                jitters[j + 1] = key;
            }
        }

        void SpawnNextPile(int cupIndex)
        {
            RamenKind kind = KindFromCupIndex(cupIndex);
            GameObject prefab = GetNoodlePrefab(kind);
            Transform position = GetNoodlePosition(kind);
            if (_pourJitterIndex[cupIndex] >= _pourJitterCount[cupIndex] || prefab == null || position == null)
                return;

            Vector2 jitter = _pourJitters[cupIndex][_pourJitterIndex[cupIndex]];
            _pourJitterIndex[cupIndex]++;

            Transform parent = pileParent != null ? pileParent : position.parent;
            Vector3 world = position.TransformPoint(new Vector3(jitter.x, jitter.y, 0f));

            GameObject pile = Instantiate(prefab, world, Quaternion.identity, parent);

            SpriteRenderer sr = pile.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.sortingOrder = ++_nextSortingOrder;

            Collider2D col = pile.GetComponent<Collider2D>();
            _floorPiles.Add(new FloorPile { Go = pile, Col = col, Sr = sr, Kind = kind });
        }

        void HideBothCups()
        {
            if (cupNoodleShin != null)
                cupNoodleShin.SetActive(false);
            if (cupNoodleBul != null)
                cupNoodleBul.SetActive(false);
        }

        static RamenKind KindFromCupIndex(int cupIndex)
        {
            return cupIndex == 1 ? RamenKind.Bul : RamenKind.Shin;
        }

        GameObject GetCup(RamenKind kind)
        {
            return kind == RamenKind.Bul ? cupNoodleBul : cupNoodleShin;
        }

        Animator GetCupAnimator(RamenKind kind)
        {
            return kind == RamenKind.Bul ? cupAnimatorBul : cupAnimatorShin;
        }

        Transform GetNoodlePosition(RamenKind kind)
        {
            return kind == RamenKind.Bul ? bulNoodlePosition : shinNoodlePosition;
        }

        GameObject GetNoodlePrefab(RamenKind kind)
        {
            return kind == RamenKind.Bul ? bulNoodlePrefab : shinNoodlePrefab;
        }

        string GetPourForwardState(RamenKind kind)
        {
            return kind == RamenKind.Bul ? BulPourForwardState : ShinPourForwardState;
        }

        string GetPourReverseState(RamenKind kind)
        {
            return kind == RamenKind.Bul ? BulPourReverseState : ShinPourReverseState;
        }
    }
}
