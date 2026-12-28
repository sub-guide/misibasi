# 05_Pigeon (비둘기야 먹자)

> **문서 기준일**: 2026-12-28 — 2~4P `Fire` 로컬 좌표를 1P와 맞춤. Play **미검증**. 매움 스턴 시작 시 `Fire.mp3` 1회 **Play 확인**(2026-12-28). 매움 스턴(10회·속도 2배) **Play 확인**(2026-12-28). 라면 쏟기 주기 2배. Play **미검증**. Player 슬롯 점수 진동 **Play 확인**(2026-12-28). 입 면 신라면·불닭 분기 Play **미검증**. 면 Sorting Order **Play 확인**(2026-12-28). 이전 1P Play 확인 항목은 아래 스냅샷. HP −1: 1인 없음 · 2인+ 하위 50%. 2~4P Play 미검증.  
> 씬·프리팹 조립은 에디터 작업(채팅 Step-by-Step). 본 문서에는 에디터 클릭 절차를 두지 않는다.

---

## 0. 현재 상태 스냅샷

| 영역 | 상태 | 비고 |
|------|------|------|
| 기획·연출 의도 | **확정** | 판정=커서. 비둘기=연출. **연습 라운드 없음** |
| C# (`IMinigameModule`) | **구현** | 커서·쏟기·쪽기·HUD. 신라면·불닭 두 종류. 두 종류 Play 미검증. 2~4P 미검증 |
| 라면 종류 | **구현** | 신라면·불닭 컵이 각자 쏟음. 컵마다 `pilesPerPour`. 신라면 +100·국물. 불닭 −100·면만. 점수 바닥 0. 쏟기 주기 2배(애니 Speed 2, 면 간격 0.075, 대기 최대 1). Play 미검증 |
| 매움 스턴 | **Play 확인** | 불닭 역재생 뒤 `Fire` On, 자동 쪽기 `spicyStunPeckCount` **10**. 스턴 속도 `peckSpeed` × `spicyStunPeckSpeedScale` **2**. 스턴 중 면 판정 없음. 시작 시 `Fire.mp3` 1회. **Play 확인**(2026-12-28) |
| 메뉴 카탈로그·씬 로드 | **Play 확인** | catalog `id` = `pigeon` · `pigeonSceneName` = `Minigame_Pigeon` |
| 점수 HUD | **Play 확인** | 비참가는 `Player1`…`Player4` 슬롯 전체 Off. 점수 변동 시 `Player*` 슬롯 진동 **Play 확인**(2026-12-28) |
| 제한시간 | **1P Play 확인** | 30초. 빨간 경과 + 하얀 로드 + `0:00/0:30` + `Circle` X `-900`→`900` |
| 쪽기 사운드 | **1P Play 확인** | 등장마다 `goo0`…`goo4` 중 하나. `peckSfxSource` = `Audio_Sfx` |
| 쏟기 사운드 | **구현** | 컵이 쏟기 시작할 때마다 `LetsEat` 1회. 같은 `Audio_Sfx`. 독립 쏟기 Play 미검증 |
| 라운드 랜덤 사운드 | **1P Play 확인** | `Delicious` 하나. 끝난 뒤 **4~8**초 랜덤. 같은 `Audio_Sfx` |
| HP −1 | **구현** | 1인 안 깎음. 2인+ 하위 50%. Results에서만 −1. 2~4P 미검증 |

### 헷갈리기 쉬운 점

