using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniParty.Minigames.Oiia
{
    public sealed partial class OiiaMinigameModule
    {
        /// <summary>콤보 라벨(`COMBO`) 상대 크기(%). 숫자는 기본 fontSize.</summary>
        const float ComboLabelRelativeSizePercent = 55f;

        void ApplySlotChrome(int i)
        {
            if (!TryGetBinding(i, out SlotUiBindings b))
                return;

            if (b.CatAnimator != null)
                b.CatAnimator.gameObject.SetActive(_aliveMask[i] && _tier2Active);
        }

        void FlushUi(int i)
        {
            if (!TryGetBinding(i, out SlotUiBindings ui))
                return;

            SlotRuntime sr = _slots[i];

            FlushHudUi(i, ui, ref sr);
            FlushSubPatternGuideUi(ui, ref sr);
            FlushWaitingUi(i, ui);
        }

        void FlushHudUi(int i, SlotUiBindings ui, ref SlotRuntime sr)
        {
            FlushHudScore(ui, ref sr);
            FlushComboHud(ui, ref sr);
            FlushFeverGauge(ui, ref sr);
            FlushLrGauge(ui, ref sr);
        }

        static void FlushHudScore(SlotUiBindings ui, ref SlotRuntime sr)
        {
            if (ui.HudScoreText == null)
                return;

            ui.HudScoreText.gameObject.SetActive(true);
            string text = $"{sr.ScoreSum}";
            Transform front = ui.HudScoreText.transform.Find("ScoreFront");
            if (front != null && front.TryGetComponent(out TMP_Text frontText))
            {
                frontText.gameObject.SetActive(true);
                frontText.text = text;
                return;
            }

            ui.HudScoreText.text = text;
        }

        /// <summary>
        /// Combo는 HudDisplay와 독립. 콤보 0 초과일 때만 숫자 강조 + 작은 `COMBO`.
        /// </summary>
        static void FlushComboHud(SlotUiBindings ui, ref SlotRuntime sr)
        {
            if (ui.HudComboText == null)
                return;

            bool showCombo = sr.Combo > 0;
            ui.HudComboText.gameObject.SetActive(showCombo);
            if (!showCombo)
                return;

            ui.HudComboText.richText = true;
            ui.HudComboText.text =
                $"{sr.Combo}<size={ComboLabelRelativeSizePercent}%> COMBO</size>";
        }

        /// <summary>
        /// 지금 티어 이하 칸은 켜 둔다. 더 높은 칸만 끈다. 채움은 지금 티어만 하고, 그 아래는 가득 둔다.
        /// </summary>
        void FlushFeverGauge(SlotUiBindings ui, ref SlotRuntime sr)
        {
            int tier = sr.Tier;
            if (tier < PlayerTierMin)
                tier = PlayerTierMin;
            if (tier > PlayerTierMax)
                tier = PlayerTierMax;

            float fill = Mathf.Clamp01(sr.Gauge / GaugeMaxForTier(tier));
            ApplyTierGaugePair(ui.TierGaugeLeft, tier, fill);
            ApplyTierGaugePair(ui.TierGaugeRight, tier, fill);
        }

        static void ApplyTierGaugePair(Image[] gauges, int tier, float fill)
        {
            if (gauges == null)
                return;

            for (var i = 0; i < gauges.Length; i++)
            {
                Image gauge = gauges[i];
                if (gauge == null)
                    continue;

                bool show = i < tier;
                if (gauge.gameObject.activeSelf != show)
                    gauge.gameObject.SetActive(show);

                if (!show)
                    continue;

                gauge.fillAmount = i == tier - 1 ? fill : 1f;
            }
        }

        static void FlushLrGauge(SlotUiBindings ui, ref SlotRuntime sr)
        {
            if (ui.LrGaugeL != null)
                ui.LrGaugeL.fillAmount = Mathf.Clamp01(sr.LrGaugeL / LrGaugeMax);

            if (ui.LrGaugeR != null)
                ui.LrGaugeR.fillAmount = Mathf.Clamp01(sr.LrGaugeR / LrGaugeMax);
        }

        void FlushWaitingUi(int i, SlotUiBindings ui)
        {
            if (ui.WaitingText == null)
                return;

            bool showWaiting = IsSlotEmptyForUi(i);
            ui.WaitingText.gameObject.SetActive(showWaiting);
            if (!showWaiting)
                return;

            ui.WaitingText.text = "WAITING";
            ui.WaitingText.color = WaitingTextPulseColor();
        }
    }
}
