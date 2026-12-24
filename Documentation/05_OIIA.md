# 05_OIIA

> 문서 기준일: 코드·씬 파일 직접 분석 (추측 없음). **에디터 조작 가이드·플레이 검증 체크리스트는 본 문서에 두지 않는다** (`Project_Master_Context.md` §2·§3). 검증 타임라인은 `02_개발_진행_일지.md`.  
> **갱신**: 2026-12-24 — 입력 스택 히트 때 그 열 `EffectL`/`EffectR`가 알파 1로 켜지고 `inputStackEffectFadeSeconds` 동안 알파 0으로 줄어든 뒤 꺼진다.

---

## 0. 현재 상태

> **상태**: 개인 티어, 게이지·스피커·점수 이펙트 **Play 확인**(2026-11-29). 입력 스택(인스펙터 `Sprite`) **Play 확인**(2026-11-30). L/R 시스템 제거, 입력 스택 연속 상승, Effect 페이드 **Play 확인**(2026-12-24).

### 한 줄 요약

4명이 세로 4분할 슬롯에서 SNES **십자키·ABXY 8키**를 연타한다. 인정된 입력의 스프라이트가 슬롯 왼쪽(십자키)·오른쪽(ABXY) 아래에서 생겨 계속 위로 올라간다. 그림은 `OiiaMinigameModule` 인스펙터의 `Sprite` 슬롯이다. 빌드업은 우주 배경만 있고 입력이 없다. 연타가 시작되면 슬롯마다 게이지로 개인 티어 1·2·3이 오르내린다. 입력마다 `oiiaiooiiiai`가 진행되고 12글자마다 보너스가 붙는다. L/R은 읽지 않는다.

| 항목 | 값 |
|------|-----|
| 빌드업 | 씬 `tier1DurationSeconds` **6.5** (코드 기본 5). `Bg_2`만. 입력·고양이·관중·빔·Scream·흔들림 없음. 개인 티어는 1, 게이지 0, 감소 없음 |
| 연타 | `mainRoundDurationSeconds`. 씬 **26**. 십자키·ABXY 8키 정답. 티어 게이지는 슬롯마다 따로 |
| 게이지 | 티어별 `playerTier1/2/3`. 코드 기본 최대 **100** · 입력 **+8** · 초당 **20** 감소. 씬은 최대 **1000** · 입력 **+50** · 초당 **100/500/800**. 그 티어 최대를 넘긴 양만 다음 티어로 이월. 0이면 한 단계 하락 후 **아래 티어** 최대에서 다시 감소. 3도 하락. 1에서 0이면 1에 머무름. 하락으로 채운 최대는 승급이 아님. 화면은 지금 티어 이하 칸을 켜 두고, 더 높은 칸만 끈다. 채움은 지금 티어만 `Gauge / GaugeMax`. 그 아래는 가득 |
| 개인 티어 1 | `BG_1`. `Bg_2`·`Bg_3` 끔. 빔·관중·Scream 없음. 입력마다 `SpinOnce` |
| 개인 티어 2 | `Bg_2`. 빔·관중·Scream 없음. `SpinOnce`. 스피커는 티어 2 수치. 본체는 슬라이드만 |
| 개인 티어 3 | `Bg_3`. 네온 Beam · 관중 상승·Perlin · Scream · `SpinLoop`. 스피커는 티어 3 수치. 0이면 티어 2로 내려가고 관중은 즉시 숨김 |
| BGM | 라운드 시작과 함께 `mainBgmClip` 루프. 씬 `bgmStartTimeSeconds` **27** (코드 기본 0). 한 바퀴 뒤 곡의 처음으로 복귀 |
| 입력 | 십자키·ABXY 8키는 연타 정답(한 프레임 첫 1키). L/R은 무시 |
| 입력 스택 | 그 1키만. 십자키→`InputStackL`, ABXY→`InputStackR`. 그림은 `inputStackUp/Down/Left/Right/A/B/X/Y` `Sprite`. 비어 있으면 그 키는 스택에 안 넣음. 생성 y는 `Icon_0` 집(프리팹 **80**). 간격은 `Icon_1`−`Icon_0` 프리팹 **80**. `inputStackRiseSpeed`(코드 기본 **1000**, 씬에 필드 없으면 코드 기본)로 멈추지 않고 상승. `Icon_7` 집 y(프리팹 **640**)를 넘으면 숨김. 같은 열 맨 아래 아이콘이 생성 y+간격보다 낮으면 대기열에 넣었다가 간격이 나면 순서대로 생성. 열이 비어 있으면 바로 생성. 열마다 Image 8개. 히트 그 프레임에 그 열 `EffectL`/`EffectR`를 켜고 알파 1, `inputStackEffectFadeSeconds`(코드 기본 **0.1**) 동안 알파 0까지 줄인 뒤 비활성. 페이드 중 다시 누르면 알파 1부터. 운영자 점수·빌드업은 스택에 없음 |
| 점수 | 일반 연타: 누르기 전 티어 `HitScore`. 코드 기본 100. 씬은 티어 1·2·3이 **100/200/500**. 12글자 완성 추가 +500(티어 무관). 운영자 점수는 현재 티어 `HitScore`만. 게이지·패턴은 올리지 않음 |
| Dev God | Backspace. `_roundElapsed`·연타 타이머·게이지 감소가 멈춤. 입력 게이지 증가는 유지. BGM은 계속 |

