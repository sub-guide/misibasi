using UnityEngine;

namespace MiniParty.Minigames.RhythmButtonChallenge
{
    public sealed partial class RhythmButtonChallengeMinigameModule
    {
        static readonly string[] ButtonChildNames =
        {
            "A", "B", "X", "Y", "LB", "RB", "Up", "Down", "Left", "Right"
        };

        [Header("보드")]
        [Tooltip("Square_1=박0 … Square_8=박7. 행 우선 4×2.")]
        [SerializeField] RectTransform[] boardSquares;

        [Tooltip("O가 켜질 때 한 번 커졌다 돌아오는 시간(초). 0 이하면 펄스 없음.")]
        [SerializeField] float oxPulseSeconds = 0.15f;

        [Tooltip("O 펄스 최대 배율. 1이면 크기 변화 없음.")]
        [SerializeField] float oxPulseScale = 1.25f;

        struct BoardCellCache
        {
            public Animator SquareAnimator;
            public Animator IconAnimator;
            public GameObject Outline;
            public GameObject[] IconByButton;
            public RhythmButtonChallengeBoardCellBindings Bindings;
        }

        struct OxPulseRuntime
        {
            public RectTransform Target;
            public float Elapsed;
            public bool Active;
        }

        [System.NonSerialized] BoardCellCache[] _boardCells;
        [System.NonSerialized] bool _boardReady;
        [System.NonSerialized] OxPulseRuntime[,] _oxPulses;

        void ResolveBoard()
        {
            _boardReady = false;
            _boardCells = null;

            if (boardSquares == null || boardSquares.Length != BeatsPerSegment)
            {
                Debug.LogError(
                    "[RhythmButtonChallengeMinigameModule] boardSquares 에 Square_1~8 을 8칸 연결하세요.",
                    this);
                return;
            }

            var cells = new BoardCellCache[BeatsPerSegment];
            for (var i = 0; i < BeatsPerSegment; i++)
            {
                RectTransform square = boardSquares[i];
                if (square == null)
                {
                    Debug.LogError(
                        $"[RhythmButtonChallengeMinigameModule] boardSquares[{i}] 가 비어 있습니다.",
                        this);
                    return;
                }

                Transform iconRoot = square.Find("Icon");
                Transform outline = square.Find("Outline");
                if (iconRoot == null || outline == null)
                {
                    Debug.LogError(
                        $"[RhythmButtonChallengeMinigameModule] {square.name} 아래 Icon 또는 Outline 이 없습니다.",
                        square);
                    return;
                }

                var icons = new GameObject[ButtonChildNames.Length];
                for (var b = 0; b < ButtonChildNames.Length; b++)
                {
                    Transform child = iconRoot.Find(ButtonChildNames[b]);
                    if (child == null)
                    {
                        Debug.LogError(
                            $"[RhythmButtonChallengeMinigameModule] {square.name}/Icon/{ButtonChildNames[b]} 이 없습니다.",
                            square);
                        return;
                    }

                    icons[b] = child.gameObject;
                }

                Animator iconAnimator = iconRoot.GetComponent<Animator>();
                if (iconAnimator == null)
                {
                    Debug.LogError(
                        $"[RhythmButtonChallengeMinigameModule] {square.name}/Icon 에 Animator 가 없습니다.",
                        square);
                    return;
                }

                var bindings = square.GetComponent<RhythmButtonChallengeBoardCellBindings>();
                if (bindings == null || !bindings.HasAllMarks())
                {
                    Debug.LogError(
                        $"[RhythmButtonChallengeMinigameModule] {square.name} 에 BoardCellBindings 와 1p_O~4p_X 를 연결하세요.",
                        square);
                    return;
                }

                cells[i] = new BoardCellCache
                {
                    SquareAnimator = square.GetComponent<Animator>(),
                    IconAnimator = iconAnimator,
                    Outline = outline.gameObject,
                    IconByButton = icons,
                    Bindings = bindings
                };
            }

            _boardCells = cells;
            _oxPulses = new OxPulseRuntime[BeatsPerSegment, SlotCount];
            _boardReady = true;
        }

        void RefreshBoard()
        {
            if (!_boardReady)
                return;

            for (var i = 0; i < BeatsPerSegment; i++)
            {
                RbcButton? shown = ButtonToShow(i);
                SetCellIcons(i, shown);

                bool outlineOn = _segmentKind == RbcSegmentKind.StageInput && i == _beatIndex;
                GameObject outline = _boardCells[i].Outline;
                if (outline.activeSelf != outlineOn)
                    outline.SetActive(outlineOn);
            }
        }

        RbcButton? ButtonToShow(int cellIndex)
        {
            switch (_segmentKind)
            {
                case RbcSegmentKind.StageReveal:
                    return cellIndex <= _beatIndex ? _currentPattern[cellIndex] : (RbcButton?)null;
                case RbcSegmentKind.StageInput:
                    return _currentPattern[cellIndex];
                default:
                    return null;
            }
        }

