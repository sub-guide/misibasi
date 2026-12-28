using UnityEngine;

namespace MiniParty.Minigames.Flounder
{
    public sealed partial class FlounderDonationUI
    {
        public void EnqueueGameplayAlert(FlounderDonationEventData data)
        {
            if (data.AmountWon == FlounderDonationUiConstants.MillionAmountWon)
            {
                EnqueueMillionDonationPopup(data);
                return;
            }

            int slot = Mathf.Clamp(data.TargetSlotIndex, 0, FlounderGameManager.SlotCount - 1);
            if (IsSlotAlertVisible(slot) || _alertQueues[slot].Count > 0)
            {
                _alertQueues[slot].Clear();
                ReplaceGameplayAlert(slot, data);
                return;
            }

            _alertQueues[slot].Enqueue(data);
        }

        public bool IsSlotAlertVisible(int slot)
        {
            if (slot < 0 || slot >= _gameplayPhases.Length)
                return false;

            return _gameplayPhases[slot] != GameplayPhase.Hidden;
        }

        void ReplaceGameplayAlert(int slot, FlounderDonationEventData data)
        {
            if (!ShowGameplayAlert(slot, data))
            {
                HideGameplayAlert(slot);
                _gameplayPhases[slot] = GameplayPhase.Hidden;
                _gameplayTimers[slot] = 0f;
                return;
            }

            GameplayAlertView view = GetGameplayAlertView(slot);
            SetCanvasAlpha(view?.canvasGroup, 1f);
            _gameplayPhases[slot] = GameplayPhase.Hold;
            _gameplayTimers[slot] = 0f;
        }

        public void TickGameplayAlerts(float deltaTime)
        {
            for (var slot = 0; slot < FlounderGameManager.SlotCount; slot++)
                TickGameplayAlertSlot(slot, deltaTime);
        }

        void TickGameplayAlertSlot(int slot, float deltaTime)
        {
            if (_gameplayPhases[slot] == GameplayPhase.Hidden)
            {
                if (_alertQueues[slot].Count == 0)
                    return;

                FlounderDonationEventData next = _alertQueues[slot].Dequeue();
                if (!ShowGameplayAlert(slot, next))
                    return;

                GameplayAlertView view = GetGameplayAlertView(slot);
                SetCanvasAlpha(view?.canvasGroup, 0f);
                _gameplayPhases[slot] = GameplayPhase.FadeIn;
                _gameplayTimers[slot] = 0f;
            }

            _gameplayTimers[slot] += deltaTime;
            float holdSeconds = Mathf.Max(0f, gameplayAlertSeconds - fadeSeconds * 2f);
            GameplayAlertView alertView = GetGameplayAlertView(slot);

            switch (_gameplayPhases[slot])
            {
                case GameplayPhase.FadeIn:
                    SetCanvasAlpha(alertView?.canvasGroup, Mathf.Clamp01(_gameplayTimers[slot] / fadeSeconds));
                    if (_gameplayTimers[slot] >= fadeSeconds)
                    {
                        _gameplayPhases[slot] = GameplayPhase.Hold;
                        _gameplayTimers[slot] = 0f;
                        SetCanvasAlpha(alertView?.canvasGroup, 1f);
                    }

                    break;
                case GameplayPhase.Hold:
                    if (_gameplayTimers[slot] >= holdSeconds)
                    {
                        _gameplayPhases[slot] = GameplayPhase.FadeOut;
                        _gameplayTimers[slot] = 0f;
                    }

                    break;
                case GameplayPhase.FadeOut:
                    SetCanvasAlpha(alertView?.canvasGroup, 1f - Mathf.Clamp01(_gameplayTimers[slot] / fadeSeconds));
                    if (_gameplayTimers[slot] >= fadeSeconds)
                    {
                        HideGameplayAlert(slot);
                        _gameplayPhases[slot] = GameplayPhase.Hidden;
                        _gameplayTimers[slot] = 0f;
                    }

                    break;
            }
        }

        /// <returns>별풍선 스프라이트가 있어 알림을 띄웠으면 true.</returns>
        bool ShowGameplayAlert(int slot, FlounderDonationEventData data)
        {
            GameplayAlertView view = GetGameplayAlertView(slot);
            Sprite tierSprite = ResolveStarBalloonSprite(data.AmountWon);
            if (view?.root == null || view.bannerImage == null || tierSprite == null)
                return false;

            string target = (slot + 1) + "P";

            ApplyDonationTypography();

            view.bannerImage.enabled = true;
            view.bannerImage.sprite = tierSprite;
            view.bannerImage.preserveAspect = true;
            view.bannerImage.color = Color.white;

            view.root.SetActive(true);

            if (view.messageText != null)
            {
                ApplyStarBalloonCaptionLabel(
                    view.messageText,
                    donationFont,
                    $"{data.DonorName}님이 <color=#FFE066><b>{target}</b></color>에게 후원!",
                    starBalloonMessageFontSize);
                LayoutGameplayDonationMessageSingleLine(view.messageText);
            }

            PositionGameplayAlertOverSlot(view, slot);
            view.root.transform.SetAsLastSibling();
            return true;
        }

        Sprite ResolveStarBalloonSprite(int amountWon)
        {
            int[] tiers = FlounderDonationUiConstants.TierAmountWon;
            if (gameplayStarBalloonSprites == null)
                return null;

            for (var i = 0; i < tiers.Length && i < gameplayStarBalloonSprites.Length; i++)
            {
                if (tiers[i] == amountWon)
                    return gameplayStarBalloonSprites[i];
            }

            return null;
        }
    }
}