`Fever*` 코드 이름은 게이지·Scream·떼창에 남아 있다. `IsFeverActive`는 개인 티어 3이다. 화면의 피버 모드 글자는 없다.

---

## 1. 게임 목적

- 빌드업이 끝난 뒤 연타 동안 십자키·ABXY 8키를 최대한 많이 누른다. 게이지를 채워 개인 티어를 올린다.
- 입력마다 스피커·가이드·떼창이 반응한다.
- 종료 후 점수가 높을수록 Result 등수가 높다.
- HP (`OiiaHpLossRules`): 최종 점수 ≤ **8000**, 또는 참가 2명 이상일 때 하위 50%(2→1, 3→1, 4→2). Result에서만 HP −1. HP 0 → GAME OVER.
- HP 컷 8000은 조정 보류 (`Project_Master_Context.md` §6).
- 씬 안 연습 없음. 메인 JOIN/READY/Enter 후 바로 본게임.

---

## 2. 플레이 흐름

```
메인 Enter → Minigame_O.I.I.A.
  OiiaSceneBootstrap → Begin
    빌드업: 우주, 입력 없음, 개인 티어 1, 게이지 0
    tier1DurationSeconds <= 0 이면 그 프레임에 EnterTier2

Tick (Dev God이 꺼져 있을 때 _roundElapsed 증가)
  elapsed >= 빌드업 → EnterTier2
    관중·Scream·SpinLoop는 아직 없음
  연타에서만 남은 시간 감소 → 0 또는 Escape → CompleteSession → Results
  입력(게이지 증가·승급) 다음 같은 프레임에 게이지 감소·하락
```

슬롯 Tick: `TickGameplay`(연타만) · 운영자 점수 · `TickPlayerTierGauge` · 고양이 · Spotlight · 배경 · 스피커 · 관중 · HUD. 그다음 `UpdateTierBgm`.

BGM은 빌드업을 포함해 라운드가 돌아가는 동안 재생된다. 시작 위치는 클립의 `bgmStartTimeSeconds`이다.

---

## 3. 화면

데이터는 `PartySession` 플레이어 0~3. 화면은 세로 4분할 (왼쪽이 1P). 씬 `Minigame_O.I.I.A..unity` · `Panel_O.I.I.A._4Way`. 슬롯 루트 `RectMask2D`로 옆 슬롯을 자른다. 비참가는 `WAITING`.

