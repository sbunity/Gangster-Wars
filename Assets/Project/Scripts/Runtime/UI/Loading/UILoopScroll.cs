using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class UILoopScroll : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _target;

        [SerializeField, Min(0.01f)]
        private float _loopDistance = 160f;

        [SerializeField]
        private float _speed = 120f;

        [SerializeField, Min(0.001f)]
        private float _maxDeltaTime = 0.1f;

        private Vector2 _restPosition;
        private float _offset;

        private void Reset() => _target = transform as RectTransform;

        private void Awake() => _restPosition = _target.anchoredPosition;

        private void Update()
        {
            _offset = Mathf.Repeat(_offset + _speed * Mathf.Min(Time.unscaledDeltaTime, _maxDeltaTime), _loopDistance);
            _target.anchoredPosition = _restPosition + new Vector2(_offset, 0f);
        }
    }
}
