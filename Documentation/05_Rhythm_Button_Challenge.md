# 05_Rhythm_Button_Challenge

> **문서 기준일**: 2026-12-25 — 리메이크2 마무리. O/X·O 펄스·점수 글자 색 **Play 확인**. 24박 클립 미사용.  
> 씬·프리팹 조립은 에디터 작업(채팅 Step-by-Step). 본 문서에는 에디터 클릭 절차를 두지 않는다.

---

## 0. 현재 상태 스냅샷

| 영역 | 상태 | 비고 |
|------|------|------|
| **전체** | **리메이크2 마무리** | 점수 글자 색 · 칸 O/X · O 펄스 **Play 확인**(2026-12-25). 이후는 fix |
| 목표 기획 | **확정** | 무페이즈 5스테이지 · 연습 없음 · 성공/실패 · 4×2 · 슬롯 Outline 1개(최신) |
| C# (`IMinigameModule`) | **Play 확인** | bias · Icon Reveal · shake · HP 1P skip. 한 박 첫 입력 |
| 메뉴 카탈로그·씬 로드 | **Play 확인** | MainMenu · `scorePanels`·`playerSlots` 등 |
| 오디오 | **Play 확인** | `RBC_Track` Begin 1회 · ESC/종료 Stop · 클록 싱크 |
| 화면 장식 | **Play 확인** | `DecorationLoopShake` 루프 진동 |
| 씬 Hierarchy | **배치 완료** | 보드·장식·Phase·PlayerSlot. Module은 사용자가 `RBC_Root`에 붙임 |

### 헷갈리기 쉬운 점

| 항목 | 진실 |
|------|------|
| 이 문서 | **목표 스펙**. 구 5단 판정·페이즈2·SPEED UP은 **폐기** |
| 레포 플레이 | **Play 확인**(2026-09-18). 1P·에디터 단독 범위 **완료**. 2~4P 부스 다패드는 **미검증** |
| 보드 | 목표 **4열×2행**. 구씬은 가로 1줄 8칸 |
| 판정 그림 | Input 판정 때 칸마다 플레이어별 `Np_O` / `Np_X`. 슬롯 테두리 깜박임도 유지 |
| 연습 | **없음** (Pigeon과 같은 기획 예외). 미완성이 아님 |
| 페이즈 | **게임 페이즈 없음**. 오브젝트 `Phase`는 스테이지 HUD `n/5` |
| HUD | `Phase` TMP `{n}/5` |
| 슬롯 테두리 | 슬롯당 Outline **1개**. 성공 녹 · 실패 빨. 0.2초 검정 페이드. **8박 이력 없음** |

---

## 1. 한 줄 요약

4인이 공용 **4×2 보드**에 공개된 8박 버튼 패턴을 외운 뒤, 같은 순서를 박 안에 눌러 **성공/실패**로 점수를 겨루는 리듬 게임.

---

## 2. 입력

Input 구간·해당 박 윈도우가 열린 참가 슬롯만 읽는다. Reveal·Intro에서는 무시. **한 박의 첫 입력만** 판정하고 나머지는 무시.

| RBC 버튼 | `BoothUsbGamepadLayout` | 개발 키보드(`Ctrl` 토글 1P) |
|----------|-------------------------|------------------------------|
| A | `FaceA` | 키패드 `5` |
| B | `FaceB` | `B` |
| X | Trigger (`PrimaryTriggerWasPressed`) | `V` |
| Y | `FaceY` | (매핑표 `03`) |
| L / R | `ShoulderL` / `ShoulderR` | `Q` / `E` |
| 방향 | `StickUp/Down/Left/Right` | `W` `A` `S` `D` |

운영자 **ESC**: 세션 종료 → Result. 연습 전환 Enter **없음**.

운영자 **숫자 1~4**(키패드 동일. 개발 키보드 디버그 ON이면 키패드 4 제외): 참가 슬롯에 `scoreSuccess` 1회. 박 판정·연속 성공·8박 보너스·테두리는 그대로다. 성공 팝업과 점수 숫자만 갱신한다.

---

## 3. 규칙

### 흐름 (연습 없음)

프로젝트 기본(연습→본)의 **RBC 예외**. Pigeon과 같음.

```
메인 Enter → PrepareRound(false) → Minigame_RhythmButtonChallenge (4명 참가)
  → (`preIntroDelaySeconds`) → Intro 8박 (입력 없음)
  → Stage 1 Reveal → Stage 1 Input → Stage 2 Reveal → …
  → … Stage 5 Reveal → Stage 5 Input
  → CompleteSession → Results
```

