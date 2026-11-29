using MiniParty.UI.ControllerButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        /// <summary>
        /// 디제잉 레이브 10키. 인덱스 = <see cref="DjPadButtonCount"/> 배열 슬롯.
        /// 순서: A, B, X, Y, L, R, Up, Down, Left, Right.
        /// </summary>
        public enum OiiaDjPadButtonId
        {
            A = 0,
            B = 1,
            X = 2,
            Y = 3,
            L = 4,
            R = 5,
            Up = 6,
            Down = 7,
            Left = 8,
            Right = 9
        }

        /// <summary>디제잉 레이브 슬롯 런타임.</summary>
        struct SlotRuntime
        {
            public int ScoreSum;
            public int Combo;

            /// <summary>SubPatternGuide 진행도(0~12). 12글자 완성 시 0.</summary>
            public int SubPatternMatched;

            /// <summary>연타 중 개인 티어. 1~3. 빌드업 시작 값은 1.</summary>
            public int Tier;

            /// <summary>개인 티어 게이지. 0~그 티어의 <c>GaugeMax</c>.</summary>
            public float Gauge;

            /// <summary>L 보너스 게이지(십자키 입력으로 충전). 0~<see cref="LrGaugeMax"/>.</summary>
            public float LrGaugeL;

            /// <summary>R 보너스 게이지(ABXY 입력으로 충전). 0~<see cref="LrGaugeMax"/>.</summary>
            public float LrGaugeR;
        }

        [System.Serializable]
        public sealed class SlotUiBindings
        {
            [Header("공통")]
            [Tooltip("고양이 Animator. 슬롯 루트 Cat.")]
            public Animator CatAnimator;

            [Tooltip("비참가 WAITING.")]
            public TMP_Text WaitingText;

            [Header("디제잉 박스 (Rave)")]
            public RectTransform DjBoxRoot;
            public SnesPlayerShoulderButtons DjShoulderButtons;

            [Header("점수")]
            public TMP_Text HudScoreText;

            [Header("콤보 (HudDisplay 밖 · 독립)")]
            public TMP_Text HudComboText;

            [Header("티어 게이지 (DjBox 직속 Gauge_L/R_1~3 · Filled Image)")]
            public Image[] TierGaugeLeft;
            public Image[] TierGaugeRight;

            [Header("L/R 보너스 게이지 (Filled Image)")]
            public Image LrGaugeL;
            public Image LrGaugeR;

            [Header("서브 패턴 가이드")]
            public TMP_Text SubPatternGuideText;

            [Header("스피커 (DjBox 직속 SpeakerL/R_1~3. 티어까지 누적 표시)")]
            public RectTransform[] SpeakerLeft;
            public RectTransform[] SpeakerRight;

            [Header("전광판 스크린")]
            public RectTransform StageScreenRoot;
            public Graphic StageBackgroundSpace;
            public Graphic StageBackgroundClub;

            [Header("관중 이펙트 (피버)")]
            [Tooltip("DjBox 뒤·위. Image+RectTransform. 이름 Crowd / CrowdPeople.")]
            public RectTransform CrowdRoot;
            public Image CrowdImage;

            [Header("스포트라이트 (L/R · Fixture+Beam)")]
            public RectTransform SpotlightLRoot;
            public Image SpotlightLFixture;
            public Image SpotlightLBeam;
            public RectTransform SpotlightRRoot;
            public Image SpotlightRFixture;
            public Image SpotlightRBeam;

            [Header("입력 스택 (0 = 맨 아래)")]
            public Image[] InputStackLeft;
            public Image[] InputStackRight;
        }
    }
}
