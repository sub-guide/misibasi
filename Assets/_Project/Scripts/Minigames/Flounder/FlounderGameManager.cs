using System.Collections.Generic;
using MiniParty.Core;
using MiniParty.Input;
using MiniParty.Minigames;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniParty.Minigames.Flounder
{
    public sealed partial class FlounderGameManager : MonoBehaviour
    {
        public const int SlotCount = 4;

        [Header("규칙")]
        [SerializeField] float roundDurationSeconds = 23f;
        [SerializeField] int scorePerMash = 100;

        [Header("시스템")]
        [SerializeField] FlounderDonationManager donationManager;
        [SerializeField] FlounderDonationUI donationUi;
        [SerializeField] FlounderCountdown countdown;
        [SerializeField] FlounderLiveUI liveUi;
        [SerializeField] FlounderMinigameModule minigameModule;
        [SerializeField] TextMeshProUGUI roundTimerText;

        [Header("슬롯")]
        [SerializeField] FlounderPlayerSlotView[] slotViews;
        [SerializeField] FlounderInput[] slotInputs;

        readonly FlounderPlayer[] _players = new FlounderPlayer[SlotCount];

        FlounderGamePhase _phase = FlounderGamePhase.Idle;
        float _roundElapsed;
        bool _running;

        /// <summary>-1 = 없음, 0 = ↑, 1 = ↓. 같은 방향 연속 연타는 게이지 미증가.</summary>
        readonly int[] _lastFlapDirection = new int[SlotCount];

        bool _startDonationPopupShown;
        bool _millionWatchFrozen;

        public IReadOnlyList<FlounderPlayer> Players => _players;

        void Awake()
        {
            for (var i = 0; i < SlotCount; i++)
                _players[i] = new FlounderPlayer { SlotIndex = i };
        }

        FlounderPlayerSlotView GetSlotView(int slotIndex)
        {
            if (slotViews == null)
                return null;

            for (var i = 0; i < slotViews.Length; i++)
            {
                FlounderPlayerSlotView view = slotViews[i];
                if (view != null && view.SlotIndex == slotIndex)
                    return view;
            }

            return slotIndex >= 0 && slotIndex < slotViews.Length ? slotViews[slotIndex] : null;
        }

        public void Begin(MinigameContext context)
        {
            _running = true;
            _phase = FlounderGamePhase.StartDonation;
            _roundElapsed = 0f;

            StopStartDonationBgm();
            donationUi?.ClearFeed();
            countdown?.Cancel();
            liveUi?.ResetViewers();

            _startDonationPopupShown = false;
            _millionWatchFrozen = false;

            for (var i = 0; i < SlotCount; i++)
                _lastFlapDirection[i] = -1;

            SetAllCharacterDancesFrozen(false);

            for (var i = 0; i < SlotCount; i++)
            {
                bool active = context.Slots != null &&
                                i < context.Slots.Length &&
                                context.Slots[i].State == SlotState.PLAYING;

                _players[i].Active = active;
                _players[i].ResetForRound();

                FlounderPlayerSlotView view = GetSlotView(i);
                if (view != null)
                {
                    view.SetActiveSlot(active);
                    view.SetLabel((i + 1) + "P");
                    view.Gauge?.ResetGauge();
                    view.SetScore(0);
                }
            }

            RefreshTimerLabel(roundDurationSeconds);
        }

        public void Tick()
        {
            if (!_running)
                return;

            float dt = Time.deltaTime;

            switch (_phase)
            {
                case FlounderGamePhase.StartDonation:
                    TickStartDonation(dt);
                    break;
                case FlounderGamePhase.Countdown:
                    TickCountdown(dt);
                    break;
                case FlounderGamePhase.Playing:
                    TickPlaying(dt);
                    break;
            }
        }

        void TickStartDonation(float dt)
        {
            if (donationUi == null)
            {
                BeginCountdownPhase();
                return;
            }

            if (!_startDonationPopupShown)
            {
                donationUi.ShowStartDonationPopup();
                PlayStartDonationBgm();
                _startDonationPopupShown = true;
                return;
            }

            if (!donationUi.TickStartSequence(dt))
                return;

            donationUi.HideCenterPopup();
            BeginCountdownPhase();
        }

        void BeginCountdownPhase()
        {
            countdown?.Begin();
            PlayCountdownBgm();
            _phase = FlounderGamePhase.Countdown;
        }

        void TickCountdown(float dt)
        {
            if (countdown != null && countdown.Tick(dt))
            {
                _phase = FlounderGamePhase.Playing;
                _roundElapsed = 0f;
            }
        }

        void TickPlaying(float dt)
        {
            donationUi?.SetMillionPopupDurationFromClip(MillionDonationClipSeconds);
            donationUi?.TickGameplayAlerts(dt);

            if (donationUi != null && donationUi.IsMillionWatchActive)
            {
                donationUi.TickMillionDonationPopup(dt);
                if (donationUi.ConsumeMillionPopupStarted())
                    BeginMillionDonationAudio();
            }

            TickMillionDonationAudio(dt);
            bool watchingMillion = IsMillionSequenceActive;
            SyncMillionWatchFreeze(watchingMillion);

            if (!watchingMillion)
                _roundElapsed += dt;
            float remaining = Mathf.Max(0f, roundDurationSeconds - _roundElapsed);
            RefreshTimerLabel(remaining);

            if (!watchingMillion)
            {
                for (var i = 0; i < SlotCount; i++)
                {
                    if (!_players[i].Active)
                        continue;

                    FlounderPlayerSlotView view = GetSlotView(i);
                    FlounderGauge gauge = view?.Gauge;
                    FlounderInput input = GetInput(i);
                    FlounderDance dance = view?.Dance;

                    gauge?.Tick(dt);

                    if (input != null)
                    {
                        if (input.PollUpperFlap())
                            RegisterMash(i, upper: true);
                        if (input.PollLowerFlap())
                            RegisterMash(i, upper: false);

                        dance?.ApplyDirectionalHold(input.IsUpperHeld(), input.IsLowerHeld());
                    }

                    if (gauge != null && gauge.IsFull)
                        TriggerGaugeBonus(i);

                    if (IsMillionSequenceActive)
                        break;

                    TickOperatorScoreGrant(i);
                }

                if (!IsMillionSequenceActive)
                    TickMillionDonationHotkey();

                donationUi?.TickMillionDonationPopup(0f);
                if (donationUi != null && donationUi.ConsumeMillionPopupStarted())
                    BeginMillionDonationAudio();
                SyncMillionWatchFreeze(IsMillionSequenceActive);
            }

            if (!IsMillionSequenceActive && _roundElapsed >= roundDurationSeconds)
                EndRound();
        }

        void RegisterMash(int slotIndex, bool upper)
        {
            FlounderPlayer p = _players[slotIndex];

            int dir = upper ? 0 : 1;
            bool alternatesDirection = _lastFlapDirection[slotIndex] != dir;
            _lastFlapDirection[slotIndex] = dir;

            FlounderPlayerSlotView view = GetSlotView(slotIndex);
            if (upper)
                view?.Dance?.FlapUpper();
            else
                view?.Dance?.FlapLower();

            if (!alternatesDirection)
                return;

            p.MashCount++;
            p.MashScore += scorePerMash;

            view?.Gauge?.RegisterMash();
            view?.SetScore(p.FinalScore);
            liveUi?.RegisterMash();
        }

        /// <summary>운영자 부여. 연타 1회분 점수만 더하고 게이지·후원은 올리지 않는다.</summary>
        void TickOperatorScoreGrant(int slotIndex)
        {
            if (!OperatorScoreGrantInput.WasPressed(slotIndex))
                return;

            FlounderPlayer p = _players[slotIndex];
            p.MashScore += scorePerMash;
            GetSlotView(slotIndex)?.SetScore(p.FinalScore);
        }

        void TriggerGaugeBonus(int slotIndex)
        {
            FlounderPlayer p = _players[slotIndex];
            if (!p.Active)
                return;

            FlounderPlayerSlotView view = GetSlotView(slotIndex);
            view?.Gauge?.ResetGauge();

            FlounderDonationRoll roll = donationManager != null
                ? donationManager.RollGameplayDonation()
                : default;

            ApplyGameplayDonation(slotIndex, roll);
        }

        /// <summary>확인용. Playing 중 9번 키로 1P에게 100만원 후원을 준다. 게이지는 그대로.</summary>
        void TickMillionDonationHotkey()
        {
            if (!WasMillionHotkeyPressed())
                return;

            if (!_players[0].Active)
                return;

            FlounderDonationRoll roll = donationManager != null
                ? donationManager.RollFixedAmount(FlounderDonationUiConstants.MillionAmountWon)
                : new FlounderDonationRoll(
                    FlounderDonationUiConstants.MillionAmountWon,
                    FlounderDonationUiConstants.MillionAmountWon,
                    "익명");

            ApplyGameplayDonation(0, roll);
        }

        static bool WasMillionHotkeyPressed()
        {
            Keyboard kb = Keyboard.current;
            bool fromSystem = kb != null &&
                              (kb[Key.Digit9].wasPressedThisFrame || kb[Key.Numpad9].wasPressedThisFrame);
            bool fromLegacy = UnityEngine.Input.GetKeyDown(KeyCode.Alpha9) ||
                              UnityEngine.Input.GetKeyDown(KeyCode.Keypad9);
            return fromSystem || fromLegacy;
        }

        void ApplyGameplayDonation(int slotIndex, FlounderDonationRoll roll)
        {
            FlounderPlayer p = _players[slotIndex];
            p.ReceivedGameplayDonation = true;
            p.DonationCount++;
            p.TotalDonationWon += roll.AmountWon;
            p.DonationBonusScore += roll.BonusScore;

            var alert = new FlounderDonationEventData(roll.DonorName, slotIndex, roll.AmountWon);
            donationUi?.EnqueueGameplayAlert(alert);
            if (roll.AmountWon != FlounderDonationUiConstants.MillionAmountWon)
                PlayGameplayDonationSfx(slotIndex, roll.AmountWon);
            liveUi?.RegisterDonation();

            GetSlotView(slotIndex)?.SetScore(p.FinalScore);
        }

        void EndRound()
        {
            StopStartDonationBgm();
            donationUi?.ClearFeed();
            RefreshTimerLabel(0f);
            SetAllCharacterDancesFrozen(true);
            _phase = FlounderGamePhase.Ended;
            _running = false;
            minigameModule?.NotifyRoundEndedFromUi();
        }

        bool IsMillionSequenceActive =>
            (donationUi != null && donationUi.IsMillionWatchActive) || IsMillionCountdownHeld;

        void SyncMillionWatchFreeze(bool watchingMillion)
        {
            if (watchingMillion == _millionWatchFrozen)
                return;

            _millionWatchFrozen = watchingMillion;
            SetAllCharacterDancesFrozen(watchingMillion);
        }

        void SetAllCharacterDancesFrozen(bool frozen)
        {
            for (var i = 0; i < SlotCount; i++)
            {
                FlounderPlayerSlotView view = GetSlotView(i);
                view?.Dance?.SetFrozen(frozen);
            }
        }

        void RefreshTimerLabel(float seconds)
        {
            if (roundTimerText == null)
                return;

            roundTimerText.text = seconds.ToString("0.0");
        }

        FlounderInput GetInput(int i) =>
            slotInputs != null && i >= 0 && i < slotInputs.Length ? slotInputs[i] : null;
    }
}
