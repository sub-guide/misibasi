using MiniParty.Core;
using MiniParty.Minigames;
using UnityEngine;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        public void Begin(MinigameContext context)
        {
            ResolveSlotBindingsFromPanels();

            _ctx = context;
            gameObject.SetActive(true);
            _running = true;

            _slots = new SlotRuntime[SlotCount];
            _roundElapsed = 0f;
            _tier2Active = false;

            _remainingMainTime = Mathf.Max(MainRoundMinSeconds, mainRoundDurationSeconds);

            ForEachSlot(ResetSlotAtBegin);
            ForEachSlot(ApplySlotChrome);
            ResetAllCatAnimatorsToIdle();

            StopTierBgm();
            StopFeverScreamAudio();
            StopFeverChantAudio();

            if (tier1DurationSeconds <= 0f)
                EnterTier2();

            ForEachSlot(FlushUi);
        }

        void ResetSlotAtBegin(int i)
        {
            bool play = _ctx.Slots[i].State == SlotState.PLAYING;

            _aliveMask[i] = play;
            ref SlotRuntime sr = ref _slots[i];
            sr.ScoreSum = 0;
            sr.Combo = 0;
            sr.SubPatternMatched = 0;
            sr.LrGaugeL = 0f;
            sr.LrGaugeR = 0f;
            ResetPlayerTier(ref sr);

            if (!TryGetBinding(i, out SlotUiBindings b))
                return;

            if (b.WaitingText != null)
                b.WaitingText.gameObject.SetActive(IsSlotEmptyForUi(i));

            SyncDjPadPlayerIndices(i, b);
            if (b.DjShoulderButtons != null)
                b.DjShoulderButtons.SetHeldSyncAllowed(false, false);
            ClearDjPadHighlights(b);
            ApplyOiiaLrDjBoxVisualOverrides(b);
            ResetSpotlightAtBegin(i);
            ResetStageBackgroundAtBegin(i);
            ResetSpeakersAtBegin(i);
            ResetCrowdAtBegin(i);
            ResetScorePopups(i);
            ResetInputStacks(i);
        }

        static void ClearDjPadHighlights(SlotUiBindings b) =>
            SetLrButtonHighlighted(b, highlightL: false, highlightR: false);
    }
}
