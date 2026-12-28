using UnityEngine;

namespace MiniParty.Minigames.TimeChallenge
{
    /// <summary>
    /// 네온 테이블을 물리 버튼처럼 눌렸다 떼는 연출만 담당한다.
    /// </summary>
    public sealed class TimeChallengeTableButton : MonoBehaviour
    {
        [SerializeField] float pressDepth = 22f;
        [SerializeField] float pressedScaleY = 0.86f;
        [SerializeField] Color pressedTint = new Color(0.75f, 1.15f, 0.85f, 1f);

        Vector3 _restPos;
        Vector3 _restScale;
        SpriteRenderer _renderer;
        Color _restColor;
        bool _captured;
        bool _pressed;

        public bool IsPressed => _pressed;

        void Awake()
        {
            CaptureRest();
        }

        public void CaptureRest()
        {
            _restPos = transform.localPosition;
            _restScale = transform.localScale;
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer != null)
                _restColor = _renderer.color;
            _captured = true;
        }

        public void SetPressed(bool pressed)
        {
            if (!_captured)
                CaptureRest();

            if (_pressed == pressed)
                return;

            _pressed = pressed;
            if (pressed)
            {
                transform.localPosition = _restPos + Vector3.down * pressDepth;
                transform.localScale = new Vector3(_restScale.x, _restScale.y * pressedScaleY, _restScale.z);
                if (_renderer != null)
                    _renderer.color = _restColor * pressedTint;
                return;
            }

            transform.localPosition = _restPos;
            transform.localScale = _restScale;
            if (_renderer != null)
                _renderer.color = _restColor;
        }
    }
}