| 이름 | 역할 |
|------|------|
| `Background` | 전광판. `BG_1`은 항상 켜 둔다. `Bg_2`는 티어 2·빌드업. `Bg_3`는 티어 3 |
| `ElectricBoards` | `Score/Score_Text` · `Combo/Combo_Text` · `Pattern/Pattern_Text` |
| `Guage` | `Gauge_L/R` 안 `GaugeFill_*_1~3`. `Frame`은 채우지 않음 |
| `Spekers` | `SpeakerL_1~3` / `SpeakerR_1~3`. 각 Body · WooferTop · WooferBottom |
| `Crowd` | 개인 티어 3에 상승 후 Perlin. 내려가면 즉시 숨김 |
| `SpotlightL` / `SpotlightR` | 자식 `Fixture` · `Beam` |
| `Cat` · `Waiting` | 고양이 · 비참가 |
| `InputStackL` / `InputStackR` | 입력 스택. 자식 `Icon_0`~`Icon_7`. `Icon_0`이 맨 아래. 각 열에 `RectMask2D` |

개편 전 캡처 `Documentation/images/oiia/` 는 현재 화면이 아니다.

---

## 4. UI 바인딩

`OiiaSlotPanelBindings` → `SlotUiBindings`. 참조는 프리팹 Inspector에 저장된다. `Awake`는 루트 `Waiting`과, 비어 있을 때만 `Cat`만 채운다.

| 필드 | 역할 |
|------|------|
| `WaitingText` · `CatAnimator` | 루트 `Waiting` · 루트 `Cat` |
| `DjBoxRoot` | 슬롯 루트. 분출 글자 좌표 |
| `HudScoreText` | `ElectricBoards/Score/Score_Text`. 자식 `T1`~`T3` 각 4개는 입력 점수 이펙트 |
| `HudComboText` | `ElectricBoards/Combo/Combo_Text`. `{n}<size=55%> COMBO</size>`. 0이면 숨김 |
| `TierGaugeLeft[3]` · `TierGaugeRight[3]` | `Guage/Gauge_L/GaugeFill_L_1~3` · `Guage/Gauge_R/GaugeFill_R_1~3`. 지금 티어 이하 칸은 켜 둔다. 더 높은 칸만 끈다. 채움은 지금 티어만 `Gauge / GaugeMax`. 그 아래는 1 |
| `SubPatternGuideText` | `ElectricBoards/Pattern/Pattern_Text`. 맞춘 접두만 대문자 |
| `SpeakerLeft[3]` · `SpeakerRight[3]` | `Spekers/SpeakerL_1~3` · `SpeakerR_1~3`. 티어 n까지 켜짐 |
| `StageScreenRoot` | `Background` |
| `StageBackgroundSpace` · `StageBackgroundClub` | `Background/Bg_2` · `Background/Bg_3`. `BG_1`은 코드가 끄지 않음 |
| `CrowdRoot` · `CrowdImage` | 루트 `Crowd` |
| `SpotlightL/R` Root·Fixture·Beam | 루트 `SpotlightL/R`. 연타 중 Fixture. Beam은 개인 티어 3만 |
| `InputStackLeft` · `InputStackRight` | `InputStackL/R`의 `Icon_0`~`Icon_7` `Image`. 인덱스 0이 맨 아래 |
| `InputStackEffectLeft` · `InputStackEffectRight` | `InputStackL/EffectL` · `InputStackR/EffectR` `Image` |

---

## 5. 입력

| Id | 부스 경로 |
|----|-----------|
| A/B/Y | Face A/B/Y |
| X | Primary Trigger |
| Up/Down/Left/Right | Stick 방향 |

| 입력 | 동작 |
|------|------|
| 연타의 십자키 4키 | 정답 연타(한 프레임 첫 1키). 개인 티어 게이지(`GaugePerHit`) 충전 |
| 연타의 ABXY 4키 | 정답 연타(한 프레임 첫 1키). 개인 티어 게이지(`GaugePerHit`) 충전 |
| 연타의 L / R | 무시. 점수·게이지·스택 없음 |
| 빌드업 | 입력 무시. 게이지 감소 없음. 입력 스택은 `Begin`에서 비움 |
| 연타 8키 히트 | `PushInputStack`. 십자키는 왼쪽 열, ABXY는 오른쪽 열에 해당 `Sprite`. 운영자 점수는 호출하지 않음 |
| Escape | 세션 종료 |
| Backspace | Dev God. 에디터·Development 빌드 |
| 키보드 `1`~`4` | 운영자 점수. 살아 있는 슬롯의 현재 티어 `HitScore`. 패턴·콤보·12글자 보너스·게이지는 진행하지 않음. 키패드 동일, 디버그 ON이면 키패드 4 제외 |

