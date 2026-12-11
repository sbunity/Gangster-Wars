using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class UIRideBounce : MonoBehaviour
    {
        private const float NoiseCenter = 0.5f;

        [SerializeField]
        private RectTransform _target;

        [SerializeField, Min(0f)]
        private float _bumpHeight = 8f;

        [SerializeField, Min(0f)]
        private float _bumpFrequency = 2.5f;

        [SerializeField, Min(0f)]
        private float _engineShakeHeight = 1.5f;

        [SerializeField, Min(0f)]
        private float _engineShakeFrequency = 9f;

        [SerializeField, Min(0f)]
        private float _tiltAngle = 1.2f;

        [SerializeField, Min(0f)]
        private float _tiltFrequency = 1.4f;

        [SerializeField, Min(0.001f)]
        private float _maxDeltaTime = 0.1f;

        private Vector2 _restPosition;
        private Quaternion _restRotation;
        private Vector2 _restUp;
        private float _time;
        private float _seed;

        private void Reset() => _target = transform as RectTransform;

        private void Awake()
        {
            _restPosition = _target.anchoredPosition;
            _restRotation = _target.localRotation;
            _restUp = _restRotation * Vector3.up;
            _seed = Random.Range(0f, 100f);
        }

        private void OnDisable()
        {
            _target.anchoredPosition = _restPosition;
            _target.localRotation = _restRotation;
        }

        private void Update()
        {
            _time += Mathf.Min(Time.unscaledDeltaTime, _maxDeltaTime);

            var bump = Noise(_time * _bumpFrequency, _seed) * _bumpHeight;
            var engineShake = Mathf.Sin(_time * _engineShakeFrequency * 2f * Mathf.PI) * _engineShakeHeight;
            var tilt = Noise(_seed, _time * _tiltFrequency) * _tiltAngle;

            _target.anchoredPosition = _restPosition + _restUp * (bump + engineShake);
            _target.localRotation = _restRotation * Quaternion.Euler(0f, 0f, tilt);
        }

        private static float Noise(float x, float y)
            => (Mathf.PerlinNoise(x, y) - NoiseCenter) * 2f;
    }
}
