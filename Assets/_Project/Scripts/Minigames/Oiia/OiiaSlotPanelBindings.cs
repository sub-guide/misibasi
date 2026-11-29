using MiniParty.UI.ControllerButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
    /// <summary>
    /// <see cref="OiiaSlotPanel"/> 프리팹 루트. 자식 이름 규칙으로 UI 참조를 채우고
    /// <see cref="OiiaMinigameModule"/> 에 전달한다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OiiaSlotPanelBindings : MonoBehaviour
    {
        [Header("공통")]
        public Animator CatAnimator;
        public Image SlotPanelBackgroundImage;
        public TMP_Text WaitingText;

        [Header("디제잉 박스 (Rave)")]
        public RectTransform DjBoxRoot;
        public SnesPlayerShoulderButtons DjShoulderButtons;
        public SnesControllerButtonVisual[] DjPadButtons;

        [Header("점수")]
        public TMP_Text HudScoreText;

        [Header("콤보 (HudDisplay 밖 · 독립)")]
        public TMP_Text HudComboText;

        [Header("티어 게이지 (Guage/Gauge_L·R/GaugeFill_*_1~3)")]
        public Image[] TierGaugeLeft;
        public Image[] TierGaugeRight;

        [Header("서브 패턴 가이드")]
        public TMP_Text SubPatternGuideText;

        [Header("스피커 (Spekers/SpeakerL·R_1~3)")]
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

        public OiiaMinigameModule.SlotUiBindings ToSlotUiBindings()
        {
            EnsureDjPadButtonsArray();

            return new()
            {
                CatAnimator = CatAnimator,
                SlotPanelBackgroundImage = SlotPanelBackgroundImage,
                WaitingText = WaitingText,
                DjBoxRoot = DjBoxRoot,
                DjShoulderButtons = DjShoulderButtons,
                DjPadButtons = DjPadButtons,
                HudScoreText = HudScoreText,
                HudComboText = HudComboText,
                TierGaugeLeft = TierGaugeLeft,
                TierGaugeRight = TierGaugeRight,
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
            };
        }

        void Awake() => AutoWireFromHierarchy();

        void OnValidate() => AutoWireFromHierarchy();

        public void AutoWireFromHierarchy()
        {
            Transform root = transform;

            DjBoxRoot = root as RectTransform;
            WaitingText = GetDirectChildComponent<TMP_Text>(root, "Waiting");
            SlotPanelBackgroundImage = GetComponent<Image>();
            CatAnimator = GetDirectChildComponent<Animator>(root, "Cat");

            HudScoreText = FindPathComponent<TMP_Text>(root, "ElectricBoards", "Score", "Score_Text");
            HudComboText = FindPathComponent<TMP_Text>(root, "ElectricBoards", "Combo", "Combo_Text");
            SubPatternGuideText = FindPathComponent<TMP_Text>(root, "ElectricBoards", "Pattern", "Pattern_Text");

            WireGaugeFills(root, "Gauge_L", "GaugeFill_L_", ref TierGaugeLeft);
            WireGaugeFills(root, "Gauge_R", "GaugeFill_R_", ref TierGaugeRight);

            Transform speakers = root.Find("Spekers");
            SpeakerLeft = WireSpeakerRoots(speakers != null ? speakers : root, "SpeakerL_");
            SpeakerRight = WireSpeakerRoots(speakers != null ? speakers : root, "SpeakerR_");

            Transform background = root.Find("Background");
            StageScreenRoot = background as RectTransform;
            StageBackgroundSpace = FindGraphic(background, "Bg_2");
            StageBackgroundClub = FindGraphic(background, "Bg_3");

            CrowdRoot = null;
            CrowdImage = null;
            AutoWireCrowd(root);

            SpotlightLRoot = null;
            SpotlightLFixture = null;
            SpotlightLBeam = null;
            SpotlightRRoot = null;
            SpotlightRFixture = null;
            SpotlightRBeam = null;
            AutoWireSpotlight(root, "SpotlightL", "SpotL", "Light_L",
                ref SpotlightLRoot, ref SpotlightLFixture, ref SpotlightLBeam);
            AutoWireSpotlight(root, "SpotlightR", "SpotR", "Light_R",
                ref SpotlightRRoot, ref SpotlightRFixture, ref SpotlightRBeam);

            EnsureDjPadButtonsArray();
        }

        static RectTransform[] WireSpeakerRoots(Transform parent, string prefix)
        {
            var roots = new RectTransform[3];
            if (parent == null)
                return roots;

            for (var tier = 1; tier <= roots.Length; tier++)
                roots[tier - 1] = parent.Find(prefix + tier) as RectTransform;

            return roots;
        }

        static void WireGaugeFills(Transform root, string sideName, string fillPrefix, ref Image[] gauges)
        {
            if (gauges == null || gauges.Length != 3)
                gauges = new Image[3];

            Transform side = FindPath(root, "Guage", sideName);
            for (var tier = 1; tier <= 3; tier++)
            {
                Transform fill = side != null ? side.Find(fillPrefix + tier) : null;
                gauges[tier - 1] = fill != null ? fill.GetComponent<Image>() : null;
            }
        }

        static T FindPathComponent<T>(Transform root, params string[] names) where T : Component
        {
            Transform target = FindPath(root, names);
            return target != null ? target.GetComponent<T>() : null;
        }

        static Transform FindPath(Transform root, params string[] names)
        {
            Transform current = root;
            for (var i = 0; i < names.Length && current != null; i++)
                current = current.Find(names[i]);

            return current;
        }

        void AutoWireCrowd(Transform parent)
        {
            if (parent == null || CrowdRoot != null)
                return;

            Transform crowd = parent.Find("Crowd");
            if (crowd == null)
                crowd = parent.Find("CrowdPeople");
            if (crowd == null)
                crowd = parent.Find("Audience");

            if (crowd == null)
                return;

            CrowdRoot = crowd as RectTransform;
            if (CrowdImage == null)
                CrowdImage = crowd.GetComponent<Image>();
            if (CrowdImage == null)
                CrowdImage = FindImage(crowd, "Crowd", "CrowdPeople", "Image");
        }

        static void AutoWireSpotlight(
            Transform parent,
            string rootNameA,
            string rootNameB,
            string rootNameC,
            ref RectTransform rootRt,
            ref Image fixture,
            ref Image beam)
        {
            Transform spot = parent.Find(rootNameA);
            if (spot == null)
                spot = parent.Find(rootNameB);
            if (spot == null)
                spot = parent.Find(rootNameC);

            if (spot == null)
                return;

            if (rootRt == null)
                rootRt = spot as RectTransform;

            if (fixture == null)
            {
                fixture = FindImage(spot, "Fixture", "Spotlight", "Body");
                if (fixture == null)
                    fixture = spot.GetComponent<Image>();
            }

            if (beam == null)
                beam = FindImage(spot, "Beam", "Light", "Ray");
        }

        public void EnsureDjPadButtonsArray()
        {
            if (DjPadButtons == null || DjPadButtons.Length != OiiaMinigameModule.DjPadButtonCount)
                DjPadButtons = new SnesControllerButtonVisual[OiiaMinigameModule.DjPadButtonCount];

            for (var k = 0; k < DjPadButtons.Length; k++)
            {
                if (k == (int)OiiaMinigameModule.OiiaDjPadButtonId.L ||
                    k == (int)OiiaMinigameModule.OiiaDjPadButtonId.R)
                    continue;

                DjPadButtons[k] = null;
            }

            if (DjShoulderButtons != null)
            {
                AssignIfNull(OiiaMinigameModule.OiiaDjPadButtonId.L, DjShoulderButtons.ButtonL);
                AssignIfNull(OiiaMinigameModule.OiiaDjPadButtonId.R, DjShoulderButtons.ButtonR);
            }
        }

        void AssignIfNull(OiiaMinigameModule.OiiaDjPadButtonId id, SnesControllerButtonVisual visual)
        {
            int i = (int)id;
            if (i < 0 || i >= DjPadButtons.Length)
                return;

            if (DjPadButtons[i] == null && visual != null)
                DjPadButtons[i] = visual;
        }

        static T GetDirectChildComponent<T>(Transform root, string childName) where T : Component
        {
            Transform child = root.Find(childName);
            return child != null ? child.GetComponent<T>() : null;
        }

        static Graphic FindGraphic(Transform parent, params string[] names)
        {
            if (parent == null)
                return null;

            for (var i = 0; i < names.Length; i++)
            {
                Transform t = parent.Find(names[i]);
                if (t == null)
                    continue;

                Graphic g = t.GetComponent<Graphic>();
                if (g != null)
                    return g;
            }

            return null;
        }

        static Image FindImage(Transform parent, params string[] names)
        {
            for (var i = 0; i < names.Length; i++)
            {
                Transform t = parent.Find(names[i]);
                if (t == null)
                    continue;

                Image img = t.GetComponent<Image>();
                if (img != null)
                    return img;
            }

            return null;
        }
    }
}
