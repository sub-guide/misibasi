using TMPro;
using UnityEngine;

namespace MiniParty.Minigames.TimeChallenge
{
    /// <summary>
    /// 씬 Canvas에 미리 둔 시계 텍스트만 갱신한다. 오브젝트를 새로 만들지 않는다.
    /// </summary>
    public sealed class TimeChallengeLedClock : MonoBehaviour
    {
        public enum Mode
        {
            Off,
            Running,
            Lit
        }

        [SerializeField] TMP_Text readout;
        [SerializeField] TMP_Text[] digits = new TMP_Text[4];
        [SerializeField] TMP_Text colon;
        [SerializeField] GameObject cover;

        public Mode CurrentMode { get; private set; } = Mode.Off;

        string _shown = "0.00";
        int _displayDecimals = 2;
        bool _vacant;
        bool _spriteRestCached;
        Color _spriteRest = Color.white;
        readonly System.Collections.Generic.List<TMP_Text> _readouts =
            new System.Collections.Generic.List<TMP_Text>(8);
        readonly System.Collections.Generic.Dictionary<int, Color> _textRest =
            new System.Collections.Generic.Dictionary<int, Color>(8);

        public void BindReadout(TMP_Text text)
        {
            AddReadout(text);
            Apply();
        }

        public void AddReadout(TMP_Text text)
        {
            if (text == null)
                return;

            if (readout == null)
                readout = text;

            for (var i = 0; i < _readouts.Count; i++)
            {
                if (_readouts[i] == text)
                    return;
            }

            _readouts.Add(text);
        }

        public void BindPieces(TMP_Text d0, TMP_Text d1, TMP_Text colonText, TMP_Text d2, TMP_Text d3)
        {
            digits = new[] { d0, d1, d2, d3 };
            colon = colonText;
            Apply();
        }

        public void SetVacant(bool vacant)
        {
            gameObject.SetActive(true);
            _vacant = vacant;
            if (vacant)
            {
                SetCovered(false);
                CurrentMode = Mode.Off;
                _shown = FormatVacant(_displayDecimals);
            }

            Apply();
        }

        public bool HasDisplay
        {
            get
            {
                if (readout != null)
                    return true;
                if (colon != null)
                    return true;
                if (digits == null)
                    return false;
                for (var i = 0; i < digits.Length; i++)
                {
                    if (digits[i] != null)
                        return true;
                }

                return false;
            }
        }

        void OnEnable()
        {
            BindCoverIfNeeded();
            Apply();
        }

        public void SetCovered(bool covered)
        {
            BindCoverIfNeeded();
            if (cover != null)
                cover.SetActive(covered);

            SetReadoutsVisible(!covered);
        }

        void BindCoverIfNeeded()
        {
            if (cover != null)
                return;

            Transform child = transform.Find("ClockCover");
            if (child != null)
                cover = child.gameObject;
        }

        void SetReadoutsVisible(bool visible)
        {
            SetTextVisible(readout, visible);
            SetTextVisible(colon, visible);

            if (digits != null)
            {
                for (var i = 0; i < digits.Length; i++)
                    SetTextVisible(digits[i], visible);
            }

            for (var i = 0; i < _readouts.Count; i++)
                SetTextVisible(_readouts[i], visible);
        }

        static void SetTextVisible(TMP_Text text, bool visible)
        {
            if (text == null)
                return;

            text.enabled = true;
            Color c = text.color;
            c.a = visible ? 1f : 0f;
            text.color = c;
        }

        public void SetDisplayDecimals(int decimals)
        {
            _displayDecimals = ClampDecimals(decimals);
            if (_vacant)
                _shown = FormatVacant(_displayDecimals);
            Apply();
        }

        public void ShowOff()
        {
            CurrentMode = Mode.Off;
            _shown = FormatStopwatch(0d, _displayDecimals);
            Apply();
        }

        public void ShowRunning(double seconds)
        {
            CurrentMode = Mode.Running;
            _shown = FormatStopwatch(seconds, _displayDecimals);
            Apply();
        }

