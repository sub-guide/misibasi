using MiniParty.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        readonly bool[] _djPressedScratch = new bool[DjPadButtonCount];

        /// <summary>십자키·ABXY 8키는 연타 정답(첫 입력 1회) + L/R 게이지 충전. L/R은 각 게이지 100일 때만 추가점수 발동.</summary>
        void TickGameplay(int i)
        {
            if (!_tier2Active)
                return;

            if (!SlotGamepad.HasInput(i))
                return;

            Joystick pad = SlotGamepad.Get(i);
            TickGameplayAllKeysCorrectDj(i, pad);
        }

        void TickGameplayAllKeysCorrectDj(int slotIndex, Joystick pad)
        {
            if (!CollectDjPadPressedThisFrame(slotIndex, pad, _djPressedScratch))
                return;

            var firstNormalPressed = -1;
            for (var k = 0; k < DjPadButtonCount; k++)
            {
                if (!_djPressedScratch[k])
                    continue;

                var id = (OiiaDjPadButtonId)k;
                if (id == OiiaDjPadButtonId.L || id == OiiaDjPadButtonId.R)
                    continue;

                firstNormalPressed = k;
                break;
            }

            if (firstNormalPressed >= 0)
                OnDjHit(slotIndex, firstNormalPressed);

            if (_djPressedScratch[(int)OiiaDjPadButtonId.L])
                TryTriggerLrBonus(slotIndex, isLeft: true);

            if (_djPressedScratch[(int)OiiaDjPadButtonId.R])
                TryTriggerLrBonus(slotIndex, isLeft: false);
        }

        /// <summary>운영자 부여. 그 슬롯의 현재 티어 입력 점수만 더하고 패턴·콤보·보너스·게이지는 진행하지 않는다.</summary>
        void TickOperatorScoreGrant(int i)
        {
            if (!OperatorScoreGrantInput.WasPressed(i))
                return;

            ref SlotRuntime sr = ref _slots[i];
            sr.ScoreSum = ApplyScoreDeltaNonNegative(sr.ScoreSum, HitScoreForTier(PlayerTier(i)));
        }

        void OnDjHit(int i, int buttonIndex)
        {
            if (buttonIndex < 0 || buttonIndex >= DjPadButtonCount)
                return;

            var buttonId = (OiiaDjPadButtonId)buttonIndex;
            if (buttonId == OiiaDjPadButtonId.L || buttonId == OiiaDjPadButtonId.R)
                return;

            ref SlotRuntime sr = ref _slots[i];

            sr.Combo++;
            int tierAtHit = PlayerTier(i);
            AddPlayerTierGaugeOnHit(i);
            AddLrGaugeOnHit(i, buttonId, tierAtHit);
            int steppedPosition = AdvanceSubPatternOnHit(i, ref sr, out bool patternCompleted);

            sr.ScoreSum = ApplyScoreDeltaNonNegative(sr.ScoreSum, HitScoreForTier(tierAtHit));
            if (patternCompleted)
                sr.ScoreSum = ApplyScoreDeltaNonNegative(sr.ScoreSum, PatternCompleteBonusScore);

            PlayScorePopup(i, tierAtHit);

            if (PlayerTier(i) < PlayerTierMax)
                PlayCatSingleCycleIfIdle(i);

            if (steppedPosition > 0 &&
                patternStepSfx != null &&
                patternStepSfx.Length > 0)
            {
                PlayPatternStepSfx((steppedPosition - 1) % patternStepSfx.Length);
            }

            PushInputStack(i, buttonId);
        }

        void AddLrGaugeOnHit(int slotIndex, OiiaDjPadButtonId buttonId, int tierAtHit)
        {
            float gain = LrGaugePerHitForTier(tierAtHit);
            if (gain <= 0f)
                return;

            ref SlotRuntime sr = ref _slots[slotIndex];
            if (IsDpadButton(buttonId))
            {
                if (sr.LrGaugeL >= LrGaugeMax)
                    return;

                sr.LrGaugeL = Mathf.Min(LrGaugeMax, sr.LrGaugeL + gain);
                ApplyDjPadHighlights(slotIndex);
            }
            else if (IsFaceButton(buttonId))
            {
                if (sr.LrGaugeR >= LrGaugeMax)
                    return;

                sr.LrGaugeR = Mathf.Min(LrGaugeMax, sr.LrGaugeR + gain);
                ApplyDjPadHighlights(slotIndex);
            }
        }

        void TryTriggerLrBonus(int slotIndex, bool isLeft)
        {
            ref SlotRuntime sr = ref _slots[slotIndex];
            float gauge = isLeft ? sr.LrGaugeL : sr.LrGaugeR;
            if (gauge < LrGaugeMax)
                return;

            if (isLeft)
                sr.LrGaugeL = 0f;
            else
                sr.LrGaugeR = 0f;

            int bonus = LrBonusScoreForTier(PlayerTier(slotIndex));
            sr.ScoreSum = ApplyScoreDeltaNonNegative(sr.ScoreSum, bonus);

            ApplyDjPadHighlights(slotIndex);

            if (TryGetBinding(slotIndex, out SlotUiBindings b) && b.DjShoulderButtons != null)
            {
                var visual = isLeft ? b.DjShoulderButtons.ButtonL : b.DjShoulderButtons.ButtonR;
                visual?.PlayPressPulse();
            }
        }

        static bool IsDpadButton(OiiaDjPadButtonId id) =>
            id is OiiaDjPadButtonId.Up or OiiaDjPadButtonId.Down or OiiaDjPadButtonId.Left or OiiaDjPadButtonId.Right;

        static bool IsFaceButton(OiiaDjPadButtonId id) =>
            id is OiiaDjPadButtonId.A or OiiaDjPadButtonId.B or OiiaDjPadButtonId.X or OiiaDjPadButtonId.Y;

        void ApplyDjPadHighlights(int slotIndex)
        {
            if (!TryGetBinding(slotIndex, out SlotUiBindings b))
                return;

            ref SlotRuntime sr = ref _slots[slotIndex];
            bool active = _tier2Active && _aliveMask[slotIndex];
            SetLrButtonHighlighted(
                b,
                active && sr.LrGaugeL >= LrGaugeMax,
                active && sr.LrGaugeR >= LrGaugeMax);
        }

        static void SetLrButtonHighlighted(SlotUiBindings b, bool highlightL, bool highlightR)
        {
            if (b?.DjShoulderButtons == null)
                return;

            if (b.DjShoulderButtons.ButtonL != null)
                b.DjShoulderButtons.ButtonL.SetHighlighted(highlightL);

            if (b.DjShoulderButtons.ButtonR != null)
                b.DjShoulderButtons.ButtonR.SetHighlighted(highlightR);
        }

        void SyncDjPadPlayerIndices(int slotIndex, SlotUiBindings b)
        {
            if (b.DjShoulderButtons != null)
                b.DjShoulderButtons.SetPlayerIndex(slotIndex);
        }
    }
}
