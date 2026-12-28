using System.Collections.Generic;
using MiniParty.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.TimeChallenge
{
    public sealed partial class TimeChallengeMinigameModule
    {
        void EnsureRuntimeHud()
        {
            BindSceneHudIfNeeded();
            Transform hudRoot = FindHudRoot();
            if (hudRoot == null)
                hudRoot = CreateSceneHudRoot();

            if (roundLabel == null)
                roundLabel = CreateTmp(hudRoot, "RoundLabel", new Vector2(0f, 500f), 40f, TextAlignmentOptions.Center);
            if (targetTimeLabel == null)
                targetTimeLabel = CreateTmp(hudRoot, "TargetLabel", new Vector2(-520f, 500f), 36f, TextAlignmentOptions.Left);
            if (countdownLabel == null)
                countdownLabel = CreateTmp(hudRoot, "CountdownLabel", new Vector2(0f, 430f), 72f, TextAlignmentOptions.Center);
            if (statusLabel == null)
                statusLabel = CreateTmp(hudRoot, "StatusLabel", new Vector2(520f, 500f), 32f, TextAlignmentOptions.Right);

            EnsureFadeOverlay(hudRoot);
            EnsureRoundSting(hudRoot);
        }

        void BindSceneHudIfNeeded()
        {
            if (roundLabel == null)
                roundLabel = FindHudText("RoundLabel");
            if (targetTimeLabel == null)
                targetTimeLabel = FindHudText("TargetLabel");
            if (countdownLabel == null)
                countdownLabel = FindHudText("CountdownLabel");
            if (statusLabel == null)
                statusLabel = FindHudText("StatusLabel");
            if (roundSting == null)
            {
                TimeChallengeRoundSting[] found = FindObjectsOfType<TimeChallengeRoundSting>(true);
                if (found != null && found.Length > 0)
                    roundSting = found[0];
            }
        }

        static Transform FindHudRoot()
        {
            GameObject named = GameObject.Find("TimeChallengeCanvas");
            if (named != null)
                return named.transform;

            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            for (var i = 0; i < canvases.Length; i++)
            {
                Transform child = canvases[i].transform.Find("TimeChallengeCanvas");
                if (child != null)
                    return child;
            }

            return null;
        }

        Transform CreateSceneHudRoot()
        {
            Canvas host = FindEditVisibleCanvas();
            var canvasGo = new GameObject("TimeChallengeCanvas", typeof(RectTransform));
            if (host != null)
            {
                canvasGo.transform.SetParent(host.transform, false);
            }
            else
            {
                canvasGo.transform.SetParent(transform, false);
                var canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = Camera.main;
                canvas.planeDistance = 10f;
                canvas.sortingOrder = 10;
                var scaler = canvasGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                canvasGo.AddComponent<GraphicRaycaster>();
            }

            var rt = canvasGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
            return canvasGo.transform;
        }

        static Canvas FindEditVisibleCanvas()
        {
            Canvas[] canvases = FindObjectsOfType<Canvas>(true);
            Canvas fallback = null;
            for (var i = 0; i < canvases.Length; i++)
            {
                Canvas canvas = canvases[i];
                if (canvas == null)
                    continue;

                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    if (fallback == null)
                        fallback = canvas;
                    continue;
                }

                if (canvas.name == "Canvas" || canvas.name == "TimeChallengeCanvas")
                    return canvas;

                fallback = canvas;
            }

            return fallback;
        }

        static TMP_Text FindHudText(string objectName)
        {
            TMP_Text[] all = FindObjectsOfType<TMP_Text>(true);
            for (var i = 0; i < all.Length; i++)
            {
                TMP_Text tmp = all[i];
                if (tmp != null && tmp.name == objectName)
                    return tmp;
            }

            return null;
        }

        void EnsureFadeOverlay(Transform hudRoot)
        {
            if (exitScreenFader != null || hudRoot == null)
                return;

            var fadeGo = new GameObject("FadeOverlay", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(ScreenFader));
            fadeGo.transform.SetParent(hudRoot, false);
            var rt = fadeGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var image = fadeGo.GetComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;
            var group = fadeGo.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            exitScreenFader = fadeGo.GetComponent<ScreenFader>();
        }

        void EnsureRoundSting(Transform hudRoot)
        {
            if (roundSting == null)
            {
                TimeChallengeRoundSting[] found = FindObjectsOfType<TimeChallengeRoundSting>(true);
                if (found != null && found.Length > 0)
                    roundSting = found[0];
            }

            if (roundSting != null)
                return;

            if (hudRoot == null)
                return;

            var go = new GameObject("RoundSting", typeof(RectTransform), typeof(TimeChallengeRoundSting));
            go.transform.SetParent(hudRoot, false);
            var root = go.GetComponent<RectTransform>();
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            var flashGo = new GameObject("Flash", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            flashGo.transform.SetParent(go.transform, false);
            var flashRt = flashGo.GetComponent<RectTransform>();
            flashRt.anchorMin = Vector2.zero;
            flashRt.anchorMax = Vector2.one;
            flashRt.offsetMin = Vector2.zero;
            flashRt.offsetMax = Vector2.zero;
            var flash = flashGo.GetComponent<Image>();
            flash.color = new Color(1f, 1f, 1f, 0f);
            flash.raycastTarget = false;

            TMP_Text title = CreateTmp(go.transform, "Title", new Vector2(0f, 40f), 96f, TextAlignmentOptions.Center);
            title.rectTransform.sizeDelta = new Vector2(1200f, 160f);
            title.fontStyle = FontStyles.Bold;

            TMP_Text sub = CreateTmp(go.transform, "Subtitle", new Vector2(0f, -80f), 36f, TextAlignmentOptions.Center);
            sub.rectTransform.sizeDelta = new Vector2(1500f, 120f);

            roundSting = go.GetComponent<TimeChallengeRoundSting>();
            roundSting.BindTexts(flash, title, sub, ResolveHudFont());
            go.SetActive(false);
        }

        void PlayRoundAdvanceEffect()
        {
            if (roundSting == null)
            {
                Transform hudRoot = FindHudRoot();
                EnsureRoundSting(hudRoot);
            }

            if (roundSting == null)
                return;

            int n = _roundIndex + 1;
            bool finale = n >= RoundCount;
            string title = finale ? $"FINAL ROUND {n}" : $"ROUND {n}";
            string hint = n <= 1
                ? "카운트다운이 끝나면 스톱워치가 바로 시작됩니다"
                : string.Empty;
            float stingDuration = n <= 1
                ? Mathf.Max(0.35f, briefingSeconds)
                : 1.15f;
            roundSting.Play(title, hint, finale, stingDuration);
        }

        TMP_Text CreateTmp(Transform parent, string name, Vector2 anchored, float size, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(800f, 120f);
            rt.anchoredPosition = anchored;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            TMP_FontAsset font = ResolveHudFont();
            if (font != null)
            {
                tmp.font = font;
                if (font.material != null)
                    tmp.fontSharedMaterial = font.material;
            }

            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = Color.white;
            tmp.text = string.Empty;
            tmp.raycastTarget = false;
            return tmp;
        }

        TMP_FontAsset ResolveHudFont()
        {
            if (hudFont != null)
                return hudFont;

            TMP_FontAsset[] loaded = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            for (var i = 0; i < loaded.Length; i++)
            {
                TMP_FontAsset font = loaded[i];
                if (font == null)
                    continue;

                if (font.name.IndexOf("KERISKEDU", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    hudFont = font;
                    return font;
                }
            }

            return TMP_Settings.defaultFontAsset;
        }

        void RefreshHud()
        {
            int roundNumber = _roundIndex + 1;
            double target = GetRoundTargetSeconds();

            if (roundLabel != null)
                roundLabel.text = $"ROUND {roundNumber} / {RoundCount}";

            if (targetTimeLabel != null)
                targetTimeLabel.text = $"목표  {TimeChallengeLedClock.FormatStopwatch(target, GetRoundDisplayDecimals())}";

            if (countdownLabel != null)
                countdownLabel.text = CountdownText();

            if (statusLabel != null)
            {
                statusLabel.text = string.Empty;
                if (statusLabel.gameObject.activeSelf)
                    statusLabel.gameObject.SetActive(false);
            }

            for (var i = 0; i < SlotCount; i++)
            {
                bool show = _participatedMask[i];
                GameObject slot = GetHudSlot(i);
                if (slot != null)
                    slot.SetActive(show);

                if (!show)
                    continue;

                TMP_Text status = GetArray(playerStatusLabels, i);
                if (status != null)
                    status.text = PlayerStatusText(i);

                TMP_Text record = GetArray(playerRecordLabels, i);
                if (record != null)
                    record.text = PlayerRecordText(i);

                TMP_Text score = GetArray(playerScoreLabels, i);
                if (score != null)
                {
                    TimeChallengeScoreBoard board = GetArray(playerScoreBoards, i);
                    int shown = board != null ? board.DisplayedScore : _totalScores[i];
                    score.text = $"이번 {_roundScores[i]}점  /  합산 {shown}점";
                }
            }

            RefreshClocks();
        }

        void TickClockBlinks(float unscaledDeltaTime)
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeLedClock clock = GetArray(playerClocks, i);
                if (clock != null)
                    clock.TickBlink(unscaledDeltaTime);
            }
        }

        void BindPlayerClocksFromScene()
        {
            var found = new List<TimeChallengeLedClock>(8);
            SpriteRenderer[] renderers = FindObjectsOfType<SpriteRenderer>(true);
            for (var i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (sr == null || !IsLedClockSprite(sr.sprite))
                    continue;

                sr.sortingOrder = Mathf.Max(sr.sortingOrder, 1);
                TimeChallengeLedClock clock = sr.GetComponent<TimeChallengeLedClock>();
                if (clock == null)
                    clock = sr.gameObject.AddComponent<TimeChallengeLedClock>();

                clock.gameObject.SetActive(true);
                found.Add(clock);
            }

            found.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            playerClocks = new TimeChallengeLedClock[SlotCount];
            int count = Mathf.Min(SlotCount, found.Count);
            for (var i = 0; i < count; i++)
                playerClocks[i] = found[i];

            BindClockTextsFromScene();
        }

        void BindClockTextsFromScene()
        {
            TMP_Text[] all = FindObjectsOfType<TMP_Text>(true);
            var full = new List<TMP_Text>(8);
            var pieces = new List<TMP_Text>(24);

            for (var i = 0; i < all.Length; i++)
            {
                TMP_Text tmp = all[i];
                if (tmp == null || IsRuntimeHudText(tmp) || IsScoreBoardText(tmp) || IsReadyLabelText(tmp))
                    continue;

                string t = tmp.text ?? string.Empty;
                if (IsFullStopwatchText(t))
                    full.Add(tmp);
                else if (IsClockPieceText(t))
                    pieces.Add(tmp);
            }

            full.Sort(CompareByScreenX);
            int fullCount = Mathf.Min(SlotCount, full.Count);
            for (var i = 0; i < fullCount; i++)
            {
                TimeChallengeLedClock clock = GetArray(playerClocks, i);
                if (clock != null)
                    clock.AddReadout(full[i]);
            }

            for (var i = fullCount; i < full.Count; i++)
            {
                TimeChallengeLedClock clock = NearestClock(full[i]);
                if (clock != null)
                    clock.AddReadout(full[i]);
            }

            pieces.Sort(CompareByScreenX);
            if (pieces.Count >= 5 && pieces.Count % 5 == 0)
            {
                int groups = pieces.Count / 5;
                for (var i = 0; i < groups; i++)
                {
                    int o = i * 5;
                    TimeChallengeLedClock clock = NearestClock(pieces[o + 2]);
                    if (clock == null)
                        clock = GetArray(playerClocks, i);
                    if (clock == null)
                        continue;

                    clock.BindPieces(
                        pieces[o],
                        pieces[o + 1],
                        pieces[o + 2],
                        pieces[o + 3],
                        pieces[o + 4]);
                }
            }
            else
            {
                for (var i = 0; i < pieces.Count; i++)
                {
                    TimeChallengeLedClock clock = NearestClock(pieces[i]);
                    if (clock != null)
                        clock.AddReadout(pieces[i]);
                }
            }
        }

        TimeChallengeLedClock NearestClock(TMP_Text tmp)
        {
            if (tmp == null || playerClocks == null)
                return null;

            float x = tmp.transform.position.x;
            TimeChallengeLedClock best = null;
            var bestDist = float.MaxValue;
            for (var i = 0; i < playerClocks.Length; i++)
            {
                TimeChallengeLedClock clock = playerClocks[i];
                if (clock == null)
                    continue;

                float d = Mathf.Abs(clock.transform.position.x - x);
                if (d >= bestDist)
                    continue;

                bestDist = d;
                best = clock;
            }

            return best;
        }

        static int CompareByScreenX(TMP_Text a, TMP_Text b)
        {
            float ax = a != null ? a.transform.position.x : 0f;
            float bx = b != null ? b.transform.position.x : 0f;
            return ax.CompareTo(bx);
        }

        static bool IsRuntimeHudText(TMP_Text tmp)
        {
            Transform t = tmp.transform;
            while (t != null)
            {
                if (t.name == "TimeChallengeCanvas")
                    return true;
                t = t.parent;
            }

            return false;
        }

        static bool IsScoreBoardText(TMP_Text tmp)
        {
            if (tmp.GetComponentInParent<TimeChallengeScoreBoard>() != null)
                return true;

            Transform t = tmp.transform;
            while (t != null)
            {
                if (t.name.IndexOf("ScoreBoard", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
                if (t.name.IndexOf("점수판", System.StringComparison.Ordinal) >= 0)
                    return true;
                t = t.parent;
            }

            return false;
        }

        void BindPlayerScoreBoardsFromScene()
        {
            var bound = new TimeChallengeScoreBoard[SlotCount];
            TimeChallengeScoreBoard[] existing = FindObjectsOfType<TimeChallengeScoreBoard>(true);
            for (var i = 0; i < existing.Length; i++)
            {
                TimeChallengeScoreBoard board = existing[i];
                if (board == null)
                    continue;

                int slot = ScoreBoardSlotIndex(board.name);
                if (slot < 0)
                    continue;

                bound[slot] = board;
                board.gameObject.SetActive(true);
            }

            var unnamed = new List<TimeChallengeScoreBoard>(4);
            for (var i = 0; i < existing.Length; i++)
            {
                TimeChallengeScoreBoard board = existing[i];
                if (board == null)
                    continue;

                bool already = false;
                for (var s = 0; s < SlotCount; s++)
                {
                    if (bound[s] == board)
                    {
                        already = true;
                        break;
                    }
                }

                if (!already)
                    unnamed.Add(board);
            }

            unnamed.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            var u = 0;
            for (var i = 0; i < SlotCount && u < unnamed.Count; i++)
            {
                if (bound[i] != null)
                    continue;

                bound[i] = unnamed[u++];
                bound[i].gameObject.SetActive(true);
            }

            playerScoreBoards = bound;
        }

        void HideReadyLabels()
        {
            GameObject canvas = GameObject.Find("ReadyCanvas");
            if (canvas != null)
                canvas.SetActive(false);

            TMP_Text[] all = FindObjectsOfType<TMP_Text>(true);
            for (var i = 0; i < all.Length; i++)
            {
                TMP_Text tmp = all[i];
                if (tmp == null || !IsReadyLabelText(tmp))
                    continue;

                tmp.gameObject.SetActive(false);
            }
        }

        static bool IsReadyLabelText(TMP_Text tmp)
        {
            Transform t = tmp.transform;
            while (t != null)
            {
                string n = t.name;
                if (n.IndexOf("Ready_", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
                if (n.IndexOf("ReadyLabel", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
                t = t.parent;
            }

            return false;
        }

        static int ScoreBoardSlotIndex(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
                return -1;

            if (objectName.IndexOf("1P", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return 0;
            if (objectName.IndexOf("2P", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return 1;
            if (objectName.IndexOf("3P", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return 2;
            if (objectName.IndexOf("4P", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return 3;

            return -1;
        }

        void SnapScoreBoards()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeScoreBoard board = GetArray(playerScoreBoards, i);
                if (board != null)
                    board.SnapTo(_totalScores[i]);
            }
        }

        void PlayScoreBoardAwards()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeScoreBoard board = GetArray(playerScoreBoards, i);
                if (board == null)
                    continue;

                if (_participatedMask[i])
                    board.AnimateTo(_totalScores[i], scoreCountDuration);
                else
                    board.SnapTo(0);
            }
        }

        void TickScoreBoards(float unscaledDeltaTime)
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeScoreBoard board = GetArray(playerScoreBoards, i);
                if (board != null)
                    board.Tick(unscaledDeltaTime);
            }
        }

        static bool IsFullStopwatchText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            text = text.Trim();
            if (text.IndexOf(':') >= 0)
                return text.Length >= 4 && text.Length <= 6 && text[2] == ':';

            int dot = text.IndexOf('.');
            if (dot <= 0 || dot >= text.Length - 1)
                return false;

            int frac = text.Length - dot - 1;
            return frac >= 1 && frac <= 3;
        }

        static bool IsClockPieceText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            text = text.Trim();
            if (text == ":")
                return true;
            return text.Length == 1 && (text[0] == '0' || text[0] == '8' || text[0] == '-');
        }

        static bool IsLedClockSprite(Sprite sprite)
        {
            if (sprite == null)
                return false;

            string n = sprite.name;
            if (n.IndexOf("가림", System.StringComparison.Ordinal) >= 0)
                return false;

            return n.IndexOf("시계", System.StringComparison.Ordinal) >= 0;
        }

        void ApplyOccupiedSlots()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                bool occupied = _participatedMask[i];

                TimeChallengeLedClock clock = GetArray(playerClocks, i);
                if (clock != null)
                {
                    clock.gameObject.SetActive(true);
                    clock.SetVacant(!occupied);
                }

                TimeChallengeTableButton table = GetArray(playerTables, i);
                if (table != null)
                    table.gameObject.SetActive(true);

                TimeChallengeScoreBoard board = GetArray(playerScoreBoards, i);
                if (board != null)
                    board.gameObject.SetActive(true);

                ApplySeatLabelPower(i, occupied);
            }
        }

        void BindPlayerSeatLabelsFromScene()
        {
            TMP_Text[] all = FindObjectsOfType<TMP_Text>(true);
            for (var i = 0; i < all.Length; i++)
            {
                TMP_Text tmp = all[i];
                if (tmp == null || IsRuntimeHudText(tmp) || IsScoreBoardText(tmp) || IsReadyLabelText(tmp))
                    continue;

                int slot = SeatLabelSlotIndex(tmp.text);
                if (slot < 0 || slot >= SlotCount)
                    continue;

                if (_playerSeatLabels[slot] == null)
                    _playerSeatLabels[slot] = tmp;
            }
        }

        static int SeatLabelSlotIndex(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return -1;

            switch (text.Trim())
            {
                case "1P":
                    return 0;
                case "2P":
                    return 1;
                case "3P":
                    return 2;
                case "4P":
                    return 3;
                default:
                    return -1;
            }
        }

        void ApplySeatLabelPower(int slotIndex, bool occupied)
        {
            TMP_Text label = _playerSeatLabels[slotIndex];
            if (label == null)
                return;

            if (!_playerSeatRestCached[slotIndex])
            {
                _playerSeatRest[slotIndex] = label.color;
                _playerSeatRestCached[slotIndex] = true;
            }

            Color rest = _playerSeatRest[slotIndex];
            label.color = occupied
                ? rest
                : new Color(rest.r * 0.28f, rest.g * 0.32f, rest.b * 0.28f, Mathf.Max(0.18f, rest.a * 0.28f));
        }

        void RefreshClocks()
        {
            for (var i = 0; i < SlotCount; i++)
            {
                TimeChallengeLedClock clock = GetArray(playerClocks, i);
                if (clock == null)
                    continue;

                clock.SetDisplayDecimals(GetRoundDisplayDecimals());

                if (!_participatedMask[i])
                {
                    clock.SetVacant(true);
                    continue;
                }

                bool covered = _phase == Phase.Running && _clockStarted[i];
                clock.SetCovered(covered);

                if (_phase == Phase.Result)
                {
                    if (_stopped[i])
                        clock.ShowLit(_records[i]);
                    else if (_clockStarted[i])
                        clock.ShowMiss();
                    else
                        clock.ShowOff();
                    continue;
                }

                if (_phase == Phase.Running && _clockStarted[i])
                {
                    if (_stopped[i])
                        clock.ShowLit(_records[i]);
                    else
                        clock.ShowRunning(Time.realtimeSinceStartupAsDouble - _slotStartRealtime[i]);
                    continue;
                }

                clock.ShowOff();
            }
        }

        string CountdownText()
        {
            switch (_phase)
            {
                case Phase.Countdown:
                    return CountdownDisplayNumber().ToString();
                case Phase.Running:
                    return _phaseElapsed < Mathf.Max(0.05f, goVisibleSeconds) ? "GO" : string.Empty;
                default:
                    return string.Empty;
            }
        }

        string PlayerStatusText(int i)
        {
            if (_phase == Phase.Result)
                return _stopped[i] ? "기록" : "미STOP";

            return "…";
        }

        string PlayerRecordText(int i)
        {
            if (_phase != Phase.Result)
                return string.Empty;

            if (!_stopped[i])
                return "타임아웃";

            int decimals = GetRoundDisplayDecimals();
            return $"{TimeChallengeLedClock.FormatStopwatch(_records[i], decimals)}  (오차 {TimeChallengeLedClock.FormatStopwatch(_errors[i], decimals)})";
        }

        GameObject GetHudSlot(int i)
        {
            return GetArray(playerHudSlots, i);
        }

        static T GetArray<T>(T[] arr, int i) where T : class
        {
            if (arr == null || i < 0 || i >= arr.Length)
                return null;

            return arr[i];
        }

        void CacheTargetLabelRest()
        {
            if (_targetRestCached || targetTimeLabel == null)
                return;

            RectTransform rt = targetTimeLabel.rectTransform;
            _targetRestPos = rt.anchoredPosition;
            _targetRestScale = rt.localScale;
            if (_targetRestScale.sqrMagnitude < 0.0001f)
                _targetRestScale = Vector3.one;
            _targetRestAlign = targetTimeLabel.alignment;
            _targetRestCached = true;
        }

        void ShowTargetLabelCloseup()
        {
            if (targetTimeLabel == null)
                return;

            CacheTargetLabelRest();
            _targetCloseupPos = ResolveTargetCloseupPos();
            SetTargetLabelOnTop(true);
            targetTimeLabel.transform.SetAsLastSibling();
            _targetSettling = false;
            _targetAnim = 0f;
            _targetAnimFrom = 0f;
            _targetAnimTo = 0f;
            _targetAnimElapsed = 0f;
            ApplyTargetLabelPose(0f, 0f);
        }

        void SettleTargetLabel()
        {
            if (targetTimeLabel == null)
                return;

            CacheTargetLabelRest();
            _targetSettling = true;
            _targetAnimFrom = _targetAnim;
            _targetAnimTo = 1f;
            _targetAnimElapsed = 0f;
        }

        void TickTargetLabel(float dt)
        {
            if (targetTimeLabel == null || !_targetRestCached)
                return;

            if (!_targetSettling)
            {
                ApplyTargetLabelPose(_targetAnim, 0f);
                return;
            }

            _targetAnimElapsed += Mathf.Max(0f, dt);
            float t = Mathf.Clamp01(_targetAnimElapsed / TargetSettleSeconds);
            float posT = t * t * (3f - 2f * t);
            _targetAnim = Mathf.Lerp(_targetAnimFrom, _targetAnimTo, posT);
            ApplyTargetLabelPose(_targetAnim, t);
            if (t >= 1f)
            {
                _targetSettling = false;
                SetTargetLabelOnTop(false);
            }
        }

        void ApplyTargetLabelPose(float t, float settleRaw)
        {
            RectTransform rt = targetTimeLabel.rectTransform;
            rt.anchoredPosition = Vector2.Lerp(_targetCloseupPos, _targetRestPos, t);
            float scaleT = 1f - Mathf.Pow(1f - Mathf.Clamp01(settleRaw > 0.001f ? settleRaw : t), 2.4f);
            if (t <= 0.001f)
                scaleT = 0f;
            rt.localScale = Vector3.Lerp(_targetRestScale * TargetCloseupScale, _targetRestScale, scaleT);
            targetTimeLabel.alignment = t < 0.72f
                ? TextAlignmentOptions.Center
                : _targetRestAlign;
        }

        Vector2 ResolveTargetCloseupPos()
        {
            if (targetTimeLabel == null)
                return new Vector2(0f, 160f);

            RectTransform parent = targetTimeLabel.rectTransform.parent as RectTransform;
            Transform title = null;
            if (roundSting != null)
                title = roundSting.transform.Find("Title");

            if (parent != null && title != null)
            {
                Canvas hudCanvas = targetTimeLabel.canvas;
                Camera cam = hudCanvas != null ? hudCanvas.worldCamera : Camera.main;
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(cam, title.position);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, cam, out Vector2 local))
                    return local + new Vector2(0f, -TargetCloseupBelowTitle);
            }

            return new Vector2(0f, 160f);
        }

        void SetTargetLabelOnTop(bool onTop)
        {
            if (targetTimeLabel == null)
                return;

            Canvas canvas = targetTimeLabel.GetComponent<Canvas>();
            if (onTop)
            {
                if (canvas == null)
                    canvas = targetTimeLabel.gameObject.AddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = 50;
                canvas.worldCamera = Camera.main;
                return;
            }

            if (canvas != null)
            {
                canvas.overrideSorting = false;
                canvas.sortingOrder = 0;
            }
        }
    }
}