        public void ShowLit(double seconds)
        {
            CurrentMode = Mode.Lit;
            _shown = FormatStopwatch(seconds, _displayDecimals);
            Apply();
        }

        public void ShowMiss()
        {
            CurrentMode = Mode.Lit;
            _shown = FormatMiss(_displayDecimals);
            Apply();
        }

        public void TickBlink(float unscaledDeltaTime)
        {
        }

        public static int ClampDecimals(int decimals)
        {
            if (decimals < 1)
                return 1;
            if (decimals > 3)
                return 3;
            return decimals;
        }

        public static int ScaleForDecimals(int decimals)
        {
            decimals = ClampDecimals(decimals);
            int scale = 1;
            for (var i = 0; i < decimals; i++)
                scale *= 10;
            return scale;
        }

        public static int ToCentiseconds(double seconds)
        {
            return ToDisplayUnits(seconds, 2);
        }

        public static int ToDisplayUnits(double seconds, int decimals)
        {
            if (seconds < 0d)
                seconds = 0d;

            int scale = ScaleForDecimals(decimals);
            int units = (int)System.Math.Round(seconds * scale);
            int max = 99 * scale + (scale - 1);
            if (units > max)
                units = max;
            return units;
        }

        public static int DisplayErrorUnits(double recordSeconds, double targetSeconds, int decimals)
        {
            return System.Math.Abs(ToDisplayUnits(recordSeconds, decimals) - ToDisplayUnits(targetSeconds, decimals));
        }

        public static int DisplayErrorCentiseconds(double recordSeconds, double targetSeconds)
        {
            return DisplayErrorUnits(recordSeconds, targetSeconds, 2);
        }

        public static string FormatStopwatch(double seconds)
        {
            return FormatStopwatch(seconds, 2);
        }

        public static string FormatStopwatch(double seconds, int decimals)
        {
            decimals = ClampDecimals(decimals);
            int scale = ScaleForDecimals(decimals);
            int units = ToDisplayUnits(seconds, decimals);
            int s = units / scale;
            int frac = units % scale;
            if (decimals == 1)
                return $"{s}.{frac:0}";
            if (decimals == 3)
                return $"{s}.{frac:000}";
            return $"{s}.{frac:00}";
        }

        public static string FormatVacant(int decimals)
        {
            decimals = ClampDecimals(decimals);
            if (decimals == 1)
                return "8.8";
            if (decimals == 3)
                return "8.888";
            return "8.88";
        }

        public static string FormatMiss(int decimals)
        {
            decimals = ClampDecimals(decimals);
            if (decimals == 1)
                return "-.-";
            if (decimals == 3)
                return "-.---";
            return "-.--";
        }

        void Apply()
        {
            string body = string.IsNullOrEmpty(_shown) ? FormatStopwatch(0d, _displayDecimals) : _shown;

            if (readout != null)
            {
                FitReadout(readout);
                readout.text = body;
            }

            for (var i = 0; i < _readouts.Count; i++)
            {
                TMP_Text extra = _readouts[i];
                if (extra == null)
                    continue;

                FitReadout(extra);
                extra.text = body;
            }

            if (digits != null)
            {
                string compact = body.Replace(":", string.Empty).Replace(".", string.Empty);
                for (var i = 0; i < digits.Length; i++)
                {
                    if (digits[i] == null)
                        continue;
                    digits[i].text = i < compact.Length ? compact[i].ToString() : string.Empty;
                }
            }

            if (colon != null)
                colon.text = ":";

            ForceMesh(readout);
            ForceMesh(colon);
            if (digits != null)
            {
                for (var i = 0; i < digits.Length; i++)
                    ForceMesh(digits[i]);
            }

            for (var i = 0; i < _readouts.Count; i++)
                ForceMesh(_readouts[i]);

            ApplyPowerStyle();
        }

