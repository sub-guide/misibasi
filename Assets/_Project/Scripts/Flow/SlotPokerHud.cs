using UnityEngine;

namespace MiniParty.Flow
{
    /// <summary>
    /// 메인 하단 1슬롯. 해당 패드 입력이 들어와 있는 동안 <c>Check</c>를 켠다.
    /// </summary>
    public sealed class SlotPokerHud : MonoBehaviour
    {
        [Tooltip("슬롯 자식 Check. 입력 중에만 활성.")]
        [SerializeField] GameObject check;

        public void SetCheckVisible(bool visible)
        {
            if (check == null)
                return;

            if (check.activeSelf == visible)
                return;

            check.SetActive(visible);
        }
    }
}