| 항목 | 현재 진실 |
|------|-----------|
| 화면 | **4인 공용 단일 화면**. Orthographic 1대. 좌표는 카메라 Size **540** · `PlayField` `(960, 540)` |
| 쪽기 | 화면 밖에서 날아오는 `Peck_P*` **아님**. `Cursor_P*` 자식 `Pigeon` |
| 판정 | **커서 ↔ 바닥 면 더미** 겹침. 비둘기는 판정 안 함 |
| 레디 | 씬 안 커서 흰색 레디 **없음**. 메인 Enter로 4명 시작 |
| 연습 | **없음**. `IsPractice == false` 로 진입. OIIA·관짝춤과 다름 |
| `ShinNoodlePosition` / `BulNoodlePosition` | 각 컵이 자기 쏟기 때 화면 안 무작위. 면 부모 아님. 컵은 자식이라 같이 이동 |
| 영어 식별 | 씬·폴더 **Pigeon**. 표시명 **비둘기야 먹자** |
| 컵 역재생 | 신라면 `ShinReverse`, 불닭 `BulReverse` (Speed **-2**). 정방향 `Shin`/`Bul` Speed **2**. 코드 `Play(..., 0)`. 컴포넌트 `Animator.speed` **아님**. 대기 초는 클립 길이/상태 Speed |
| 쪽기 역재생 | 왼쪽 `PeckReverse`, 오른쪽 `PeckRightReverse` (각 클립, Speed -1). `Play(..., 0)`. 컴포넌트 speed −1 **아님** |
| 쪽기 좌우 | 커서 월드 X가 `playCamera.position.x`보다 크면 오른쪽 클립. 같거나 작으면 왼쪽. 런타임 스케일 반전 **아님** |
| 국물 | **신라면만**. 컵 정방향이 끝난 뒤 **첫 면**과 함께 `Play(Soup)`. 상태 Speed **2**. 클립이 퍼진 뒤 알파 0. 불닭은 국물 없음 |
| 그리기 순서 | 바닥 면은 스폰마다 `sortingOrder`를 1부터 올림. 컵 **1000** · 비둘기 **1001** · 입 면 **1002** · 커서 **1100**. **Play 확인**(2026-12-28) |
| 제한시간 바 | `BG` 위 `TimerBuffer`(하양 로드) 위 `TimerFill`(빨간 경과). 둘 다 Image **Filled**, 왼쪽부터. 하양은 경과보다 앞서 멈췄다 점프 |
| 제한시간 글자 | `Timer` 자식 `Text`. `0:00/0:30`처럼 경과 초(내림)/`roundDuration`. 슬래시 앞뒤 공백 없음 |
| 재생 머리 | `Bar` 자식 `Circle`. `roundTimerPlayhead`. 게임 시간 비율로 Anchored X **`-900`→`900`**. Y는 씬 값 |
| HP −1 | 1인 없음. 2인+ 하위 50%. 미니게임 안에서는 하트 안 깎음 |
| 점수 진동 | 점수가 **실제로 바뀔 때만** 해당 `Player1`…`Player4` 슬롯이 흔들림. `Score_P*`는 슬롯 자식이라 같이 움직임. 오름·내림 같음. 0점에서 불닭은 숫자 그대로라 진동 없음. **Play 확인**(2026-12-28) |
| 매움 스턴 | 불닭 적중 역재생이 끝난 뒤. `Fire` 켜짐. 그때 `fireSfxClip`(`Fire.mp3`) 1회. 쪽기 **10**회 자동. 스턴 쪽기만 `peckSpeed`의 **2**배. 이동 가능, A 무시, 면 안 먹음. 스턴 쪽기 `goo`는 없음. **Play 확인**(2026-12-28) |
| 쪽기 중 이동 | 일반 쪽기·스턴 모두 이동 가능. 판정은 정방향이 끝나는 순간의 커서 |

---

## 1. 한 줄 요약

유튜브 밈 ‘비둘기야 먹자’를 모티브로, 4인이 **각자 커서**로 바닥에 쏟아진 **신라면 또는 불닭 면 더미**를 비둘기 우산 손잡이 연출로 쪼아 최다 점수를 겨루는 아케이드 쟁탈전. 신라면은 가점, 불닭은 감점.

---

## 2. 입력

