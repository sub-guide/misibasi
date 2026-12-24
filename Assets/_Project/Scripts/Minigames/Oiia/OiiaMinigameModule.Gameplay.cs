using MiniParty.Input;
using UnityEngine.InputSystem;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        readonly bool[] _djPressedScratch = new bool[DjPadButtonCount];

        /// <summary>십자키·ABXY 8키는 연타 정답. 한 프레임에 여러 키여도 첫 1키만 인정.</summary>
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

            var firstPressed = -1;
            for (var k = 0; k < DjPadButtonCount; k++)
            {
                if (!_djPressedScratch[k])
                    continue;

                firstPressed = k;
                break;
            }

            if (firstPressed >= 0)
                OnDjHit(slotIndex, firstPressed);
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

            ref SlotRuntime sr = ref _slots[i];

            sr.Combo++;
            int tierAtHit = PlayerTier(i);
            AddPlayerTierGaugeOnHit(i);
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

        static bool IsDpadButton(OiiaDjPadButtonId id) =>
            id is OiiaDjPadButtonId.Up or OiiaDjPadButtonId.Down or OiiaDjPadButtonId.Left or OiiaDjPadButtonId.Right;

        static bool IsFaceButton(OiiaDjPadButtonId id) =>
            id is OiiaDjPadButtonId.A or OiiaDjPadButtonId.B or OiiaDjPadButtonId.X or OiiaDjPadButtonId.Y;
    }
}
