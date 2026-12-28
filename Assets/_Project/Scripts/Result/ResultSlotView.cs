using TMPro;
using UnityEngine;

namespace MiniParty.Result
{
    /// <summary>결과 슬롯 1칸. 등수·점수·Fade만 다룬다.</summary>
    [DisallowMultipleComponent]
    public sealed class ResultSlotView : MonoBehaviour
    {
        const string PracticeDash = "-";

        static readonly Color RankGold = new Color32(255, 212, 127, 255);
        static readonly Color RankSilver = new Color32(224, 232, 225, 255);
        static readonly Color RankBronze = new Color32(224, 232, 225, 255);
        static readonly Color RankGray = new Color32(224, 232, 225, 255);

        [Header("등수 · 점수")]
        [Tooltip("슬롯 자식 RankText.")]
        [SerializeField] TMP_Text rankText;

        [Tooltip("슬롯 자식 ScoreText.")]
        [SerializeField] TMP_Text scoreText;

        [Header("등장")]
        [Tooltip("슬롯 자식 Fade. Intro ON, 등수 공개 시 OFF.")]
        [SerializeField] GameObject fade;

        public void SetupIntro(int slotIndex, bool participated)
        {
            SetRankScoreVisible(false);
            SetFadeVisible(true);
        }

        public void RevealRanking(int rank, int score, bool practice)
        {
            SetFadeVisible(false);
            SetRankScoreVisible(true);

            if (practice)
            {
                ApplyRank(PracticeDash, RankGray);
                ApplyScore(PracticeDash);
                return;
            }

            ApplyRank(FormatRankLabel(rank), GetRankColor(rank));
            ApplyScore(score.ToString("N0"));
        }

        void SetRankScoreVisible(bool visible)
        {
            if (rankText != null)
                rankText.gameObject.SetActive(visible);
            if (scoreText != null)
                scoreText.gameObject.SetActive(visible);
        }

        void SetFadeVisible(bool visible)
        {
            if (fade != null)
                fade.SetActive(visible);
        }

        void ApplyRank(string label, Color color)
        {
            if (rankText == null)
                return;

            rankText.text = label;
            rankText.color = color;
        }

        void ApplyScore(string value)
        {
            if (scoreText == null)
                return;

            scoreText.text = $"<size=50%><color=#B5C7BA>SCORE</color></size>\n{value}";
        }

        static string FormatRankLabel(int rank)
        {
            switch (rank)
            {
                case 1: return "1st";
                case 2: return "2nd";
                case 3: return "3rd";
                default: return rank + "th";
            }
        }

        static Color GetRankColor(int rank)
        {
            switch (rank)
            {
                case 1: return RankGold;
                case 2: return RankSilver;
                case 3: return RankBronze;
                default: return RankGray;
            }
        }
    }
}
