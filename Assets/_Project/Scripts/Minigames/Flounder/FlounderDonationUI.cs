using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Flounder
{
    /// <summary>
    /// 후원 알림 UI (중앙 시작 / 슬롯 위 게임 중). 페이드·슬롯별 큐 처리.
    /// </summary>
    public sealed partial class FlounderDonationUI : MonoBehaviour
    {
        [Serializable]
        public sealed class GameplayAlertView
        {
            public GameObject root;
            public CanvasGroup canvasGroup;
            public Image bannerImage;
            public TextMeshProUGUI messageText;
        }

        [Header("중앙 시작 후원")]
        [SerializeField] GameObject centerPopupRoot;
        [SerializeField] CanvasGroup centerCanvasGroup;
        [SerializeField] Image centerPopupImage;
        [SerializeField] TextMeshProUGUI centerTitleText;
        [SerializeField] TextMeshProUGUI centerGameTitleText;
        [SerializeField] TMP_FontAsset centerTaglineFont;
        [SerializeField] float centerPopupSeconds = 7f;
        [Tooltip("음원 길이를 읽지 못할 때만 쓰는 대체 시간")]
        [SerializeField] float millionDonationPopupSeconds = 4f;
        [SerializeField] float millionDonationScale = 1.35f;
        [SerializeField] float fadeSeconds = 0.3f;

        [Header("게임 중 후원 (캐릭터 슬롯 위)")]
        [Tooltip("0=1P … 3=4P. 슬롯마다 별풍선 알림 패널을 따로 연결합니다.")]
        [SerializeField] GameplayAlertView[] gameplayAlerts;
        [SerializeField] FlounderPlayerSlotView[] gameplaySlotAnchors;
        [Tooltip("FlounderDonationUiConstants.TierAmountWon 과 같은 순서 (1000 · 3000 · 5000 · 10000 · 30000 · 50000 · 1000000)")]
        [SerializeField] Sprite[] gameplayStarBalloonSprites;
        [SerializeField] [Range(0.15f, 1f)] float slotStarBalloonScale = 0.48f;
        [SerializeField] [Range(0.12f, 0.8f)] float slotStarBalloonScaleMin = 0.26f;
        [SerializeField] RectTransform gameplayHudLiveUi;
        [SerializeField] RectTransform gameplayHudCountdown;
        [SerializeField] float gameplayHudClearance = 12f;
        [Tooltip("게이지 후원 알림(별풍선+텍스트) 하단이 슬롯 라벨 상단에서 이만큼 위에 오도록 합니다.")]
        [SerializeField] float gameplayAlertAboveLabelGap = 10f;
        [SerializeField] float gameplayAlertSeconds = 2.5f;

        [Header("글꼴")]
        [SerializeField] TMP_FontAsset donationFont;
        [SerializeField] float starBalloonMessageFontSize = 45f;
        [SerializeField] float starBalloonTaglineFontSize = 80f;
        [SerializeField] float centerStartTitleFontSize = 50f;
        [SerializeField] string centerTaglineText = "물 만난 광어 드가자";

        readonly Queue<FlounderDonationEventData>[] _alertQueues =
        {
            new Queue<FlounderDonationEventData>(),
            new Queue<FlounderDonationEventData>(),
            new Queue<FlounderDonationEventData>(),
            new Queue<FlounderDonationEventData>()
        };

        enum CenterPhase
        {
            Idle,
            FadeIn,
            Hold,
            FadeOut,
            Done
        }

        enum GameplayPhase
        {
            Hidden,
            FadeIn,
            Hold,
            FadeOut
        }

        CenterPhase _centerPhase = CenterPhase.Idle;
        readonly Queue<FlounderDonationEventData> _millionQueue = new Queue<FlounderDonationEventData>();
        Sprite _startDonationSprite;
        bool _millionPopupActive;
        bool _millionPopupStarted;
        float _millionPopupRuntimeSeconds = -1f;
        Vector3 _startDonationScale = Vector3.one;
        bool _startDonationScaleCached;
        readonly GameplayPhase[] _gameplayPhases =
        {
            GameplayPhase.Hidden,
            GameplayPhase.Hidden,
            GameplayPhase.Hidden,
            GameplayPhase.Hidden
        };
        float _centerTimer;
        readonly float[] _gameplayTimers = new float[FlounderGameManager.SlotCount];

        void Awake()
        {
            CacheStartDonationSprite();
            ApplyDonationTypography();
            HideCenterPopup();
        }

        public bool IsMillionWatchActive => _millionPopupActive || _millionQueue.Count > 0;

        public void ClearFeed()
        {
            for (var i = 0; i < _alertQueues.Length; i++)
            {
                _alertQueues[i].Clear();
                _gameplayPhases[i] = GameplayPhase.Hidden;
                _gameplayTimers[i] = 0f;
            }

            _millionQueue.Clear();
            _millionPopupActive = false;
            _millionPopupStarted = false;
            _centerPhase = CenterPhase.Idle;
            RestoreStartDonationVisuals();
            HideCenterPopup();
            HideAllGameplayAlerts();
        }

        GameplayAlertView GetGameplayAlertView(int slotIndex)
        {
            if (gameplayAlerts == null || slotIndex < 0 || slotIndex >= gameplayAlerts.Length)
                return null;

            return gameplayAlerts[slotIndex];
        }

        void HideAllGameplayAlerts()
        {
            if (gameplayAlerts == null)
                return;

            for (var i = 0; i < gameplayAlerts.Length; i++)
                HideGameplayAlert(i);
        }

        void HideGameplayAlert(int slotIndex)
        {
            GameplayAlertView view = GetGameplayAlertView(slotIndex);
            if (view?.root != null)
                view.root.SetActive(false);
        }

        static void SetCanvasAlpha(CanvasGroup group, float alpha)
        {
            if (group == null)
                return;

            group.alpha = alpha;
        }

        static void SetRectStretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
        {
            if (rt == null)
                return;

            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
