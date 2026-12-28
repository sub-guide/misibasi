using MiniParty.Flow;
using TMPro;
using UnityEngine;

namespace MiniParty.Minigames.TimeChallenge
{
    public sealed partial class TimeChallengeMinigameModule
    {
        [Header("표시")]
        [SerializeField] string displayName = "시간 맞추기 챌린지";

        [Header("라운드")]
        [SerializeField] double round1Seconds = DefaultRound1Seconds;
        [Tooltip("2~5라운드 목표시간 최소(초).")]
        [SerializeField] double randomTargetMinSeconds = DefaultRandomTargetMinSeconds;
        [Tooltip("2~5라운드 목표시간 최대(초).")]
        [SerializeField] double randomTargetMaxSeconds = DefaultRandomTargetMaxSeconds;
        [SerializeField] double timeoutExtraSeconds = DefaultTimeoutExtraSeconds;
        [SerializeField] float countdownStepSeconds = DefaultCountdownStepSeconds;
        [SerializeField] float resultHoldSeconds = DefaultResultHoldSeconds;
        [SerializeField] float goVisibleSeconds = DefaultGoVisibleSeconds;
        [SerializeField] float briefingSeconds = DefaultBriefingSeconds;

        [Header("공통 HUD")]
        [SerializeField] TMP_FontAsset hudFont;
        [SerializeField] TMP_Text roundLabel;
        [SerializeField] TMP_Text targetTimeLabel;
        [SerializeField] TMP_Text countdownLabel;
        [SerializeField] TMP_Text statusLabel;
        [Tooltip("라운드 1 안내. Title/Subtitle Font Asset 또는 이 컴포넌트 Font 로 한글 폰트를 바꿀 수 있습니다.")]
        [SerializeField] TimeChallengeRoundSting roundSting;

        [Header("슬롯 HUD (1P~4P)")]
        [SerializeField] GameObject[] playerHudSlots = new GameObject[SlotCount];
        [SerializeField] TMP_Text[] playerStatusLabels = new TMP_Text[SlotCount];
        [SerializeField] TMP_Text[] playerRecordLabels = new TMP_Text[SlotCount];
        [SerializeField] TMP_Text[] playerScoreLabels = new TMP_Text[SlotCount];
        [SerializeField] TMP_Text[] playerReadyLabels = new TMP_Text[SlotCount];

        [Header("플레이어 LED 시계")]
        [Tooltip("씬에 둔 꺼진 LED 시계. 0=1P. 비어 있으면 왼쪽부터 자동 연결.")]
        [SerializeField] TimeChallengeLedClock[] playerClocks = new TimeChallengeLedClock[SlotCount];

        [Header("책상 아래 점수판")]
        [Tooltip("씬에 둔 점수판. 0=1P. 비어 있으면 왼쪽부터 자동 연결.")]
        [SerializeField] TimeChallengeScoreBoard[] playerScoreBoards = new TimeChallengeScoreBoard[SlotCount];
        [SerializeField] float scoreCountDuration = 0.85f;

        [Header("종료 → Result 씬")]
        [SerializeField] ScreenFader exitScreenFader;
        [SerializeField] float sessionEndHoldSeconds = 0.35f;
        [SerializeField] float exitFadeOutSeconds = 1f;
    }
}
