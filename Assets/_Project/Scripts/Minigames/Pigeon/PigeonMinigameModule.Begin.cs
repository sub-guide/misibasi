using MiniParty.Core;
using MiniParty.Minigames;
using UnityEngine;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        public void Begin(MinigameContext context)
        {
            _ctx = context;
            gameObject.SetActive(true);
            _running = true;
            _completing = false;
            _roundElapsed = 0f;
            ResetRoundBuffer();
            ResetRandomSfx();

            for (var i = 0; i < SlotCount; i++)
            {
                bool play = _ctx.Slots != null &&
                            i < _ctx.Slots.Length &&
                            _ctx.Slots[i].State == SlotState.PLAYING;

                _participatedMask[i] = play;

                Transform cursor = GetCursor(i);
                if (cursor == null)
                    continue;

                cursor.gameObject.SetActive(play);
            }

            _nextSortingOrder = 0;
            _floorPiles.Clear();
            for (var i = 0; i < SlotCount; i++)
            {
                _score[i] = 0;
                _peckPhase[i] = PeckPhase.Idle;
                _peckFromRight[i] = false;
                _spicyStunPending[i] = false;
                _spicyStunRemaining[i] = 0;
                SetPeckVisuals(i, pigeonOn: false, mouthOn: false);
                SetFire(i, false);
            }

            RefreshAllScoreLabels();
            ResetAllScoreShakes();
            RefreshRoundTimer();

            _pourArmed = TryArmPour();
            if (_pourArmed)
            {
                StartPourDelay(0, includeCooldown: false);
                StartPourDelay(1, includeCooldown: false);
            }
        }
    }
}
