using TMPro;
using UnityEngine;

namespace MiniParty.Minigames.TimeChallenge
{
    public sealed partial class TimeChallengeMinigameModule
    {
        static readonly Color DifficultyDarkRed = new Color(0.62f, 0.02f, 0.02f, 1f);
        static readonly Color DifficultyLightRed = new Color(1f, 0.62f, 0.62f, 1f);
        static readonly Color DifficultyBackgroundRed = new Color(1f, 0.28f, 0.28f, 1f);

        static bool IsDifficultyUpRound(int roundIndex)
        {
            return roundIndex == 2 || roundIndex == 4;
        }

        void BindDifficultyUpVisuals()
        {
            if (_difficultyUpLabel == null)
                _difficultyUpLabel = FindDifficultyUpLabel();

            if (_difficultyUpLabel != null)
            {
                TMP_FontAsset font = FindKoreanFont();
                if (font != null)
                    _difficultyUpLabel.font = font;

                if (!_difficultyLabelScaleCached)
                {
                    _difficultyLabelRestScale = _difficultyUpLabel.transform.localScale;
                    if (_difficultyLabelRestScale.sqrMagnitude < 0.0001f)
                        _difficultyLabelRestScale = Vector3.one;
                    _difficultyLabelScaleCached = true;
                }
            }

            if (_difficultyBackground == null)
                _difficultyBackground = FindDifficultyBackground();

            if (_difficultyBackground != null && !_difficultyBackgroundCached)
            {
                _difficultyBackgroundRest = _difficultyBackground.color;
                _difficultyBackgroundCached = true;
            }
        }

        void BeginDifficultyUp()
        {
            BindDifficultyUpVisuals();
            _phase = Phase.DifficultyUp;
            _phaseElapsed = 0f;

            if (targetTimeLabel != null)
                targetTimeLabel.gameObject.SetActive(false);

            if (roundSting != null)
                roundSting.gameObject.SetActive(false);

            if (_difficultyUpLabel != null)
            {
                _difficultyUpLabel.gameObject.SetActive(true);
                _difficultyUpLabel.text = _roundIndex >= 4 ? "난이도 업!!!" : "난이도 업!";
                _difficultyUpLabel.color = DifficultyDarkRed;
            }

            ApplyDifficultyUpVisual(0f);
            PlayDifficultyUpSound();
        }

        void PlayDifficultyUpSound()
        {
            if (difficultyUpClip == null)
                return;

            if (_difficultyUpSource == null)
                _difficultyUpSource = gameObject.AddComponent<AudioSource>();

            _difficultyUpSource.playOnAwake = false;
            _difficultyUpSource.spatialBlend = 0f;
            _difficultyUpSource.loop = false;
            _difficultyUpSource.clip = difficultyUpClip;
            _difficultyUpSource.volume = Mathf.Clamp01(difficultyUpVolume);
            _difficultyUpSource.Stop();
            _difficultyUpSource.Play();
        }

        void StopDifficultyUpSound()
        {
            if (_difficultyUpSource != null && _difficultyUpSource.isPlaying)
                _difficultyUpSource.Stop();
        }

        void TickDifficultyUp()
        {
            if (_phase != Phase.DifficultyUp)
                return;

            if (_phaseElapsed < DifficultyUpSeconds)
            {
                ApplyDifficultyUpVisual(_phaseElapsed);
                return;
            }

            HideDifficultyUp();
            if (_phaseElapsed < DifficultyUpSeconds + DifficultyUpHoldSeconds)
                return;

            if (targetTimeLabel != null)
                targetTimeLabel.gameObject.SetActive(true);

            _phase = Phase.Briefing;
            _phaseElapsed = 0f;
            RefreshHud();
            ShowTargetLabelCloseup();
            PlayRoundAdvanceEffect();
        }

        void ApplyDifficultyUpVisual(float elapsed)
        {
            int cycles = _roundIndex >= 4 ? DifficultyUpCyclesFinal : DifficultyUpCyclesMid;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, DifficultyUpSeconds));
            float wave = 0.5f - 0.5f * Mathf.Cos(t * cycles * Mathf.PI * 2f);
            float heat = 1f - wave;

            if (_difficultyUpLabel != null)
            {
                _difficultyUpLabel.color = Color.Lerp(DifficultyDarkRed, DifficultyLightRed, wave);
                float scale = Mathf.Lerp(DifficultyUpScaleMin, DifficultyUpScaleMax, heat);
                _difficultyUpLabel.transform.localScale = _difficultyLabelRestScale * scale;
            }

            if (_difficultyBackground != null)
            {
                Color tinted = Color.Lerp(_difficultyBackgroundRest, DifficultyBackgroundRed, heat * 0.72f);
                tinted.a = _difficultyBackgroundRest.a;
                _difficultyBackground.color = tinted;
            }
        }

        void HideDifficultyUp()
        {
            if (_difficultyUpLabel != null)
            {
                _difficultyUpLabel.gameObject.SetActive(false);
                if (_difficultyLabelScaleCached)
                    _difficultyUpLabel.transform.localScale = _difficultyLabelRestScale;
            }

            if (_difficultyBackground != null && _difficultyBackgroundCached)
                _difficultyBackground.color = _difficultyBackgroundRest;

            StopDifficultyUpSound();
        }

        static TMP_Text FindDifficultyUpLabel()
        {
            TMP_Text[] texts = FindObjectsOfType<TMP_Text>(true);
            TMP_Text named = null;
            for (var i = 0; i < texts.Length; i++)
            {
                TMP_Text text = texts[i];
                if (text == null)
                    continue;

                if (text.gameObject.name.IndexOf("난이도", System.StringComparison.Ordinal) >= 0)
                    return text;

                if (named == null &&
                    !string.IsNullOrEmpty(text.text) &&
                    text.text.IndexOf("난이도", System.StringComparison.Ordinal) >= 0)
                    named = text;
            }

            return named;
        }

        static SpriteRenderer FindDifficultyBackground()
        {
            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || sr.sprite == null)
                    continue;

                string n = sr.sprite.name;
                if (n.IndexOf("스튜디오", System.StringComparison.Ordinal) >= 0 ||
                    n.IndexOf("트레이닝", System.StringComparison.Ordinal) >= 0)
                    return sr;
            }

            return null;
        }

        static TMP_FontAsset FindKoreanFont()
        {
            TMP_FontAsset[] fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            TMP_FontAsset fallback = null;
            for (var i = 0; i < fonts.Length; i++)
            {
                TMP_FontAsset font = fonts[i];
                if (font == null)
                    continue;

                if (font.HasCharacter('난') && font.HasCharacter('업'))
                {
                    if (font.name.IndexOf("Nanum", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        return font;
                    if (fallback == null)
                        fallback = font;
                }
            }

            return fallback;
        }
    }
}
