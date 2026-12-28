using UnityEngine;

namespace MiniParty.Minigames.TimeChallenge
{
    public sealed partial class TimeChallengeMinigameModule
    {
        void StartRound(int roundIndex)
        {
            _roundIndex = roundIndex;
            _phase = Phase.Briefing;
            _phaseElapsed = 0f;
            _roundStartRealtime = 0d;
            RollRoundTarget();

            for (var i = 0; i < SlotCount; i++)
            {
                _clockStarted[i] = false;
                _slotStartRealtime[i] = 0d;
                _stopped[i] = false;
                _records[i] = 0d;
                _errors[i] = 0d;
                _roundScores[i] = 0;
            }

            _perfectHitThisResult = false;
            _perfectHitVideoStarted = false;
            TimeChallengePerfectVideo.StopAll();
            RefreshHud();
            if (IsDifficultyUpRound(_roundIndex))
            {
                BeginDifficultyUp();
                return;
            }

            HideDifficultyUp();
            if (targetTimeLabel != null)
                targetTimeLabel.gameObject.SetActive(true);

            ShowTargetLabelCloseup();
            PlayRoundAdvanceEffect();
        }

        void TickBriefing()
        {
            if (_phase != Phase.Briefing)
                return;

            float hold = _roundIndex == 0
                ? Mathf.Max(0.35f, briefingSeconds)
                : TargetCloseupSeconds;
            if (_phaseElapsed < hold)
                return;

            _phase = Phase.Countdown;
            _phaseElapsed = 0f;
            SettleTargetLabel();
        }

        void TickCountdown()
        {
            if (_phase != Phase.Countdown)
                return;

            float step = Mathf.Max(0.05f, countdownStepSeconds);
            float goAt = step * 3f;
            if (_phaseElapsed < goAt)
                return;

            BeginRunning();
        }

        void BeginRunning()
        {
            _phase = Phase.Running;
            _phaseElapsed = 0f;
            double now = Time.realtimeSinceStartupAsDouble;
            _roundStartRealtime = now;

            for (var i = 0; i < SlotCount; i++)
            {
                if (!_participatedMask[i])
                    continue;

                _clockStarted[i] = true;
                _slotStartRealtime[i] = now;
                _stopped[i] = false;
                _records[i] = 0d;
            }

            PlayStopwatchClick();
        }

        void TickRunningTimeout()
        {
            if (AllSlotsResolved())
                FinishRound();
        }

        void FinishRound()
        {
            if (_phase != Phase.Running)
                return;

            double target = GetRoundTargetSeconds();
            int decimals = GetRoundDisplayDecimals();

            for (var i = 0; i < SlotCount; i++)
            {
                if (_clockStarted[i] || _stopped[i])
                    _participatedMask[i] = true;

                if (!_participatedMask[i] || !_stopped[i])
                    continue;

                int errorUnits = TimeChallengeLedClock.DisplayErrorUnits(_records[i], target, decimals);
                _errors[i] = errorUnits / (double)TimeChallengeLedClock.ScaleForDecimals(decimals);
            }

            TimeChallengeRanking.FillRoundScores(
                _participatedMask,
                _stopped,
                _records,
                target,
                decimals,
                _roundScores);

            for (var i = 0; i < SlotCount; i++)
            {
                if (_participatedMask[i])
                    _totalScores[i] += _roundScores[i];
            }

            PlayScoreBoardAwards();
            _perfectHitThisResult = HasPerfectHit(target);
            _perfectHitVideoStarted = false;

            _phase = Phase.Result;
            _phaseElapsed = 0f;
        }

        bool HasPerfectHit(double target)
        {
            for (var i = 0; i < SlotCount; i++)
            {
                if (!_participatedMask[i] || !_stopped[i])
                    continue;

                if (TimeChallengeLedClock.DisplayErrorUnits(_records[i], target, GetRoundDisplayDecimals()) == 0)
                    return true;
            }

            return false;
        }

