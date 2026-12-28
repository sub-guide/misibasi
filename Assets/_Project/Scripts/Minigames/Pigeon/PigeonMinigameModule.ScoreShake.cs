using UnityEngine;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        struct ScoreShakeRuntime
        {
            public Vector2 RestAnchoredPosition;
            public bool RestCaptured;
            public float Remaining;
            public float Intensity;
            public float ActiveDuration;
            public float ActiveFrequency;
            public float PhaseX;
            public float PhaseY;
            public bool AppliedLastFrame;
        }

        ScoreShakeRuntime[] _scoreShake;

        void ResetAllScoreShakes()
        {
            _scoreShake = new ScoreShakeRuntime[SlotCount];
            for (var i = 0; i < SlotCount; i++)
                StopScoreShake(i);
        }

        void StopScoreShake(int slotIndex)
        {
            if (_scoreShake == null || slotIndex < 0 || slotIndex >= SlotCount)
                return;

            RestoreScoreShakeRest(slotIndex);
            _scoreShake[slotIndex] = default;
        }

        void RestoreScoreShakeRest(int slotIndex)
        {
            if (_scoreShake == null || slotIndex < 0 || slotIndex >= SlotCount)
                return;

            ref ScoreShakeRuntime rt = ref _scoreShake[slotIndex];
            if (!rt.RestCaptured || !rt.AppliedLastFrame)
                return;

            RectTransform target = GetScoreShakeTarget(slotIndex);
            if (target != null)
                target.anchoredPosition = rt.RestAnchoredPosition;

            rt.AppliedLastFrame = false;
        }

        void EnsureScoreShakeRestCaptured(int slotIndex)
        {
            if (_scoreShake == null || slotIndex < 0 || slotIndex >= SlotCount)
                return;

            ref ScoreShakeRuntime rt = ref _scoreShake[slotIndex];
            if (rt.RestCaptured)
                return;

            RectTransform target = GetScoreShakeTarget(slotIndex);
            if (target == null)
                return;

            rt.RestAnchoredPosition = target.anchoredPosition;
            rt.RestCaptured = true;
            rt.PhaseX = Random.Range(0f, 1000f);
            rt.PhaseY = Random.Range(0f, 1000f);
        }

        void TriggerScoreShake(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= SlotCount)
                return;
            if (!_participatedMask[slotIndex] || scoreShakeAmplitude <= 0f)
                return;

            if (_scoreShake == null)
                ResetAllScoreShakes();

            EnsureScoreShakeRestCaptured(slotIndex);
            ref ScoreShakeRuntime rt = ref _scoreShake[slotIndex];
            rt.PhaseX = Random.Range(0f, 1000f);
            rt.PhaseY = Random.Range(0f, 1000f);

            float dur = Mathf.Max(0.01f, scoreShakeDuration);
            rt.Remaining = dur;
            rt.ActiveDuration = dur;
            rt.Intensity = scoreShakeAmplitude;
            rt.ActiveFrequency = Mathf.Max(1f, scoreShakeFrequency);
        }

        void TickScoreShakes()
        {
            if (_scoreShake == null)
                return;

            float dt = Time.deltaTime;
            float hitTimeBase = Time.time;

            for (var i = 0; i < SlotCount; i++)
            {
                if (!_participatedMask[i])
                {
                    if (_scoreShake[i].Remaining > 0f || _scoreShake[i].AppliedLastFrame)
                        StopScoreShake(i);
                    continue;
                }

                EnsureScoreShakeRestCaptured(i);
                ref ScoreShakeRuntime rt = ref _scoreShake[i];

                if (rt.Remaining <= 0f)
                {
                    if (rt.AppliedLastFrame)
                        RestoreScoreShakeRest(i);
                    continue;
                }

                rt.Remaining -= dt;
                float dur = Mathf.Max(0.0001f, rt.ActiveDuration);
                float decay = Mathf.Clamp01(rt.Remaining / dur);
                float hitAmp = rt.Intensity * decay;
                float hitHz = rt.ActiveFrequency;
                float hitTime = hitTimeBase * hitHz;

                RectTransform target = GetScoreShakeTarget(i);
                if (target == null)
                    continue;

                float ox = (Mathf.PerlinNoise(rt.PhaseX, hitTime) - 0.5f) * 2f * hitAmp;
                float oy = (Mathf.PerlinNoise(rt.PhaseY, hitTime + 4.1f) - 0.5f) * 2f * hitAmp;
                target.anchoredPosition = rt.RestAnchoredPosition + new Vector2(ox, oy);
                rt.AppliedLastFrame = true;

                if (rt.Remaining <= 0f)
                    RestoreScoreShakeRest(i);
            }
        }

        RectTransform GetScoreShakeTarget(int slotIndex)
        {
            GameObject slot = GetScoreHudSlot(slotIndex);
            return slot != null ? slot.transform as RectTransform : null;
        }
    }
}
