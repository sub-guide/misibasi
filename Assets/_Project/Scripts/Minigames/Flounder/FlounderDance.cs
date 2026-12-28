using UnityEngine;

namespace MiniParty.Minigames.Flounder
{
    /// <summary>
    /// 기본·↓ 는 rest 프레임, ↑ 는 raised 프레임. ↑ 를 떼도 raised 를 유지한다.
    /// ↑ 자세는 rest 자세와 보이는 가로×세로 넓이가 같도록 GifVisual scale을 줄인다.
    /// </summary>
    public sealed class FlounderDance : MonoBehaviour
    {
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Sprite[] frames;

        [Tooltip("기본 자세와 ↓ 입력 때 쓰는 frames 인덱스. frame_001 = 1")]
        [SerializeField] int restFrameIndex = 1;

        [Tooltip("↑ 입력 때 쓰는 frames 인덱스. 키를 떼도 유지. frame_002 = 2")]
        [SerializeField] int raisedFrameIndex = 2;

        [Tooltip("↑ 자세일 때 rest GifVisual scale에 곱하는 값. 가로×세로 넓이를 기본 자세에 맞춘다.")]
        [SerializeField] float raisedScaleMultiplier = 1f;

        int _currentFrame;
        bool _frozen;
        Vector3 _restLocalScale = Vector3.one;

        public void SetFrozen(bool frozen) => _frozen = frozen;

        public void FlapUpper()
        {
            if (_frozen)
                return;

            ShowFrame(raisedFrameIndex);
        }

        public void FlapLower()
        {
            if (_frozen)
                return;

            ShowFrame(restFrameIndex);
        }

        /// <summary>↑ 유지 시 raised, ↓ 유지 시 rest. 둘 다 떼면 현재 프레임을 유지한다.</summary>
        public void ApplyDirectionalHold(bool upperHeld, bool lowerHeld)
        {
            if (_frozen)
                return;

            if (upperHeld && !lowerHeld)
            {
                ShowFrame(raisedFrameIndex);
                return;
            }

            if (lowerHeld && !upperHeld)
                ShowFrame(restFrameIndex);
        }

        void Awake()
        {
            if (spriteRenderer != null)
                _restLocalScale = spriteRenderer.transform.localScale;

            _currentFrame = restFrameIndex;
            ApplyFrameIndex(_currentFrame);
        }

        void ShowFrame(int frameIndex)
        {
            _currentFrame = frameIndex;
            ApplyFrameIndex(_currentFrame);
        }

        void ApplyFrameIndex(int frameIndex)
        {
            if (frames == null || frames.Length == 0 || spriteRenderer == null)
                return;

            frameIndex = Mathf.Clamp(frameIndex, 0, frames.Length - 1);
            spriteRenderer.sprite = frames[frameIndex];
            ApplyScaleForFrame(frameIndex);
        }

        void ApplyScaleForFrame(int frameIndex)
        {
            float multiplier = frameIndex == raisedFrameIndex ? raisedScaleMultiplier : 1f;
            spriteRenderer.transform.localScale = _restLocalScale * multiplier;
        }
    }
}
