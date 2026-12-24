using MiniParty.Minigames;
using UnityEngine;

namespace MiniParty.Minigames.Oiia
{
    /// <summary>
    /// OIIA 미니게임. T1 빌드업 후 T2에서 SNES 십자키·ABXY 8키 연타.
    /// </summary>
    public sealed partial class OiiaMinigameModule : MonoBehaviour, IMinigameModule
    {
        public const string BuiltInId = "oiia";

        public string Id => BuiltInId;
        public string DisplayName => displayName;

        [Header("입력 스택")]
        [Tooltip("십자키 Up. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackUp;

        [Tooltip("십자키 Down. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackDown;

        [Tooltip("십자키 Left. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackLeft;

        [Tooltip("십자키 Right. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackRight;

        [Tooltip("ABXY A. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackA;

        [Tooltip("ABXY B. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackB;

        [Tooltip("ABXY X. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackX;

        [Tooltip("ABXY Y. 스택에 그대로 그린다.")]
        [SerializeField] Sprite inputStackY;

        [Tooltip("입력 스택 아이콘이 초당 올라가는 거리. 생성 위치에서 멈추지 않고 계속 상승한다.")]
        [SerializeField] float inputStackRiseSpeed = 1000f;

        [Tooltip("입력 스택 Effect가 알파 1에서 0까지 사라지는 시간(초).")]
        [SerializeField] float inputStackEffectFadeSeconds = 0.1f;
    }
}
