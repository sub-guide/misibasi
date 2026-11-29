using MiniParty.UI.ControllerButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
        /// <summary>
        /// <see cref="OiiaSlotPanel"/> 프리팹 루트. 참조는 프리팹 Inspector에 둔다.
        /// <see cref="OiiaMinigameModule"/> 에 전달한다.
        /// </summary>
    [DisallowMultipleComponent]
    public sealed class OiiaSlotPanelBindings : MonoBehaviour
    {
        [Header("공통")]
        public Animator CatAnimator;
        public TMP_Text WaitingText;

        [Header("디제잉 박스 (Rave)")]
        public RectTransform DjBoxRoot;
        public SnesPlayerShoulderButtons DjShoulderButtons;

        [Header("점수")]
        public TMP_Text HudScoreText;

        [Header("콤보 (HudDisplay 밖 · 독립)")]
        public TMP_Text HudComboText;

        [Header("티어 게이지")]
        public Image[] TierGaugeLeft;
        public Image[] TierGaugeRight;

        [Header("L/R 보너스 게이지 (Filled Image)")]
        public Image LrGaugeL;
        public Image LrGaugeR;

        [Header("서브 패턴 가이드")]
        public TMP_Text SubPatternGuideText;

        [Header("스피커")]
        public RectTransform[] SpeakerLeft;
        public RectTransform[] SpeakerRight;

        [Header("전광판 스크린")]
        public RectTransform StageScreenRoot;
        public Graphic StageBackgroundSpace;
        public Graphic StageBackgroundClub;

        [Header("관중 이펙트 (피버)")]
        public RectTransform CrowdRoot;
        public Image CrowdImage;

        [Header("스포트라이트 (L/R · Fixture+Beam)")]
        public RectTransform SpotlightLRoot;
        public Image SpotlightLFixture;
        public Image SpotlightLBeam;
        public RectTransform SpotlightRRoot;
        public Image SpotlightRFixture;
        public Image SpotlightRBeam;

        [Header("입력 스택 (Icon_0 = 맨 아래)")]
        public Image[] InputStackLeft;
        public Image[] InputStackRight;

        public OiiaMinigameModule.SlotUiBindings ToSlotUiBindings()
        {
            return new()
            {
                CatAnimator = CatAnimator,
                WaitingText = WaitingText,
                DjBoxRoot = DjBoxRoot,
                DjShoulderButtons = DjShoulderButtons,
                HudScoreText = HudScoreText,
                HudComboText = HudComboText,
                TierGaugeLeft = TierGaugeLeft,
                TierGaugeRight = TierGaugeRight,
                LrGaugeL = LrGaugeL,
                LrGaugeR = LrGaugeR,
                SubPatternGuideText = SubPatternGuideText,
                SpeakerLeft = SpeakerLeft,
                SpeakerRight = SpeakerRight,
                StageScreenRoot = StageScreenRoot,
                StageBackgroundSpace = StageBackgroundSpace,
                StageBackgroundClub = StageBackgroundClub,
                CrowdRoot = CrowdRoot,
                CrowdImage = CrowdImage,
                SpotlightLRoot = SpotlightLRoot,
                SpotlightLFixture = SpotlightLFixture,
                SpotlightLBeam = SpotlightLBeam,
                SpotlightRRoot = SpotlightRRoot,
                SpotlightRFixture = SpotlightRFixture,
                SpotlightRBeam = SpotlightRBeam,
                InputStackLeft = InputStackLeft,
                InputStackRight = InputStackRight,
            };
        }

        void Awake() => WireLiveRoots();

        void OnValidate() => WireLiveRoots();

        void WireLiveRoots()
        {
            Transform root = transform;
            WaitingText = GetDirectChildComponent<TMP_Text>(root, "Waiting");
            if (CatAnimator == null)
                CatAnimator = GetDirectChildComponent<Animator>(root, "Cat");
        }

        static T GetDirectChildComponent<T>(Transform root, string childName) where T : Component
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<T>() : null;
        }

    }
}