        void SetCellIcons(int cellIndex, RbcButton? shown)
        {
            GameObject[] icons = _boardCells[cellIndex].IconByButton;
            int shownIndex = shown.HasValue ? (int)shown.Value : -1;
            for (var b = 0; b < icons.Length; b++)
            {
                bool on = b == shownIndex;
                if (icons[b].activeSelf != on)
                    icons[b].SetActive(on);
            }
        }

        void PrepareIntroSquareVisuals()
        {
            if (!_boardReady)
                return;

            for (var i = 0; i < BeatsPerSegment; i++)
            {
                RectTransform square = boardSquares[i];
                square.localScale = SquareIntroRestScale;

                Animator anim = _boardCells[i].SquareAnimator;
                if (anim == null)
                    continue;

                anim.enabled = false;
            }
        }

        void PlayIntroSquareBeat(int beatIndex)
        {
            if (!_boardReady || beatIndex < 0 || beatIndex >= BeatsPerSegment)
                return;

            Animator anim = _boardCells[beatIndex].SquareAnimator;
            if (anim == null)
                return;

            anim.enabled = true;
            anim.Play(SquareIntroAnimStateHash, 0, 0f);
        }

        void PlayRevealIconBeat(int beatIndex)
        {
            if (!_boardReady || beatIndex < 0 || beatIndex >= BeatsPerSegment)
                return;

            Animator anim = _boardCells[beatIndex].IconAnimator;
            if (anim == null)
                return;

            anim.enabled = true;
            anim.Play(IconRevealAnimStateHash, 0, 0f);
        }

        void HideAllOxMarks()
        {
            if (!_boardReady)
                return;

            for (var cell = 0; cell < BeatsPerSegment; cell++)
            {
                RhythmButtonChallengeBoardCellBindings bindings = _boardCells[cell].Bindings;
                for (var slot = 0; slot < SlotCount; slot++)
                {
                    StopOxPulse(cell, slot);
                    SetMarkActive(bindings.GetMarkO(slot), false);
                    SetMarkActive(bindings.GetMarkX(slot), false);
                }
            }
        }

        void ShowOxMark(int cellIndex, int slotIndex, bool success)
        {
            if (!_boardReady || cellIndex < 0 || cellIndex >= BeatsPerSegment)
                return;
            if (slotIndex < 0 || slotIndex >= SlotCount || !_aliveMask[slotIndex])
                return;

            RhythmButtonChallengeBoardCellBindings bindings = _boardCells[cellIndex].Bindings;
            StopOxPulse(cellIndex, slotIndex);
            SetMarkActive(bindings.GetMarkO(slotIndex), success);
            SetMarkActive(bindings.GetMarkX(slotIndex), !success);
            if (success)
                StartOxPulse(cellIndex, slotIndex, bindings.GetMarkO(slotIndex));
        }

        void TickOxPulses()
        {
            if (!_boardReady || _oxPulses == null)
                return;

            float duration = oxPulseSeconds;
            float peak = oxPulseScale;
            for (var cell = 0; cell < BeatsPerSegment; cell++)
            {
                for (var slot = 0; slot < SlotCount; slot++)
                {
                    if (!_oxPulses[cell, slot].Active)
                        continue;

                    OxPulseRuntime pulse = _oxPulses[cell, slot];
                    if (pulse.Target == null || duration <= 0f)
                    {
                        StopOxPulse(cell, slot);
                        continue;
                    }

                    pulse.Elapsed += Time.unscaledDeltaTime;
                    float t = pulse.Elapsed / duration;
                    if (t >= 1f)
                    {
                        pulse.Target.localScale = Vector3.one;
                        pulse.Active = false;
                        pulse.Elapsed = 0f;
                    }
                    else
                    {
                        float scale = t < 0.5f
                            ? Mathf.Lerp(1f, peak, t * 2f)
                            : Mathf.Lerp(peak, 1f, (t - 0.5f) * 2f);
                        pulse.Target.localScale = new Vector3(scale, scale, 1f);
                    }

                    _oxPulses[cell, slot] = pulse;
                }
            }
        }

        void StartOxPulse(int cellIndex, int slotIndex, GameObject markO)
        {
            if (markO == null)
                return;

            var rt = markO.transform as RectTransform;
            if (rt == null)
                return;

            rt.localScale = Vector3.one;
            if (oxPulseSeconds <= 0f || oxPulseScale == 1f)
                return;

            _oxPulses[cellIndex, slotIndex] = new OxPulseRuntime
            {
                Target = rt,
                Elapsed = 0f,
                Active = true
            };
            rt.localScale = Vector3.one;
        }

        void StopOxPulse(int cellIndex, int slotIndex)
        {
            if (_oxPulses == null)
                return;

            RectTransform target = _oxPulses[cellIndex, slotIndex].Target;
            if (target == null && _boardReady)
            {
                GameObject markO = _boardCells[cellIndex].Bindings.GetMarkO(slotIndex);
                if (markO != null)
                    target = markO.transform as RectTransform;
            }

            if (target != null)
                target.localScale = Vector3.one;

            _oxPulses[cellIndex, slotIndex] = default;
        }

        static void SetMarkActive(GameObject mark, bool on)
        {
            if (mark != null && mark.activeSelf != on)
                mark.SetActive(on);
        }
    }
}