EMPTY 슬롯은 무시한다.

---

## 6. 연출

| 시스템 | 동작 |
|--------|------|
| 위치 진동 | 배경·슬롯 UI·스피커 본체는 흔들리지 않음. `OiiaMinigameModule.UiShake`는 삭제 |
| Speakers | `SpeakerL/R_1~3`. 티어 n이면 1~n이 제자리로 들어오고, 더 높은 번호는 나간다. 왼쪽은 왼쪽, 오른쪽은 오른쪽. 거리 `speakerSlideDistance`(기본 400) · 시간 `speakerSlideSeconds`(기본 0.4). 본체 오프셋 없음. 패턴 스텝마다 우퍼 펄스 · O/I/A 글자 비행과 Perlin · 현재 티어 `speakerTier1/2/3` |
| Spotlight | 연타 중 Fixture. Beam 스트로보는 개인 티어 3 |
| StageBackground | 빌드업 `Bg_2`. 연타 티어 1은 `Bg_2`·`Bg_3` 끔(`BG_1`). 티어 2 `Bg_2`. 티어 3 `Bg_3` |
| Crowd | 개인 티어 3 진입 시 Rising → Active(Perlin). 이탈 시 즉시 숨김. 퇴장 페이드 없음 |
| CatAnimator | 빌드업 숨김. 연타 티어 1·2는 입력마다 `SpinOnce`. 티어 3은 `SpinLoop` |
| InputStack | 슬롯 아래 좌·우. 생성·간격·사라짐 y는 `Begin`에 읽은 프리팹 `Icon_0`/`Icon_1`/`Icon_7` 집. 아이콘은 생성 즉시 `inputStackRiseSpeed`로 상승. 연타로 간격이 부족하면 대기열. 좌·우 열은 따로. 히트 때 그 열 Effect가 알파 1에서 `inputStackEffectFadeSeconds` 동안 0으로 사라진 뒤 꺼짐 |

---

## 7. 점수·HP

| 이벤트 | 점수 |
|--------|------|
| 일반 연타 1회 (십자키·ABXY) | 누르기 전 티어 `HitScore`. 코드 기본 100. 씬 100/200/500. `Score`의 그 티어 글자 1개가 0.2초 동안 y +40, 알파 0으로 꺼짐 |
| 12글자 완성 | 추가 +500 (`PatternCompleteBonusScore`). 티어와 무관. 진행도 0 |

상수: `PatternCompleteBonusScore` 500 · `HpLowScoreThreshold` 8000. 입력 점수·게이지는 `playerTier1/2/3`.  
본게임 초는 상수가 아니라 Inspector `mainRoundDurationSeconds` (최소 1).

---

## 8. 오디오

| 채널 | 동작 |
|------|------|
| `mainBgmClip` | `UpdateTierBgm`. `AudioSource.time = bgmStartTimeSeconds` 후 루프. 볼륨 `tierBgmVolume` |
| `patternStepSfx[12]` | `PlayFeverChantStep`. 12번째는 리셋 전 `steppedPosition` |
| `feverScreamClip` | 개인 티어 3 슬롯이 하나라도 있는 동안 루프. 없으면 정지 |
| `sessionEndClip` | `ExitSequence`에서 재생. 씬 클립은 **비어 있음** (연결 미결정) |

`buzzClip` 필드는 삭제했다.

---

## 9. 코드