        void FitReadout(TMP_Text text)
        {
            if (text == null)
                return;

            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.enableAutoSizing = true;
            text.fontSizeMin = 36f;
            text.fontSizeMax = 160f;
            text.margin = Vector4.zero;
            text.alignment = TextAlignmentOptions.Center;

            RectTransform rt = text.rectTransform;
            if (rt == null)
                return;

            if (TryGetClockDisplayRect(text, out Vector2 size, out Vector2 anchored))
            {
                rt.anchoredPosition = anchored;
                rt.sizeDelta = size;
                return;
            }

            rt.sizeDelta = new Vector2(300f, 68f);
        }

        bool TryGetClockDisplayRect(TMP_Text text, out Vector2 size, out Vector2 anchored)
        {
            size = Vector2.zero;
            anchored = Vector2.zero;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            RectTransform rt = text != null ? text.rectTransform : null;
            RectTransform parent = rt != null ? rt.parent as RectTransform : null;
            Canvas canvas = text != null ? text.canvas : null;
            if (sr == null || rt == null || parent == null || canvas == null)
                return false;

            Camera cam = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
            if (cam == null)
                return false;

            Bounds bounds = sr.bounds;
            const float digitLeft = 0.1842f;
            const float digitRight = 0.8048f;
            const float digitTopFromTop = 0.2486f;
            const float digitBottomFromTop = 0.7362f;

            float left = bounds.min.x + digitLeft * bounds.size.x;
            float right = bounds.min.x + digitRight * bounds.size.x;
            float top = bounds.max.y - digitTopFromTop * bounds.size.y;
            float bottom = bounds.max.y - digitBottomFromTop * bounds.size.y;
            float padX = (right - left) * 0.015f;
            float padY = (top - bottom) * 0.02f;
            left += padX;
            right -= padX;
            bottom += padY;
            top -= padY;

            Vector3 worldMin = new Vector3(left, bottom, bounds.center.z);
            Vector3 worldMax = new Vector3(right, top, bounds.center.z);
            Vector3 worldCenter = (worldMin + worldMax) * 0.5f;

            Vector2 screenMin = RectTransformUtility.WorldToScreenPoint(cam, worldMin);
            Vector2 screenMax = RectTransformUtility.WorldToScreenPoint(cam, worldMax);
            Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(cam, worldCenter);

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenMin, cam, out Vector2 localMin))
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenMax, cam, out Vector2 localMax))
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenCenter, cam, out Vector2 localCenter))
                return false;

            size = new Vector2(Mathf.Abs(localMax.x - localMin.x), Mathf.Abs(localMax.y - localMin.y));
            if (size.x < 80f || size.y < 24f)
                return false;

            anchored = localCenter;
            return true;
        }

        static void ForceMesh(TMP_Text text)
        {
            if (text != null && text.isActiveAndEnabled)
                text.ForceMeshUpdate();
        }

        void ApplyPowerStyle()
        {
            CacheSpriteRest();
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = _vacant
                    ? new Color(_spriteRest.r * 0.42f, _spriteRest.g * 0.42f, _spriteRest.b * 0.48f, _spriteRest.a)
                    : _spriteRest;
            }

            ApplyTextPower(readout);
            ApplyTextPower(colon);
            if (digits != null)
            {
                for (var i = 0; i < digits.Length; i++)
                    ApplyTextPower(digits[i]);
            }

            for (var i = 0; i < _readouts.Count; i++)
                ApplyTextPower(_readouts[i]);
        }

        void CacheSpriteRest()
        {
            if (_spriteRestCached)
                return;

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
                _spriteRest = sr.color;
            _spriteRestCached = true;
        }

        void ApplyTextPower(TMP_Text text)
        {
            if (text == null)
                return;

            int id = text.GetInstanceID();
            if (!_textRest.ContainsKey(id))
                _textRest[id] = text.color;

            Color rest = _textRest[id];
            Color c = _vacant
                ? new Color(rest.r * 0.28f, rest.g * 0.32f, rest.b * 0.28f, Mathf.Max(0.18f, rest.a * 0.28f))
                : rest;

            if (cover != null && cover.activeInHierarchy)
                c.a = 0f;

            text.color = c;
        }
    }
}