- 페이즈 · SPEED UP · pitch 배속 **없음**.
- 스테이지 5 Input 끝 → Result 직행. Reveal↔Input·스테이지 사이 **추가 대기 없음**. Intro→Reveal **없음**.
- `preIntroDelaySeconds`: Begin 직후 Intro 시작 전 대기(초). **0** 즉시.
- HUD TMP `Phase`: Intro 중 씬 텍스트 유지. Reveal부터 `{stageIndex}/5`.

### 보드

```
[0] [1] [2] [3]     ← 1~4박 (위줄 왼쪽→오른쪽)
[4] [5] [6] [7]     ← 5~8박 (아래줄 왼쪽→오른쪽)
```

칸 안: 각 `Square`의 `Icon` 아래 A/B/X/Y/LB/RB/방향 자식. **정답 버튼만 SetActive(true)**, 나머지 Off. 스프라이트 교체 아님. 이름 조회는 `Icon` 아래에서만( `Outline` 의 Left/Up 등과 구분).

| 구간 | ButtonIcon | Square `Outline` |
|------|------------|------------------|
| Intro | 비표시 | 없음 · **Square_1~8**은 각자 박(0~7)에 `Square_Intro` 애니 1회 |
| Reveal | 0~현재박 순차 공개 · 해당 칸 `Icon` Animator **`Reveal`** 매 박 | 없음 |
| Input | 8칸 전부 | 눌러야 하는 현재 박만 |

### 패턴 (레거시)

세션 시드 랜덤. 스테이지 시드: `_sessionSeed * 397 ^ stageIndex` (페이즈 항 없음).

| Stage | 풀 |
|-------|----|
| 1 | A, B |
| 2 | A, B, X, Y |
| 3 | + L, R |
| 4, 5 | + Up, Down, Left, Right |

**연속 3박 같은 버튼 금지** (최대 32회 재시도).

### 판정

한 박 = 비트클록 구간. **성공 / 실패**만. Perfect·Fast·Slow·Miss·Wrong·ms 창 없음.

- **판정 박**: `floor((입력시각 + inputTimingBiasSeconds − 구간시작) / beatDurationSeconds)` (0~7). **클록 `_beatIndex`와 같을 때만** 성공/실패 처리(다르면 무시·오답 처리 안 함).
- **성공**: 그 박의 **첫 입력이 정답**.
- **실패**: (위 조건에서) 첫 입력이 **오답**, 또는 **박 종료까지 입력 없음**.
- 같은 박의 둘째 입력부터 **무시**. Extra 점수·테두리 **없음**.
- `Tick`: 비트클록 → 입력 순(박 경계 프레임 정합).

### 점수 · HP (레거시 숫자)

| 항목 | 씬 저장값 | 코드 필드 초기값 |
|------|-----------|-------------------|
| 성공 `scoreSuccess` | **100** | 10,000 (씬이 덮음) |
| 실패 `scoreFail` | **−50** | −10,000 (씬이 덮음) |
| 8박 전부 성공 `scoreEightBeatBonus` | **300** | 30,000 (씬이 덮음) |
| 점수 하한 | 0 | 0 |

플레이에 쓰이는 값은 씬 저장값이다. 이론 최대 = `5 × (8×100 + 300)` = **5,500**.

HP (`RhythmButtonChallengeHpLossRules`): 리포트에만 채운다. Result는 HP를 깎지 않는다.

### 판정 UI

`Square` 프리팹 칸마다 플레이어별 마크가 있다. `RhythmButtonChallengeBoardCellBindings`의 `Mark1O`~`Mark4X`.

| 오브젝트 | 위치 | 스프라이트 |
|----------|------|------------|
| `1p_O` / `1p_X` | 좌상 | O `Judgment_OX_0` · X `Judgment_OX_1` |
| `2p_O` / `2p_X` | 우상 | 같음 |
| `3p_O` / `3p_X` | 좌하 | 같음 |
| `4p_O` / `4p_X` | 우하 | 같음 |

- Begin · Intro · Reveal 시작: 8칸 O/X 전부 Off.
- Input에서 그 박 성공: 해당 칸의 그 플레이어 `Np_O` On, `Np_X` Off. **O만** 크기 펄스 1회. `localScale` `1` → `oxPulseScale` → `1`. 전반에 커지고 후반에 돌아온다.
- Input에서 오답 또는 박 종료까지 무입력: `Np_X` On, `Np_O` Off. X는 펄스 없음.
- 그 스테이지 Input 8박 동안 이미 판정된 칸의 마크는 유지. 다음 Reveal에서 전부 Off. 끌 때 O 스케일은 `1`로 되돌린다.
- 운영자 숫자 1~4 점수 부여는 O/X를 바꾸지 않는다. 비참가 슬롯 마크는 켜지 않는다.

