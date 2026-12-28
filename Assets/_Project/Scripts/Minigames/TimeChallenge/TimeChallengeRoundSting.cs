using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.TimeChallenge
{
    /// <summary>
    /// 라운드 1 안내. 씬에서 켜 둔 채로 Font Asset 을 직접 바꿀 수 있습니다.
    /// </summary>
    [ExecuteAlways]
    public sealed class TimeChallengeRoundSting : MonoBehaviour
    {
        [SerializeField] Image flash;
        [SerializeField] TMP_Text title;
        [SerializeField] TMP_Text subtitle;
        [Tooltip("여기 Font 를 바꾸면 Title / Subtitle 에 복사됩니다. Play 중에는 씬에 저장된 폰트를 그대로 씁니다.")]
        [SerializeField] TMP_FontAsset font;
        [SerializeField, HideInInspector] TMP_FontAsset pushedFont;
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] float duration = 1.15f;

        Vector3 _titleBase = Vector3.one;
        Vector3 _subBase = Vector3.one;
        float _elapsed = -1f;
        Color _titleColor = Color.white;
        Color _subColor = Color.white;

        void OnEnable()
        {
            Cache();
            if (!Application.isPlaying)
                ShowEditorPreview();
        }

        void OnValidate()
        {
            Cache();
#if UNITY_EDITOR
            if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (font != null && font != pushedFont)
            {
                ApplyAssignedFont();
                pushedFont = font;
                if (title != null)
                    UnityEditor.EditorUtility.SetDirty(title);
                if (subtitle != null)
                    UnityEditor.EditorUtility.SetDirty(subtitle);
            }

            ShowEditorPreview();
#endif
        }

        public void Play(string titleText, string subtitleText, bool finale, float playDuration = -1f)
        {
            if (playDuration > 0.05f)
                duration = playDuration;

            if (title != null)
                title.transform.localScale = Vector3.one;
            if (subtitle != null)
                subtitle.transform.localScale = Vector3.one;

            Cache();
            gameObject.SetActive(true);
            SetVisible(true);
            enabled = true;

            _titleColor = finale
                ? new Color(1f, 0.82f, 0.28f, 1f)
                : Color.white;
            _subColor = finale
                ? new Color(1f, 0.92f, 0.62f, 1f)
                : new Color(0.85f, 1f, 0.9f, 1f);

            if (title != null)
                title.text = titleText ?? string.Empty;
            if (subtitle != null)
                subtitle.text = subtitleText ?? string.Empty;

            _elapsed = 0f;
            Apply(0f);
        }

        public void Hide()
        {
            _elapsed = -1f;
            if (Application.isPlaying)
                SetVisible(false);
            else
                ShowEditorPreview();
        }

        void Update()
        {
            if (!Application.isPlaying)
                return;

            if (_elapsed < 0f)
                return;

            _elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.2f, duration));
            Apply(t);
            if (t >= 1f)
                Hide();
        }

        public void BindTexts(Image flashImage, TMP_Text titleText, TMP_Text subtitleText, TMP_FontAsset fallbackFont)
        {
            if (flashImage != null)
                flash = flashImage;
            if (titleText != null)
                title = titleText;
            if (subtitleText != null)
                subtitle = subtitleText;
            if (font == null)
                font = fallbackFont;
            if (title != null && title.font == null)
                ApplyAssignedFont();
            else if (subtitle != null && subtitle.font == null)
                ApplyAssignedFont();
        }

        void Cache()
        {
            if (flash == null)
            {
                Transform f = transform.Find("Flash");
                if (f != null)
                    flash = f.GetComponent<Image>();
            }

            if (title == null)
            {
                Transform n = transform.Find("Title");
                if (n != null)
                    title = n.GetComponent<TMP_Text>();
            }

            if (subtitle == null)
            {
                Transform n = transform.Find("Subtitle");
                if (n != null)
                    subtitle = n.GetComponent<TMP_Text>();
            }

            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            if (title != null)
                _titleBase = title.transform.localScale;
            if (subtitle != null)
                _subBase = subtitle.transform.localScale;
            if (_titleBase.sqrMagnitude < 0.0001f)
                _titleBase = Vector3.one;
            if (_subBase.sqrMagnitude < 0.0001f)
                _subBase = Vector3.one;
        }

        void ApplyAssignedFont()
        {
            if (font == null)
                return;

            ApplyFont(title, font);
            ApplyFont(subtitle, font);
        }

        static void ApplyFont(TMP_Text text, TMP_FontAsset fontAsset)
        {
            if (text == null || fontAsset == null)
                return;

            text.font = fontAsset;
            if (fontAsset.material != null)
                text.fontSharedMaterial = fontAsset.material;
        }

        void ShowEditorPreview()
        {
            _elapsed = -1f;
            SetVisible(true);
            if (title != null)
            {
                title.transform.localScale = _titleBase;
                title.color = Color.white;
            }

            if (subtitle != null)
            {
                subtitle.transform.localScale = _subBase;
                subtitle.color = new Color(0.85f, 1f, 0.9f, 1f);
            }

            if (flash != null)
                flash.color = new Color(1f, 1f, 1f, 0f);
        }

        void SetVisible(bool on)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = on ? 1f : 0f;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
                return;
            }

            if (Application.isPlaying)
                gameObject.SetActive(on);
        }

        void Apply(float t)
        {
            float flashPeak = t < 0.16f
                ? Mathf.Sin(t / 0.16f * Mathf.PI) * 0.58f
                : Mathf.Lerp(0.22f, 0f, Mathf.Clamp01((t - 0.16f) / 0.28f));
            if (flash != null)
                flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(flashPeak));

            float popT = Mathf.Clamp01(t / 0.4f);
            float pop = popT <= 0.0001f
                ? 0.85f
                : 1f + 1.8f * Mathf.Pow(2f, -8f * popT) * Mathf.Sin(popT * 6.4f * Mathf.PI);

            float fade = t < 0.78f
                ? 1f
                : 1f - Mathf.Clamp01((t - 0.78f) / 0.22f);

            if (title != null)
            {
                title.transform.localScale = _titleBase * pop;
                Color c = _titleColor;
                c.a = fade;
                title.color = c;
            }

            if (subtitle != null)
            {
                float subPop = Mathf.Lerp(0.6f, 1f, popT);
                subtitle.transform.localScale = _subBase * subPop;
                Color c = _subColor;
                c.a = fade * 0.95f;
                subtitle.color = c;
            }
        }
    }
}
