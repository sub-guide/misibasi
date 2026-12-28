using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MiniParty.Result
{
    public sealed partial class ResultFlowController
    {
        [Header("등수 공개 (2단계)")]
        [SerializeField] float rankingRevealIntervalSeconds = 1f;

        [SerializeField] AudioSource sfxSource;

        [SerializeField] AudioClip rankRevealClip;

        [Header("진입 SFX")]
        [Tooltip("Results 진입 시 1회 PlayOneShot. 비우면 재생하지 않음.")]
        [SerializeField] AudioClip ggClip;

        [Tooltip("GG 클립 PlayOneShot 볼륨.")]
        [SerializeField] [Range(0f, 1f)] float ggClipVolume = 1f;

        List<ResultRankingUtility.RankRevealGroup> _rankRevealGroups;

        IEnumerator CoRankingReveal()
        {
            _phase = ResultPhase.RankingReveal;

            if (_practice)
            {
                ApplyPracticeRankingSkip();
                yield break;
            }

            EnsureRanksComputed();
            _rankRevealGroups = ResultRankingUtility.BuildRevealGroups(_report.Rank, _playedMask);

            if (_rankRevealGroups == null || _rankRevealGroups.Count == 0)
            {
                Debug.LogWarning("[ResultFlowController] 공개할 등수 그룹이 없습니다.", this);
                yield break;
            }

            for (var g = 0; g < _rankRevealGroups.Count; g++)
            {
                ResultRankingUtility.RankRevealGroup group = _rankRevealGroups[g];
                RevealGroup(group);
                PlayRankRevealSfx();

                bool isLast = g >= _rankRevealGroups.Count - 1;
                if (!isLast && rankingRevealIntervalSeconds > 0f)
                    yield return new WaitForSecondsRealtime(rankingRevealIntervalSeconds);
            }

            Debug.Log("[ResultFlowController] 2단계 RankingReveal 완료.");
        }

        void EnsureRanksComputed()
        {
            if (_report?.Rank == null || _report.FinalScore == null)
                return;

            bool anyRank = false;
            for (var i = 0; i < _report.Rank.Length; i++)
            {
                if (_playedMask[i] && _report.Rank[i] > 0)
                {
                    anyRank = true;
                    break;
                }
            }

            if (!anyRank)
                ResultRankingUtility.FillRanks(_report.FinalScore, _playedMask, _report.Rank);
        }

        void RevealGroup(ResultRankingUtility.RankRevealGroup group)
        {
            if (group?.SlotIndices == null || slotViews == null)
                return;

            for (var i = 0; i < group.SlotIndices.Length; i++)
            {
                int slot = group.SlotIndices[i];
                if (slot < 0 || slot >= slotViews.Length)
                    continue;

                ResultSlotView view = slotViews[slot];
                if (view == null)
                    continue;

                int score = _report?.FinalScore != null && slot < _report.FinalScore.Length
                    ? _report.FinalScore[slot]
                    : 0;

                view.RevealRanking(group.Rank, score, practice: false);
            }
        }

        void ApplyPracticeRankingSkip()
        {
            if (slotViews == null)
                return;

            for (var i = 0; i < 4; i++)
            {
                if (!_playedMask[i])
                    continue;

                ResultSlotView view = i < slotViews.Length ? slotViews[i] : null;
                view?.RevealRanking(0, 0, practice: true);
            }
        }

        void PlayGgSfx()
        {
            if (sfxSource == null || ggClip == null)
                return;

            sfxSource.PlayOneShot(ggClip, ggClipVolume);
        }

        void PlayRankRevealSfx()
        {
            if (sfxSource == null || rankRevealClip == null)
                return;

            sfxSource.PlayOneShot(rankRevealClip);
        }
    }
}
