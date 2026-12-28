namespace MiniParty.Minigames.TimeChallenge
{
    /// <summary>
    /// 라운드 점수 = 100 / 표시 오차(초). 표시 오차 0이면 그 라운드 정확 적중 점수.
    /// 1·2라운드 0.1초, 3·4라운드 0.01초, 5라운드 0.001초. 미STOP은 0.
    /// </summary>
    public static class TimeChallengeRanking
    {
        public const int PerfectScore = 20000;
        public const int MissScore = 0;
        public const double ScoreNumerator = 100d;

        public static int ScoreForPerfect(int decimals)
        {
            return 200 * TimeChallengeLedClock.ScaleForDecimals(decimals);
        }

        public static int ScoreForErrorUnits(int errorUnits, int decimals)
        {
            if (errorUnits <= 0)
                return ScoreForPerfect(decimals);

            double errorSeconds = errorUnits / (double)TimeChallengeLedClock.ScaleForDecimals(decimals);
            return (int)System.Math.Round(ScoreNumerator / errorSeconds);
        }

        public static void FillRoundScores(
            bool[] participated,
            bool[] stopped,
            double[] records,
            double targetSeconds,
            int decimals,
            int[] roundScoreOut)
        {
            if (roundScoreOut == null)
                return;

            for (var i = 0; i < roundScoreOut.Length; i++)
                roundScoreOut[i] = 0;

            if (participated == null || stopped == null || records == null)
                return;

            for (var i = 0; i < roundScoreOut.Length && i < participated.Length; i++)
            {
                if (!participated[i])
                    continue;

                if (i >= stopped.Length || !stopped[i] || i >= records.Length)
                {
                    roundScoreOut[i] = MissScore;
                    continue;
                }

                int errorUnits = TimeChallengeLedClock.DisplayErrorUnits(records[i], targetSeconds, decimals);
                roundScoreOut[i] = ScoreForErrorUnits(errorUnits, decimals);
            }
        }
    }
}