| 조작 | `BoothUsbGamepadLayout` | 개발 키보드(`Ctrl` 토글 1P) | 효과 |
|------|-------------------------|---------------------------|------|
| 이동 | `StickUp/Down/Left/Right` (8방향, 대각 정규화) | `W` `A` `S` `D` | `cursorSpeed`(기본 **120**)로 로컬 이동. `playCamera` 화면 안으로 Clamp. 참가 슬롯만. 쪽기·스턴 중에도 이동 |
| 쪼기 | `FaceA` (`button2`) | 키패드 `5` | Peck 정방향 후 판정, 역재생. 그 동안 A 잠금. 이동은 가능 |
| 시작 | 메인 메뉴 운영자 Enter | — | 씬 로드와 동시에 본게임 |
| 운영자 점수 | 키보드 `1`~`4` / 키패드 `1`~`4` | — | 참가 슬롯에 면 더미 1개분(`scorePerPile`, 기본 100). 더미는 안 지움. 디버그 ON이면 키패드 4 제외 |

---

## 3. 규칙

### 스폰·점수

- 신라면 컵과 불닭 컵은 **각자** 쏟기 사이클을 돈다. 종류를 무작위로 하나 고르지 않음. `Begin` 때 각 컵은 `pourStartDelayMinSeconds`~`MaxSeconds`(씬 0~1) 무작위 대기 후 자기 정방향. 역재생 뒤에는 `pourCooldown`에 같은 무작위 대기를 더한 뒤 다시 정방향. 그 컵의 Position만 `playCamera` 화면 안 무작위 **월드** 좌표로 옮김(컵도 자식이라 같이 이동). 정방향 `Shin` 또는 `Bul`. 컵 시작마다 `pourSfxClip`을 `peckSfxSource`로 `PlayOneShot`(비면 생략). 정방향 끝 → 신라면이면 **국물 `Soup` 1회**(연결돼 있으면), 불닭이면 국물 없음. 지터를 가까운 순으로 그 컵 프리팹을 `pilesPerPour`개 월드 `Instantiate` (`pileParent` 없으면 해당 Position의 parent). 기존 면은 따라가지 않음. → 역재생 → 그 컵만 끔. 두 컵 위치는 각자 무작위라 화면에서 겹칠 수 있음.
- 신라면 더미 **1개 = +100** (`scorePerPile`). 불닭 더미 **1개 = −100** (`buldakPenaltyScore`). 점수는 **0 아래 없음**. 0점이어도 면은 사라짐.
- 점수가 실제로 바뀌면 그 슬롯 `Player1`…`Player4`가 `scoreShakeAmplitude` / `Duration` / `Frequency`로 위치 진동. `Score_P*`는 따로 흔들지 않음. 오름·내림 같음. 연속 변동이면 처음부터 다시. 운영자 키 1~4도 점수가 오르면 진동. 0점에서 불닭은 진동 없음.
- 불닭을 먹으면 그 쪽기 역재생이 끝난 뒤 매움 스턴. `Fire` On. 그때 `fireSfxClip`을 `peckSfxSource`로 `PlayOneShot` 1회(비면 생략). 쪽기 정·역을 `spicyStunPeckCount`(기본 **10**)회 자동 반복. 스턴 쪽기 속도는 `peckSpeed` × `spicyStunPeckSpeedScale`(기본 **2**). 일반 쪽기는 `peckSpeed`만. 스턴 중 A 무시, 면 판정·섭취 없음, 입 면 Off. 스턴 쪽기 `goo` 없음. 좌우는 매번 커서 X로 다시 고름. 0점이어도 스턴. 끝나면 `Fire`·비둘기 Off.
- 커서가 면 더미와 **겹친 상태**에서 버튼 **1회당 최대 1개**.
- 연습용 랜덤 스폰 **없음**. 보너스 라면은 이후.

### 쪽기 연출