| 파일 | 역할 |
|------|------|
| `OiiaSceneBootstrap.cs` | PartySession → `Begin` / `Tick` |
| `OiiaMinigameModule.cs` | `IMinigameModule` · `BuiltInId = "oiia"` · 입력 스택 `Sprite` 8개 · `inputStackRiseSpeed` · `inputStackEffectFadeSeconds` |
| `OiiaSlotPanelBindings.cs` | Inspector 참조. `Awake`는 `Waiting`·`Cat`만 |
| `OiiaHpLossRules.cs` | Result HP 대상 |
| `Begin` / `Tick` / `ExitSequence` | 수명 |
| `PracticeFlow` | Escape만 |
| `Gameplay` / `DjPadInput` | 8키 판정 |
| `Fever` / `FeverAudio` / `FeverChant` | 개인 티어 게이지 · 티어 3 Scream · 떼창 |
| `SubPatternGuide` | 패턴 · 가이드 |
| `Speakers` / `Crowd` | 연출. 글자·관중 Perlin |
| `Spotlight` / `StageBackground` / `CatAnimator` | 전광판 |
| `TierBgm` / `PatternAudio` | BGM · 스텝 SFX. T1 길이·본게임 초·BGM 위치 필드 |
| `Ui` / `SlotPanels` / `SlotEmptyUi` / `SlotHelpers` | HUD · 클리핑 |
| `InputStack` | 8키 그림 스택. `OnDjHit`에서 대기열·Effect 재생, `Begin`에서 리셋, `Tick`에서 상승·생성·숨김·Effect 페이드 |
| `Balance` / `Constants` / `Types` / `Config` / `State` / `DevGodMode` | 공통 |

`SpinOnce`는 연타 티어 1·2에서 다시 재생한다. 삭제된 것: `OiiaMinigameModule.UiShake` · ABXY Unpressed 명도 · Face/Dpad UI 바인딩 · `DjPadButtons` · 연습 큐 · 3키 · 3초 피버 · 시간 기반 글로벌 티어 · `buzzClip` · `OiiaVideoEffectController` · `OiiaUIChromaKey` · `Mat_OiiaChromaKeyVideo` · `PracticeReadyText` · `HudFeverText` · `StageBackgroundChromaKey` · 관중 퇴장 페이드 · 화면 타이머 TMP(`OiiaMinigameModule.Timer`) · 옛 계층 `AutoWire` · `SlotPanelBackgroundImage` · `crowdAutoPlaceAboveDjBox` · `oiia beat.MP3` · `SpiningCat.anim` · `SpiningCat(Loop).anim` · L/R 보너스(`OiiaMinigameModule.DjPadVisual` · 슬롯 `Buttons_LR` · `L_Gauge`/`R_Gauge`). 경과는 `02_개발_진행_일지.md`.

---

## 10. 씬 · Inspector

씬: `Assets/Scenes/Minigame_O.I.I.A..unity`. 루트 `OiiaMinigameModule` + `OiiaSceneBootstrap`. 컨테이너 `Panel_O.I.I.A._4Way`. `FadeOverlay`. 화면 타이머 TMP는 없음.

씬 YAML (기존 필드는 2026-11-16 파일, 입력 스택 필드는 2026-11-30):

| 필드 | 씬 | 코드 기본 |
|------|----|-----------|
| `tier1DurationSeconds` | **6.5** | 5 |
| `bgmStartTimeSeconds` | **27** | 0 |
| `mainRoundDurationSeconds` | **26** | **26** |
| `playerTier1` | `GaugeMax` **1000** · `GaugePerHit` **50** · `GaugeDrainPerSecond` **100** · `HitScore` **100** | `GaugeMax` **100** · `GaugePerHit` **8** · `GaugeDrainPerSecond` **20** · `HitScore` **100** |
| `playerTier2` | `GaugeMax` **1000** · `GaugePerHit` **50** · `GaugeDrainPerSecond` **500** · `HitScore` **200** | 코드 기본은 티어 1과 같음 |
| `playerTier3` | `GaugeMax` **1000** · `GaugePerHit` **50** · `GaugeDrainPerSecond` **800** · `HitScore` **500** | 코드 기본은 티어 1과 같음 |
| `speakerTier3` | 우퍼 스케일 2 · 0.1s · 글자 100 · 비행 200 | 같음. 예전 씬 키 `speakerTier2` |
| `speakerTier1` | 씬에 없음 | 우퍼 1.2 · 글자 64 · 비행 70 |
| `speakerTier2` | 씬에 없음 | 우퍼 1.35 · 글자 80 · 비행 95 |
| `crowdRiseDistance` / `crowdRiseSeconds` | 120 · 0.35 | 같음 |
| `crowdShakeAmplitude` / `Frequency` | **10** · **3** | 8 · 18 |
| `spotlightBeamAlpha` | 0.15 | — |
| `tierBgmVolume` | 0.85 | — |
| `feverChant*` | Layer 12 · Pool 32 · Pitch 0.98~1.02 · Vol 0.5~1 · Delay 0.15 | — |
| `sessionEndClip` | 비어 있음 | — |
| `inputStackRiseSpeed` | 씬에 없음 | **1000** |
| `inputStackEffectFadeSeconds` | 씬에 없음 | **0.1** |
| `inputStackUp/Down/Left/Right/A/B/X/Y` | `Sprite`. 씬은 Flat `Up/Down/Left/RightUnpressed`의 `_0`, FlatColor `A/B/X/YUnpressed` | 코드 기본은 비어 있음 |

