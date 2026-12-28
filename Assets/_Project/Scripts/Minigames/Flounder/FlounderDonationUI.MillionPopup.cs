using UnityEngine;

namespace MiniParty.Minigames.Flounder
{
    public sealed partial class FlounderDonationUI
    {
        void EnqueueMillionDonationPopup(FlounderDonationEventData data)
        {
            _millionQueue.Enqueue(data);
        }

        public void TickMillionDonationPopup(float deltaTime)
        {
            if (!_millionPopupActive)
            {
                if (_millionQueue.Count == 0)
                    return;

                if (!ShowMillionDonationPopup(_millionQueue.Dequeue()))
                    return;

                SetCanvasAlpha(centerCanvasGroup, 0f);
                _centerPhase = CenterPhase.FadeIn;
                _centerTimer = 0f;
                _millionPopupActive = true;
                _millionPopupStarted = true;
            }

            _centerTimer += deltaTime;
            float holdSeconds = Mathf.Max(0f, MillionPopupSeconds - fadeSeconds * 2f);
            bool useFade = centerCanvasGroup != null;

            switch (_centerPhase)
            {
                case CenterPhase.FadeIn:
                    if (useFade)
                        SetCanvasAlpha(centerCanvasGroup, Mathf.Clamp01(_centerTimer / fadeSeconds));
                    if (!useFade || _centerTimer >= fadeSeconds)
                    {
                        _centerPhase = CenterPhase.Hold;
                        _centerTimer = 0f;
                        SetCanvasAlpha(centerCanvasGroup, 1f);
                    }

                    break;
                case CenterPhase.Hold:
                    if (_centerTimer >= holdSeconds)
                    {
                        _centerPhase = CenterPhase.FadeOut;
                        _centerTimer = 0f;
                    }

                    break;
                case CenterPhase.FadeOut:
                    if (useFade)
                        SetCanvasAlpha(centerCanvasGroup, 1f - Mathf.Clamp01(_centerTimer / fadeSeconds));
                    if (!useFade || _centerTimer >= fadeSeconds)
                    {
                        HideCenterPopup();
                        RestoreStartDonationVisuals();
                        _centerPhase = CenterPhase.Idle;
                        _centerTimer = 0f;
                        _millionPopupActive = false;
                    }

                    break;
            }
        }

        bool ShowMillionDonationPopup(FlounderDonationEventData data)
        {
            Sprite millionSprite = ResolveStarBalloonSprite(data.AmountWon);
            if (centerPopupRoot == null || centerPopupImage == null || millionSprite == null)
                return false;

            CacheStartDonationSprite();
            ApplyDonationTypography();

            centerPopupImage.enabled = true;
            centerPopupImage.sprite = millionSprite;
            centerPopupImage.preserveAspect = true;
            centerPopupImage.color = Color.white;

            string target = (Mathf.Clamp(data.TargetSlotIndex, 0, FlounderGameManager.SlotCount - 1) + 1) + "P";
            if (centerTitleText != null)
            {
                centerTitleText.gameObject.SetActive(true);
                centerTitleText.richText = true;
                centerTitleText.text = $"{data.DonorName}님이 <color=#FFE066><b>{target}</b></color>에게 후원!";
            }

            if (centerGameTitleText != null)
                centerGameTitleText.gameObject.SetActive(false);

            centerPopupRoot.SetActive(true);
            centerPopupRoot.transform.localScale = _startDonationScale * millionDonationScale;
            centerPopupRoot.transform.SetAsLastSibling();
            return true;
        }

        public void SetMillionPopupDurationFromClip(float clipSeconds)
        {
            if (clipSeconds > 0f)
                _millionPopupRuntimeSeconds = clipSeconds;
        }

        float MillionPopupSeconds =>
            _millionPopupRuntimeSeconds > 0f ? _millionPopupRuntimeSeconds : millionDonationPopupSeconds;

        public bool ConsumeMillionPopupStarted()
        {
            if (!_millionPopupStarted)
                return false;

            _millionPopupStarted = false;
            return true;
        }

        void CacheStartDonationSprite()
        {
            if (!_startDonationScaleCached && centerPopupRoot != null)
            {
                _startDonationScale = centerPopupRoot.transform.localScale;
                _startDonationScaleCached = true;
            }

            if (_startDonationSprite == null && centerPopupImage != null)
                _startDonationSprite = centerPopupImage.sprite;
        }

        void RestoreStartDonationVisuals()
        {
            CacheStartDonationSprite();

            if (centerPopupImage != null && _startDonationSprite != null)
                centerPopupImage.sprite = _startDonationSprite;

            if (centerPopupRoot != null)
                centerPopupRoot.transform.localScale = _startDonationScale;

            if (centerGameTitleText != null)
                centerGameTitleText.gameObject.SetActive(true);
        }
    }
}