- `Pigeon`은 커서 자식. 평소 **비활성**. A 시점에 커서 월드 X가 화면 중앙보다 크면 `PeckRight`→`PeckRightReverse`, 아니면 `Peck`→`PeckReverse`. 정방향 **끝난 뒤** 커서↔면 검사. 쪽기 중에도 커서 이동 가능. `peckSpeed` **1**이면 클립 속도. 정방향·역재생의 애니와 대기 시간을 같이 나눈다. 쪽기가 끝나면 Animator `speed`는 1.
- 판정은 A를 누른 프레임이 아님. 비둘기 그림은 판정 안 함.
- **허공**: 입 `Noodle`·`BulNoodle` 둘 다 끄고 역재생.
- **적중**: 최상단 더미 1개 `Destroy` + 종류별 점수 + **역재생 동안** 종류에 맞는 입 면만 활성. 신라면은 `Noodle`(`ShinPickedNoodle`), 불닭은 `BulNoodle`(`BulPickedNoodle`).
- 일반 쪽기 시작마다 `peckSfxClips` 중 비지 않은 칸을 하나 `PlayOneShot`. 칸이 전부 비면 생략. 적중 여부와 무관. 스턴 자동 쪽기는 `goo` 없음. 스턴 시작 때만 `fireSfxClip` 1회.
- 라운드 중 `randomSfxClip` 하나. 시작 후 4~8초(`randomSfxIntervalMinSeconds` / `Max`) 중 랜덤으로 쉬었다가 재생하고, 클립이 끝난 뒤 같은 방식으로 다시. `peckSfxSource`. 비면 생략. 쪽기·쏟기와 겹칠 수 있음.

### 흐름 (연습 없음)

프로젝트 기본(연습→본)의 **Pigeon 예외**.

- 메인 메뉴 운영자 Enter → `PrepareRound(false)` → `Minigame_Pigeon` 로드. 4명 모두 참가.
- 씬 `Begin` 시점이 곧 본게임: 쏟기·쪽기. 점수는 `_score`와 `Score_P*` `{n}점`. 씬 안 Start 레디·`Begin` 재호출 없음.
- 제한시간 **30초**(`roundDuration`). 빨강 `roundTimerFill.fillAmount` = 경과/30. 하양 `roundTimerBuffer`는 그보다 앞선 로드 초/30. 글자 `roundTimerLabel`은 `0:00/0:30`에서 시작해 초마다 올라가고, 끝나면 `0:30/0:30`. `Circle` Anchored X는 같은 시간 비율로 **`-900`에서 `900`**. Y는 유지. 0초 → 쪽기 중단 · `FadeOverlay` Fade Out → `Results`.
- HP 규칙은 `PigeonHpLossRules`가 리포트에만 채운다. Result는 HP를 깎지 않는다.

### 예외

1. 같은 더미 동시 쪽기: 먼저 판정. 같은 프레임이면 낮은 `playerIndex`. 나머지는 허공.
2. 겹친 더미: 가장 최근 스폰(최상단) 1개.
3. 동점 순위: 공동 순위 (`ResultRankingUtility`). HP 하위 50% 자를 때는 점수 오름차순 후 낮은 `playerIndex`가 아래.

---

## 4. 씬 (2026-09-09 YAML 기준)

- **파일**: `Assets/Scenes/Minigame_Pigeon.unity` (Build Settings 등록)
- **로드 이름**: `Minigame_Pigeon`
- **에셋**: `Assets/Minigames/Pigeon/Sprites/` · 프리팹 `Noodle_Shin.prefab` · `Noodle_Bul.prefab` · 애니 `Assets/Minigames/Pigeon/Animations/`

```
Minigame_Pigeon
├── PigeonRoot
├── Audio_Sfx
├── Main Camera
├── PlayField
│   ├── Floor
│   ├── ShinNoodlePosition     Transform만. 활성. 자식 CupNoodle_Shin · Soup
│   │   ├── CupNoodle_Shin     **비활성**. CupNoodle.controller 상태 Shin
│   │   └── Soup               신라면 첫 면과 함께 Play. **시작 비활성**
│   ├── BulNoodlePosition      Transform만. 활성. 자식 CupNoodle_Bul
│   │   └── CupNoodle_Bul      **비활성**. CupNoodle.controller 상태 Bul
│   └── Cursors
│       └── Cursor_P1 … P4     CircleCollider2D Is Trigger
│           └── Pigeon         4마리 비활성 + Pigeon.controller
│               ├── Noodle     신라면 입 면. **비활성**
│               ├── BulNoodle  불닭 입 면. **비활성**
│               └── Fire       매움 스턴. **시작 비활성**
├── Canvas
│   ├── PlayerSlot
│   │   └── Player1 … Player4     비참가 시 슬롯 전체 Off. 점수 변동 시 진동
│   │       └── Background
│   │           └── Score_P1 … Score_P4   TMP `{n}점`
│   ├── YoutubeOverlay
│   │   ├── Timer
│   │   │   └── Text           TMP. `roundTimerLabel`
│   │   └── Bar
│   │       ├── Blur0
│   │       ├── Blur1
│   │       ├── BG             트랙
│   │       ├── TimerBuffer    하얀 로드. Image Filled
│   │       ├── TimerFill      빨간 경과. Image Filled
│   │       └── Circle         재생 머리. `roundTimerPlayhead`
│   └── FadeOverlay
└── EventSystem
```

