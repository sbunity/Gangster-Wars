using System;
using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class UIParallaxRotation : MonoBehaviour
    {
        [Serializable]
        private sealed class Layer
        {
            [SerializeField]
            private RectTransform _target;

            [SerializeField]
            private float _speedMultiplier = 1f;

            private Quaternion _restRotation;
            private float _angle;

            public void Capture()
            {
                if (_target != null)
                    _restRotation = _target.localRotation;
            }

            public void Rotate(float degrees)
            {
                if (_target == null)
                    return;

                _angle = Mathf.Repeat(_angle + degrees * _speedMultiplier, 360f);
                _target.localRotation = _restRotation * Quaternion.Euler(0f, 0f, _angle);
            }
        }

        [SerializeField]
        private float _degreesPerSecond = -7f;

        [SerializeField, Min(0.001f)]
        private float _maxDeltaTime = 0.1f;

        [SerializeField]
        private Layer[] _layers = Array.Empty<Layer>();

        private void Awake()
        {
            foreach (var layer in _layers)
                layer.Capture();
        }

        private void Update()
        {
            var degrees = _degreesPerSecond * Mathf.Min(Time.unscaledDeltaTime, _maxDeltaTime);

            foreach (var layer in _layers)
                layer.Rotate(degrees);
        }
    }
}