필드가 삭제된 뒤 씬에 남은 `crowdFadeSeconds` · `catAnimatorSpinOnceState` · `uiShake*` · `oiiaDjPadDimUnpressed` · `oiiaDjPadUnpressedBrightness` · `inputStackRiseSeconds` 는 스크립트가 읽지 않는다. Unity가 씬을 다시 저장하면 빠진다.

스피커 `*Tier1`·`*Tier2`는 씬에 없으면 코드 기본값이다. Unity가 씬을 저장하면 그 기본값이 YAML에 들어간다.

---

## 11. 데이터 흐름

```
Begin → 빌드업 Space · 개인 티어 1 · 게이지 0 · 입력 스택 비움
EnterTier2 → 연타 시작. 관중·Scream·SpinLoop는 티어 3부터

OnDjHit (십자키·ABXY 8키만)
  → Combo++ · 누르기 전 티어 HitScore
  → AddPlayerTierGaugeOnHit (그 티어 GaugePerHit, 그 티어 GaugeMax를 넘기면 이월)
  → AdvanceSubPatternOnHit
  → (12글자면 +500, 진행도 0)
  → 티어 1·2면 SpinOnce · Speakers · PlayPatternStepSfx
  → PushInputStack (해당 Sprite를 열 대기열에 넣음. 간격이 되면 Icon_0 위치에서 생성. 그 열 Effect 알파 1로 재생)
TickInputStacks
  → 활성 아이콘 y += inputStackRiseSpeed * dt. Icon_7 집 y를 넘으면 숨김. 대기열이 있고 간격이 되면 하나 생성. Effect 알파를 0까지 줄인 뒤 비활성
TickPlayerTierGauge
  → 그 티어 초당 감소. 0이면 티어 -1, 게이지 = 아래 티어 GaugeMax. 티어 3을 벗어나면 관중 즉시 숨김
```

---

## 12. Result

| 항목 | 내용 |
|------|------|
| Report | `MinigameId = "oiia"` · `FinalScore` · `HpLostThisSession` |
| HP | `OiiaHpLossRules.FillHpLost` |
| UI | 공통 `Results` 씬 |

---

## 13. AI 참고

- 패턴 문자열과 `patternStepSfx` 길이는 12로 맞춘다.
- 12번째 SFX는 리셋 전 `steppedPosition`을 쓴다.
- 연타 시작은 `EnterTier2`다. 티어 3 연출은 게이지 승급 때 켠다. `Begin`은 빌드업이면 켜지 않는다.
- 12글자 보너스는 `PatternCompleteBonusScore`. 입력 점수·게이지 최대·충전·감소는 `playerTier1/2/3`.
- 에디터 조작 순서는 채팅에만 적는다.

| 증상 | 확인 |
|------|------|
| 빌드업인데 입력이 됨 | `_tier2Active` · `TickGameplay` |
| 티어 3 연출이 안 켜짐 | `AddPlayerTierGaugeOnHit` · `ApplyPlayerTierTransition` · `IsFeverActive` |
| 보너스 없음 | `AdvanceSubPatternOnHit`의 `patternCompleted` |
| 마지막 글자 무음 | `steppedPosition` → `PlayPatternStepSfx` |
| 배경이 흔들림 | `UiShake`는 삭제됨. 남은 호출이 없는지 |
| 옆 슬롯 침범 | `clipSlotContentToPanel` |
| Scream/떼창 | `FeverAudio` · `FeverChant` |