| 오브젝트 | 역할 |
|----------|------|
| `PigeonRoot` | `PigeonSceneBootstrap` + `PigeonMinigameModule` (에디터 연결) |
| `Audio_Sfx` | `peckSfxSource`. Play On Awake 꺼짐. 소스 Clip 슬롯은 비어 있음. 재생은 `peckSfxClips` `PlayOneShot` |
| `Cursor_P*` | 조준·판정. CircleCollider2D. 스프라이트 1P 빨강 / 2P 파랑 / 3P 초록 / 4P 노랑. 가운데 투명. Sorting Order **1100** |
| `ShinNoodlePosition` | 신라면 쏟기 기준점. 고르면 **매 사이클 화면 안 무작위 월드 좌표**. 면의 부모 아님 |
| `BulNoodlePosition` | 불닭 쏟기 기준점. 고르면 **매 사이클 화면 안 무작위 월드 좌표**. 면의 부모 아님 |
| `CupNoodle_Shin` | 신라면 쏟기 애니. **시작 비활성**. Sorting Order **1000** |
| `CupNoodle_Bul` | 불닭 쏟기 애니. **시작 비활성**. Sorting Order **1000** |
| `Soup` | 신라면 국물. 첫 면과 함께 상태 `Soup` 1회. **시작 비활성**. `ShinNoodlePosition` 자식. Sorting Order **1** |
| `Pigeon` | 쪽기 연출. Sorting Order **1001** |
| `Pigeon/Noodle` | 신라면 적중 후 **PeckReverse 동안만**. **시작 비활성**. Sorting Order **1002**. 스프라이트 `ShinPickedNoodle` |
| `Pigeon/BulNoodle` | 불닭 적중 후 **PeckReverse 동안만**. **시작 비활성**. Sorting Order **1002**. 스프라이트 `BulPickedNoodle` |
| `Pigeon/Fire` | 불닭 매움 스턴 동안만. **시작 비활성**. Sorting Order **1002**. 스프라이트 `Fire`. 1P~4P 로컬 Position `(1.98, -1.29)` |
| `Score_P*` | 슬롯 점수 TMP. 형식 `{점수}점`. `Background` 자식 |
| `Player1`…`Player4` | 점수 HUD 슬롯. 비참가 시 **슬롯 전체** 비활성. 점수 변동 시 위치 진동 |
| `TimerFill` | 빨간 경과. `roundTimerFill`. 시작 fill 0. `Bar` 자식. 씬 **1800×10**, Y **-410** |
| `Circle` | 재생 머리. `roundTimerPlayhead`. X는 `playheadStartX` **-900** → `playheadEndX` **900**. Y는 유지 |
| `Text` | `Timer` 자식 TMP. `roundTimerLabel`. `m:ss/m:ss` |
| `TimerBuffer` | 하얀 로드. `roundTimerBuffer`. `BG`와 `TimerFill` 사이. 씬 색 약 **0.887** 회색, Anchored Y **-410**, **1800×10**. 시작은 첫 덩어리 **3**초 |
| `FadeOverlay` | `Canvas` 자식. `ScreenFader.canvasGroup` 연결됨 |

`FadeOverlay`의 `ScreenFader.canvasGroup` 은 연결됨.

---

## 5. 코드

경로: `Assets/_Project/Scripts/Minigames/Pigeon/`