| 필드 | 코드 기본 | 씬 저장값 |
|------|-----------|-----------|
| `oxPulseSeconds` | 0.15 | **0.15** |
| `oxPulseScale` | 1.25 | **1.25** |

`oxPulseSeconds`가 0 이하면 펄스 없이 스케일 1.

`PlayerSlot` / `1P`~`4P`: Unity `Outline` **슬롯당 1개**.

- 성공 → 테두리 **녹색** → **0.2초** 대기색(검정) 페이드
- 실패 → 테두리 **빨간** → 같은 페이드

검정으로 **즉시 바꾸지 않음**. 다음 박 판정이 나오면 그 색부터 페이드를 다시 시작한다. 비참가 슬롯은 숨김(Pigeon과 같은 취지).

`RhythmButtonChallengeScorePanelBindings`: `ScoreText` · `PopupSuccess` · `PopupFail` · `PopupBonus`(Animator). 모듈 `scorePanels[4]`. 성공/실패/8박 보너스 시 해당 Animator `ScoreEffect` 재생. TMP 문구는 에디터. `scorePopupVisibleSeconds`.

점수 글자 `P1_Score`~`P4_Score` 색은 씬 값이다. 코드는 `{n}점`만 넣고 색을 바꾸지 않는다. 칸 배경·평소 Outline·팝업 글자 색은 그대로다.

| 슬롯 | `m_fontColor` |
|------|----------------|
| `P1_Score` | `(0.78431374, 0, 0)` |
| `P2_Score` | `(0, 0.78431374, 0.78431374)` |
| `P3_Score` | `(0, 0.78431374, 0)` |
| `P4_Score` | `(0.78431374, 0.78431374, 0)` |

`playerSlots` 루트 RectTransform: 판정별 Perlin 임펄스(`slotShakeOnSuccess` · `slotShakeOnFail` · `slotShakeOnBonus`). 슬롯마다 독립.

### 비트클록

경과 `Time.unscaledTimeAsDouble` → 박 인덱스. **박마다 `AudioSource.Stop`/`Play`로 시간을 만들지 않음.**

`beatDurationSeconds` Inspector. 기본 **0.5**. 0 이하면 진행 안 함(LogError). **박 길이는 클립 길이로 자동 설정하지 않음** — 트랙 BPM에 맞게 에디터 튜닝.

### 오디오

- **에셋**: `Assets/Minigames/RhythmButtonChallenge/Sounds/RBC_Track.mp3` (풀 세션). `Sounds/Clips/0_*`~`2_*` 24개는 **미사용**(구 박 클립).
- **재생**: `Begin` → `musicSource`에 `sessionTrack` 1회(`loop` false). 종료(ESC·마지막 Input) → `Stop`.
- **타이밍**: 게임 박은 **비트클록만**. 트랙은 구독(동기)만 하며, Stop/Play로 박 인덱스를 만들지 않음.

### 화면 장식

`Decoration` + `RhythmButtonChallengeDecorationLoopShakeBindings`: `LoopShakeTargets`에 자식 RectTransform Inspector 연결. 모듈 `decorationLoopShake` · `decorationLoopShakeAmplitude` · `decorationLoopShakeFrequency`로 **공통 루프 Perlin 진동**. 세션 Begin~종료.

---

## 4. 씬

- **파일**: `Assets/Scenes/Minigame_RhythmButtonChallenge.unity` (Build 등록)
- **로드 이름**: `Minigame_RhythmButtonChallenge`
- **에셋(현)**: `Assets/Minigames/RhythmButtonChallenge/` (씬이 쓰는 쪽). `Assets/RhythmButtonChallenge/` 는 중복 복사 — 정리 후속.

**목표 Hierarchy (이름은 구현 슬라이스·에디터에서 확정, 코드는 SerializeField)**

```
Minigame_RhythmButtonChallenge
├── Main Camera
├── EventSystem
├── RBC_Root                 Module + Bootstrap. `musicSource`·`sessionTrack` 에디터 |
├── MusicSource              AudioSource (Play On Awake off)
└── Canvas  1920×1080
    ├── Background
    ├── Decoration           Speaker · Electric · ExclamationMark · Bulb
    ├── Cells                Square_1 … Square_8 (각 `1p_O`/`1p_X` … `4p_O`/`4p_X`)
    ├── Phase                TMP `n/5`
    ├── PlayerSlot           1P … 4P (각 Outline 1 + P*_Score)
    └── FadeOverlay
```

