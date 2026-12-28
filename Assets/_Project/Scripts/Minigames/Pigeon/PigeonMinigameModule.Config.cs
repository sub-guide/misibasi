using MiniParty.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Pigeon
{
    public sealed partial class PigeonMinigameModule
    {
        [Header("표시")]
        [SerializeField] string displayName = "비둘기야 먹자";

        [Header("커서 (1P~4P)")]
        [Tooltip("Hierarchy Cursor_P1 … Cursor_P4. 인덱스 0=1P.")]
        [SerializeField] Transform[] cursors = new Transform[SlotCount];

        [Header("이동")]
        [Tooltip("PlayField 로컬 유닛/초. D-Pad 홀드 이동.")]
        [SerializeField] float cursorSpeed = DefaultCursorSpeed;

        [Tooltip("화면 안으로 가둘 카메라. 비우면 가두지 않음.")]
        [SerializeField] Camera playCamera;

        [Header("면 스폰")]
        [Tooltip("신라면 바닥 면 더미. Assets/Minigames/Pigeon/Prefabs/Noodle_Shin.")]
        [SerializeField] GameObject shinNoodlePrefab;

        [Tooltip("불닭볶음면 바닥 면 더미. Assets/Minigames/Pigeon/Prefabs/Noodle_Bul.")]
        [SerializeField] GameObject bulNoodlePrefab;

        [Tooltip("Hierarchy CupNoodle_Shin. 시작 비활성, 켜면 정방향.")]
        [SerializeField] GameObject cupNoodleShin;

        [Tooltip("CupNoodle_Shin의 Animator. 드래그. GetComponent 하지 않음.")]
        [SerializeField] Animator cupAnimatorShin;

        [Tooltip("신라면 쏟기 기준점. Hierarchy ShinNoodlePosition.")]
        [SerializeField] Transform shinNoodlePosition;

        [Tooltip("Hierarchy CupNoodle_Bul. 시작 비활성, 켜면 정방향.")]
        [SerializeField] GameObject cupNoodleBul;

        [Tooltip("CupNoodle_Bul의 Animator. 드래그. GetComponent 하지 않음.")]
        [SerializeField] Animator cupAnimatorBul;

        [Tooltip("불닭 쏟기 기준점. Hierarchy BulNoodlePosition.")]
        [SerializeField] Transform bulNoodlePosition;

        [Tooltip("더미 부모. 비우면 고른 NoodlePosition의 부모(PlayField). 면에 붙이면 다음 쏟기 때 같이 움직임.")]
        [SerializeField] Transform pileParent;

        [Tooltip("컵 하나가 한 번 쏟을 때 깔 개수.")]
        [SerializeField] int pilesPerPour = DefaultPilesPerPour;

        [Tooltip("NoodlePosition 로컬 원 안 무작위 오프셋.")]
        [SerializeField] float spawnJitterRadius = DefaultSpawnJitterRadius;

        [Tooltip("중앙에 가까운 더미부터 다음 더미까지 초.")]
        [SerializeField] float pileSpawnStagger = DefaultPileSpawnStagger;

        [Tooltip("거꾸로 재생이 끝난 뒤 다음 정방향까지 초.")]
        [SerializeField] float pourCooldown = DefaultPourCooldown;

        [Tooltip("Begin·쿨다운 뒤 컵마다 더하는 무작위 대기 최소 초.")]
        [SerializeField] float pourStartDelayMinSeconds = DefaultPourStartDelayMinSeconds;

        [Tooltip("Begin·쿨다운 뒤 컵마다 더하는 무작위 대기 최대 초.")]
        [SerializeField] float pourStartDelayMaxSeconds = DefaultPourStartDelayMaxSeconds;

        [Tooltip("정방향·거꾸로 각각 대기 초. 0이면 Animator 클립 길이.")]
        [SerializeField] float cupPourDuration;

        [Tooltip("Hierarchy Soup. 없어도 됨. 신라면 첫 면이 깔릴 때 한 번.")]
        [SerializeField] GameObject soup;

        [Tooltip("Soup의 Animator. 드래그. GetComponent 하지 않음.")]
        [SerializeField] Animator soupAnimator;

        [Header("쪽기")]
        [Tooltip("Cursor_P* 자식 Pigeon. 평소 비활성.")]
        [SerializeField] GameObject[] peckPigeons = new GameObject[SlotCount];

        [Tooltip("각 Pigeon의 Animator.")]
        [SerializeField] Animator[] peckAnimators = new Animator[SlotCount];

        [Tooltip("Pigeon 자식 입 Noodle. 신라면 적중 역재생 때만.")]
        [SerializeField] GameObject[] mouthNoodles = new GameObject[SlotCount];

        [Tooltip("Pigeon 자식 입 BulNoodle. 불닭 적중 역재생 때만.")]
        [SerializeField] GameObject[] mouthBulNoodles = new GameObject[SlotCount];

        [Tooltip("Pigeon 자식 Fire. 불닭 매움 스턴 때만. 인덱스 0=1P.")]
        [SerializeField] GameObject[] fireEffects = new GameObject[SlotCount];

        [Tooltip("판정용. Cursor_P* 의 CircleCollider2D.")]
        [SerializeField] CircleCollider2D[] peckCursorColliders = new CircleCollider2D[SlotCount];

        [Tooltip("정방향·거꾸로 각각 초. 0이면 Peck 클립 길이.")]
        [SerializeField] float peckDuration;

        [Tooltip("쪽기 재생 배율. 1이 클립 속도. 정방향·역재생 모두. 0 이하는 1.")]
        [SerializeField] float peckSpeed = 1f;

        [Tooltip("신라면 적중 1개 점수.")]
        [SerializeField] int scorePerPile = DefaultScorePerPile;

        [Tooltip("불닭볶음면 적중 1개 감점. 점수는 0 아래로 내려가지 않음.")]
        [SerializeField] int buldakPenaltyScore = DefaultBuldakPenaltyScore;

        [Tooltip("불닭을 먹은 뒤 Fire를 켜고 자동으로 반복할 쪽기 횟수. 0이면 스턴 쪽기 없음.")]
        [SerializeField] int spicyStunPeckCount = 10;

        [Tooltip("스턴 쪽기 속도 배율. 실제 속도는 peckSpeed × 이 값. 0 이하면 1.")]
        [SerializeField] float spicyStunPeckSpeedScale = 2f;

        [Tooltip("구~. 없어도 됨.")]
        [SerializeField] AudioSource peckSfxSource;

        [Tooltip("비둘기 등장마다 이 중 하나를 PlayOneShot. 빈 칸은 건너뜀.")]
        [SerializeField] AudioClip[] peckSfxClips = new AudioClip[5];

        [Tooltip("컵라면 쏟기 시작마다 한 번. 재생은 Peck Sfx Source. 비어 있으면 생략.")]
        [SerializeField] AudioClip pourSfxClip;

        [Tooltip("매움 스턴이 시작되어 Fire가 켜질 때 한 번. 재생은 Peck Sfx Source. 비어 있으면 생략.")]
        [SerializeField] AudioClip fireSfxClip;

        [Tooltip("라운드 중 이 클립 하나. 재생이 끝난 뒤 간격만큼 쉬었다가 다시. 비어 있으면 생략.")]
        [SerializeField] AudioClip randomSfxClip;

        [Tooltip("랜덤 클립을 다시 틀기 전 쉬는 초. 최소.")]
        [SerializeField] float randomSfxIntervalMinSeconds = 4f;

        [Tooltip("랜덤 클립을 다시 틀기 전 쉬는 초. 최대.")]
        [SerializeField] float randomSfxIntervalMaxSeconds = 8f;

        [Header("점수 HUD")]
        [Tooltip("Canvas Score_P1 … Score_P4 TMP. 인덱스 0=1P.")]
        [SerializeField] TMP_Text[] scoreLabels = new TMP_Text[SlotCount];

        [Tooltip("Canvas Player1 … Player4. 비참가면 이 슬롯 전체를 끔.")]
        [SerializeField] GameObject[] scoreHudSlots = new GameObject[SlotCount];

        [Tooltip("점수 변동 시 Player 슬롯 진동 진폭(px). 0이면 진동 없음.")]
        [SerializeField] float scoreShakeAmplitude = 10f;

        [Tooltip("점수 진동 지속(초).")]
        [SerializeField] float scoreShakeDuration = 0.18f;

        [Tooltip("점수 진동 Perlin 주파수(Hz).")]
        [SerializeField] float scoreShakeFrequency = 28f;

        [Header("제한시간")]
        [Tooltip("본게임 초. 0 이하면 타이머 없음.")]
        [SerializeField] float roundDuration = DefaultRoundDuration;

        [Tooltip("Canvas 하단 채움 Image. Type=Filled, Horizontal, Origin Left. 빨간 경과.")]
        [SerializeField] Image roundTimerFill;

        [Tooltip("경과/전체. 예: 0:05/0:30. Timer 자식 Text. 비어 있으면 글자 없음.")]
        [SerializeField] TMP_Text roundTimerLabel;

        [Tooltip("Bar의 Circle. 게임 시간 동안 X만 Start→End. Y는 유지. 비어 있으면 안 움직임.")]
        [SerializeField] RectTransform roundTimerPlayhead;

        [Tooltip("재생 머리 Anchored X. 시작.")]
        [SerializeField] float playheadStartX = -900f;

        [Tooltip("재생 머리 Anchored X. 종료.")]
        [SerializeField] float playheadEndX = 900f;

        [Tooltip("경과 바 뒤의 하얀 로드. 비어 있으면 빨강 타이머만. Type=Filled, Horizontal, Origin Left.")]
        [SerializeField] Image roundTimerBuffer;

        [Tooltip("시작 시 하양이 미리 차 있는 초.")]
        [SerializeField] float bufferFirstChunkSeconds = 3f;

        [Tooltip("한 번에 뛰는 로드 초. 최소.")]
        [SerializeField] float bufferChunkMinSeconds = 1.5f;

        [Tooltip("한 번에 뛰는 로드 초. 최대.")]
        [SerializeField] float bufferChunkMaxSeconds = 4f;

        [Tooltip("다음 점프까지 기다리는 초. 최소.")]
        [SerializeField] float bufferJumpIntervalMinSeconds = 0.6f;

        [Tooltip("다음 점프까지 기다리는 초. 최대.")]
        [SerializeField] float bufferJumpIntervalMaxSeconds = 1.8f;

        [Header("종료 → Result 씬")]
        [Tooltip("Canvas FadeOverlay 의 ScreenFader.")]
        [SerializeField] ScreenFader exitScreenFader;

        [SerializeField] float sessionEndHoldSeconds = 0.35f;
        [SerializeField] float exitFadeOutSeconds = 1f;
    }
}