| 심볼 | 역할 |
|------|------|
| `PigeonMinigameModule` | `IMinigameModule` + `partial`. `BuiltInId` = `pigeon` |
| `PigeonSceneBootstrap` | `PartySession` → `Begin` / `Tick` |
| `TickCursorMove` | D-Pad 홀드 → `localPosition`. 대각 `normalized`. 쪽기·스턴 중에도 이동 |
| `TickPour` / `SpawnNextPile` | 컵별 대기·정방향 → `PlayPourSfx` → 신라면만 첫 면 때 `PlaySoupOnce` → 그 컵 프리팹 `pilesPerPour`개 스폰 → 역재생 |
| `ApplyPileScore` | 신라면 `+scorePerPile`. 불닭 `max(0, score - buldakPenaltyScore)` |
| `PigeonMinigameModule.Peck.cs` | `TickPeck` · 좌 `Peck` / 우 `PeckRight` · `ResolvePeckHit` · 불닭 뒤 `BeginSpicyStun` |
| `PigeonMinigameModule.Hud.cs` | `{n}점`. 비참가는 `scoreHudSlots`(Player1…4) Off |
| `PigeonMinigameModule.ScoreShake.cs` | 점수 변동 시 `Player*` 슬롯 `anchoredPosition` Perlin 진동. rest 복귀 |
| `PigeonMinigameModule.RandomSfx.cs` | 라운드 중 `randomSfxClip` 1개. 끝난 뒤 간격 랜덤 |
| `PigeonMinigameModule.Timer.cs` | 빨강 경과/30. 하양 로드 점프. 글자 `FormatRoundClock`. `Circle`은 `MovePlayheadAlongRound`. `roundDuration` **30** |
| `PigeonMinigameModule.ExitSequence.cs` | hold 0.35 + Fade Out 1 → `OnComplete` |
| `PigeonHpLossRules` | 1인 skip. 2인+ `count/2`명 `HpLostThisSession` |
| `ClampToCamera` | `playCamera` Orthographic 뷰를 커서 부모 로컬로 Clamp |

Inspector: `cursors[4]` · `cursorSpeed` **120** · `playCamera`. 스폰: `shinNoodlePrefab` · `bulNoodlePrefab` · `cupNoodleShin` · `cupAnimatorShin` · `shinNoodlePosition` · `cupNoodleBul` · `cupAnimatorBul` · `bulNoodlePosition` · `pileParent` · `pilesPerPour` **5** · `spawnJitterRadius` **30** · `pileSpawnStagger` **0.15** · `pourCooldown` **4** · `pourStartDelayMinSeconds` **0** · `pourStartDelayMaxSeconds` **2** · `cupPourDuration` **0** · `soup` · `soupAnimator` · `pourSfxClip` · `fireSfxClip` · `randomSfxClip` · `randomSfxIntervalMinSeconds` **4** · `randomSfxIntervalMaxSeconds` **8**. 쪽기: `peckPigeons[4]` · `peckAnimators[4]` · `mouthNoodles[4]` · `mouthBulNoodles[4]` · `fireEffects[4]` · `peckCursorColliders[4]` · `peckDuration` **0** · `peckSpeed` **1** · `scorePerPile` **100** · `buldakPenaltyScore` **100** · `spicyStunPeckCount` **10** · `spicyStunPeckSpeedScale` **2** · `peckSfxSource` · `peckSfxClips` **5칸**. HUD: `scoreLabels[4]` · `scoreHudSlots[4]` · `scoreShakeAmplitude` **10** · `scoreShakeDuration` **0.18** · `scoreShakeFrequency` **28**. 타이머: `roundDuration` **30** · `roundTimerFill` · `roundTimerLabel` · `roundTimerPlayhead` · `playheadStartX` **-900** · `playheadEndX` **900** · `roundTimerBuffer` · `bufferFirstChunkSeconds` **3** · `bufferChunkMinSeconds` **1.5** · `bufferChunkMaxSeconds` **4** · `bufferJumpIntervalMinSeconds` **0.6** · `bufferJumpIntervalMaxSeconds` **1.8** · `exitScreenFader` · `sessionEndHoldSeconds` **0.35** · `exitFadeOutSeconds` **1**. 씬 저장값은 `cursorSpeed` **300** · `pilesPerPour` **10** · `pileSpawnStagger` **0.075** · `pourCooldown` **0** · `pourStartDelayMinSeconds` **0** · `pourStartDelayMaxSeconds` **1** · `peckSpeed` **4** · `roundDuration` **60**.

