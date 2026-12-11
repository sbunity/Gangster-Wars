using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class UIFlickerAnimation : MonoBehaviour
    {
        [SerializeField]
        private Graphic _target;

        [SerializeField]
        private Vector2 _pauseRange = new(2f, 5f);

        [SerializeField]
        private Vector2Int _blinkCountRange = new(2, 3);

        [SerializeField, Range(0f, 1f)]
        private float _dimmedAlpha = 0.35f;

        [SerializeField, Min(0.01f)]
        private float _dimDuration = 0.05f;

        [SerializeField, Min(0.01f)]
        private float _restoreDuration = 0.09f;

        [SerializeField, Min(0f)]
        private float _blinkGap = 0.07f;

        private Sequence _sequence;
        private float _restAlpha;

        public event Action BlinkStarted;

        private void Reset() => _target = GetComponent<Graphic>();

        private void Awake() => _restAlpha = _target.color.a;

        private void OnEnable() => ScheduleNext();

        private void OnDisable()
        {
            _sequence?.Kill();
            _sequence = null;
            SetAlpha(_restAlpha);
        }

        private void ScheduleNext()
        {
            var sequence = DOTween.Sequence()
                .SetUpdate(true)
                .AppendInterval(Random.Range(_pauseRange.x, _pauseRange.y));

            var blinks = Random.Range(_blinkCountRange.x, _blinkCountRange.y + 1);
            for (var i = 0; i < blinks; i++)
            {
                if (i > 0)
                    sequence.AppendInterval(_blinkGap);

                sequence.AppendCallback(NotifyBlinkStarted);
                sequence.Append(_target.DOFade(_restAlpha * _dimmedAlpha, _dimDuration).SetEase(Ease.OutQuad));
                sequence.Append(_target.DOFade(_restAlpha, _restoreDuration).SetEase(Ease.InQuad));
            }

            _sequence = sequence.OnComplete(ScheduleNext);
        }

        private void NotifyBlinkStarted() => BlinkStarted?.Invoke();

        private void SetAlpha(float alpha)
        {
            var color = _target.color;
            color.a = alpha;
            _target.color = color;
        }
    }
}
