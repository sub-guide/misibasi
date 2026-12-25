using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.RhythmButtonChallenge
{
    /// <summary>
    /// 보드 칸. Inspector에서 ButtonIcon · ActiveHighlight · 플레이어별 O/X 연결.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RhythmButtonChallengeBoardCellBindings : MonoBehaviour
    {
        public Image ButtonIcon;
        public Image ActiveHighlight;

        public GameObject Mark1O;
        public GameObject Mark1X;
        public GameObject Mark2O;
        public GameObject Mark2X;
        public GameObject Mark3O;
        public GameObject Mark3X;
        public GameObject Mark4O;
        public GameObject Mark4X;

        public GameObject GetMarkO(int slotIndex)
        {
            switch (slotIndex)
            {
                case 0: return Mark1O;
                case 1: return Mark2O;
                case 2: return Mark3O;
                case 3: return Mark4O;
                default: return null;
            }
        }

        public GameObject GetMarkX(int slotIndex)
        {
            switch (slotIndex)
            {
                case 0: return Mark1X;
                case 1: return Mark2X;
                case 2: return Mark3X;
                case 3: return Mark4X;
                default: return null;
            }
        }

        public bool HasAllMarks()
        {
            return Mark1O != null && Mark1X != null
                && Mark2O != null && Mark2X != null
                && Mark3O != null && Mark3X != null
                && Mark4O != null && Mark4X != null;
        }
    }
}