`1P`~`4P`는 왼쪽부터. 각 자식 `P1_Score` … `P4_Score`. Module·Bootstrap은 `RBC_Root` 같은 오브젝트. Find 없음.

`RhythmButtonChallengeSceneBootstrap`: `PartySession` 없으면 `Begin` 안 함. 메뉴 경유 진입.

---

## 5. 코드

경로: `Assets/_Project/Scripts/Minigames/RhythmButtonChallenge/`

| 심볼 | 역할 |
|------|------|
| `RhythmButtonChallengeMinigameModule` | `BuiltInId`. Begin에서 Intro 클록 시작 |
| `.BeatClock.cs` | 구간 8박 → 다음 Reveal/Input 또는 `CompleteSession`. Intro·Reveal 시작 때 `HideAllOxMarks` |
| `.Hud.cs` | 클록·점수·HP · `phaseLabel` · `playerSlots` · `scorePanels` · `scorePopupVisibleSeconds` |
| `.Board.cs` | `boardSquares` 8칸. `Icon` Animator `Reveal` · 자식 이름(A/B/X/Y/LB/RB/방향). Outline은 Input 현재 박. `HideAllOxMarks` · `ShowOxMark` · O 펄스 `oxPulseSeconds` · `oxPulseScale` |
| `.Pattern.cs` | Reveal 시작 때 `GeneratePatternForStage` |
| `.Input.cs` | Input 구간만 10키. 한 박 첫 입력만 |
| `.Judgment.cs` | `ApplySuccess`/`ApplyFail` · 칸 O/X · 8박 보너스 (`score*` 필드) |
| `.SlotUi.cs` | 슬롯 Outline 녹/빨. 0.2초 검정 페이드. 총점 `{n}점` |
| `.ScorePopup.cs` | 성공/실패/보너스 Animator `ScoreEffect` |
| `.SlotShake.cs` | 판정별 슬롯 UI 진동(Inspector 3종) |
| `.DecorationLoopShake.cs` | Decoration 자식 공통 루프 진동 |
| `RhythmButtonChallengeDecorationLoopShakeBindings` | `LoopShakeTargets[]` |
| `.Audio.cs` | `musicSource` · `sessionTrack`. Begin Play / 종료 Stop |
| `.ExitSequence.cs` | `exitScreenFader` 씬에 연결됨 |
| `RhythmButtonChallengeSceneBootstrap` | `PartySession` → `Begin`/`Tick`. `FindObjectOfType` 없음 |
| `RhythmButtonChallengeHpLossRules` | 1인 skip · 2인+ 하위 50% |
| `RhythmButtonChallengeScorePanelBindings` | `ScoreText` · 팝업 Animator 3. 모듈 `scorePanels` |
| `RhythmButtonChallengeBoardCellBindings` | `Mark1O`~`Mark4X`. `Square` 프리팹에 연결. 이름 AutoWire 없음 |
| `GameFlowDirector` | id → 씬, `practice = false` |

**삭제됨**: `.AudioFlow.cs` · `.Gameplay.cs` · `.Ui.cs` (박마다 클립, 5단 판정, `GameObject.Find`)

유지 계약: `IMinigameModule` · `MinigameSessionReport` · `BoothUsbGamepadLayout` 10키 · 씬 이름.

**없음**: 24박 클립 · 판정 SFX · 트랙↔세션 길이 자동 동기화.

---

## 6. 열린 결정

| 주제 | 상태 |
|------|------|
| 2~4P 부스 동시 | **후순위** — 패드 있을 때 HP 하위 50%·다패드 입력 |

문서 갱신: **2026-12-25** (리메이크2 Play 확인·마무리) · **2026-12-25** (O 한 번 펄스) · **2026-12-25** (칸 O/X 판정 표시) · **2026-12-24** (점수 글자 플레이어 색 Play 확인) · **2026-12-24** (점수 글자 플레이어 색) · **2026-09-17** (RBC_Track 오디오) · **2026-09-14** (Extra 삭제) · **2026-09-14** (Extra 빨강·0.2초 페이드) · **2026-09-13** (입력·슬롯 색·점수) · **2026-09-13** (보드 아이콘·Input Outline) · **2026-09-13** (비트클록) · **2026-09-13** (구 로직 삭제·스텁) · **2026-09-13** (목표 스펙 전면 재작성)