        void PlayPerfectHitVideos()
        {
            if (_perfectHitVideoStarted)
                return;

            _perfectHitVideoStarted = true;
            if (!_perfectHitThisResult)
                return;

            double target = GetRoundTargetSeconds();
            float playSeconds = Mathf.Max(0.2f, perfectHitVideoSeconds);
            for (var i = 0; i < SlotCount; i++)
            {
                if (!_participatedMask[i] || !_stopped[i])
                    continue;

                if (TimeChallengeLedClock.DisplayErrorUnits(_records[i], target, GetRoundDisplayDecimals()) != 0)
                    continue;

                TimeChallengePerfectVideo.PlayOver(
                    GetArray(playerClocks, i),
                    GetArray(playerTables, i),
                    perfectHitVideo,
                    perfectHitVolume,
                    playSeconds);
            }
        }

        void TickResultHold()
        {
            if (_perfectHitThisResult && !_perfectHitVideoStarted &&
                _phaseElapsed >= Mathf.Max(0f, perfectHitRevealSeconds))
            {
                PlayPerfectHitVideos();
            }

            float hold = Mathf.Max(0.2f, resultHoldSeconds);
            hold = Mathf.Max(hold, Mathf.Max(0.2f, scoreCountDuration) + 0.35f);
            if (_perfectHitThisResult)
            {
                float reveal = Mathf.Max(0f, perfectHitRevealSeconds);
                hold = Mathf.Max(hold, reveal + Mathf.Max(0.2f, perfectHitVideoSeconds));
            }
            if (_phaseElapsed < hold)
                return;

            if (_roundIndex >= RoundCount - 1)
            {
                CompleteSession();
                return;
            }

            StartRound(_roundIndex + 1);
        }

        bool AllSlotsResolved()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            double limit = GetRoundTimeoutSeconds();

            for (var i = 0; i < SlotCount; i++)
            {
                if (!_clockStarted[i])
                    continue;

                if (_stopped[i])
                    continue;

                if (_roundStartRealtime <= 0d)
                    return false;

                if (now - _roundStartRealtime + 0.0000001d < limit)
                    return false;
            }

            return true;
        }

        void RollRoundTarget()
        {
            int decimals = GetRoundDisplayDecimals();
            int scale = TimeChallengeLedClock.ScaleForDecimals(decimals);

            if (_roundIndex <= 0)
            {
                int units = TimeChallengeLedClock.ToDisplayUnits(System.Math.Max(0.01d, round1Seconds), decimals);
                _roundTargetSeconds = units / (double)scale;
                return;
            }

            double min = System.Math.Max(0.01d, randomTargetMinSeconds);
            double max = System.Math.Max(min, randomTargetMaxSeconds);
            int minUnits = TimeChallengeLedClock.ToDisplayUnits(min, decimals);
            int maxUnits = TimeChallengeLedClock.ToDisplayUnits(max, decimals);
            if (maxUnits < minUnits)
                maxUnits = minUnits;

            int unitsRolled = minUnits;
            if (maxUnits > minUnits)
            {
                unitsRolled = Random.Range(minUnits, maxUnits + 1);
                int prevUnits = TimeChallengeLedClock.ToDisplayUnits(_roundTargetSeconds, decimals);
                if (unitsRolled == prevUnits)
                    unitsRolled = unitsRolled >= maxUnits ? minUnits : unitsRolled + 1;
            }

            _roundTargetSeconds = unitsRolled / (double)scale;
        }

        int GetRoundDisplayDecimals()
        {
            if (_roundIndex <= 1)
                return 1;
            if (_roundIndex <= 3)
                return 2;
            return 3;
        }

        double GetRoundTargetSeconds()
        {
            return System.Math.Max(0.01d, _roundTargetSeconds);
        }

        double GetRoundTimeoutSeconds()
        {
            return GetRoundTargetSeconds() + System.Math.Max(0d, timeoutExtraSeconds);
        }

        int CountdownDisplayNumber()
        {
            float step = Mathf.Max(0.05f, countdownStepSeconds);
            int elapsedSteps = Mathf.FloorToInt(_phaseElapsed / step);
            int n = 3 - elapsedSteps;
            return n < 1 ? 1 : n;
        }
    }
}