**이번 슬라이스에 없음**: 2~4P 부스 검증.

---

## 6. 열린 결정

| 주제 | 상태 |
|------|------|
| 4P 커서 노랑 | 씬 스프라이트 `Cursors_4P` |
| 비둘기 진입 방향 | 에디터 `Peck` / `PeckRight` |
| 보너스 라면 | 종류 미정. 이후 |

문서 갱신: **2026-12-28** (2~4P Fire 위치) · **2026-12-28** (매움 스턴 Fire 사운드 Play 확인) · **2026-12-28** (매움 스턴 Fire 사운드) · **2026-12-28** (매움 스턴 Play 확인) · **2026-12-28** (매움 스턴 쪽기 10회·속도 2배) · **2026-12-28** (라면 쏟기 주기 2배) · **2026-12-28** (불닭 매움 스턴) · **2026-12-28** (Player 슬롯 점수 진동 Play 확인) · **2026-12-28** (점수 변동 `Player*` 슬롯 진동) · **2026-12-28** (점수 변동 `Score_P*` 진동) · **2026-12-28** (입 면 신라면·불닭 분기) · **2026-12-28** (면 Sorting Order Play 확인) · **2026-12-28** (면 Sorting Order가 컵·비둘기·커서 위로 올라가지 않게) · **2026-12-25** (신라면·불닭 독립 쏟기) · **2026-12-25** (신라면·불닭 두 종류) · **2026-10-26** (라운드 `Delicious` 1P Play 확인) · **2026-10-26** (라운드 랜덤 클립 1개) · **2026-10-26** (쪽기 `peckSpeed`) · **2026-10-26** (쏟기 `LetsEat` 1P Play 확인) · **2026-10-26** (쏟기 시작 `pourSfxClip` 1회) · **2026-10-26** (쪽기 `goo` 랜덤 1P Play 확인) · **2026-10-26** (쪽기 등장 사운드 5클립 랜덤) · **2026-10-26** (`Circle` X 1P Play 확인) · **2026-10-26** (`Circle` X `-900`→`900`) · **2026-10-26** (`Circle` X `-410`→`410`) · **2026-10-26** (`Circle`이 빨간 끝 추적) · **2026-10-26** (제한시간 글자 1P Play 확인) · **2026-10-26** (제한시간 글자 `m:ss/m:ss`) · **2026-10-26** (하단 바 하얀 로드 1P Play 확인) · **2026-10-26** (하단 바 하얀 로드 점프) · **2026-09-13** (HP −1 1인 skip·2인+ 하위 50%) · **2026-09-13** (타이머·HUD·Results 1P Play 확인) · **2026-09-13** (HUD 슬롯 단위 On/Off) · **2026-09-13** (제한시간 바·Results) · **2026-09-13** (1P Play 확인) · **2026-09-13** (점수 HUD) · **2026-09-12** (국물 Soup 1회) · **2026-09-12** (좌 Peck / 우 PeckRight) · **2026-09-10** (쪽기 Peck→판정→PeckReverse) · **2026-09-10** (NoodlePosition 화면 무작위·면 월드 스폰) · **2026-09-10** (중앙부터 차례 스폰) · **2026-09-10** (역재생 정규화 0) · **2026-09-09** (`CupNoodleReverse` Play) · **2026-09-09** (면 스폰) · **2026-09-09** (playCamera·id Play 확인) · **2026-09-09** (커서 이동 Play 확인) · **2026-09-09** (커서 이동) · **2026-09-09** (연습 없음) · **2026-09-07** (사용자 씬이 계약) · **2026-09-06** (초안 Hierarchy, 폐기)
