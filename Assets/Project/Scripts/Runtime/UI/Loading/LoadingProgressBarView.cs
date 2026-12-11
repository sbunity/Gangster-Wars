using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class LoadingProgressBarView : MonoBehaviour, ILoadingProgress
    {
        [SerializeField]
        private RectTransform _fill;

        [SerializeField]
        private RectTransform _punchTarget;

        [SerializeField, Range(0f, 1f)]
        private float _progressBeforeCompletion = 0.95f;

        [SerializeField, Min(0f)]
        private float _completeDuration = 0.2f;

        [SerializeField]
        private Ease _completeEase = Ease.OutCubic;

        [SerializeField]
        private Vector3 _completePunch = new(0.02f, 0.25f, 0f);

        [SerializeField, Min(0f)]
        private float _completePunchDuration = 0.25f;

        private Tween _tween;
        private float _progress;
        private Vector3 _punchRestScale = Vector3.one;

        private void Awake()
        {
            if (_punchTarget != null)
                _punchRestScale = _punchTarget.localScale;
        }

        public void Begin(TimeSpan expectedDuration)
        {
            Kill();
            SetProgress(0f);

            _tween = DOVirtual
                .Float(0f, _progressBeforeCompletion, (float)expectedDuration.TotalSeconds, SetProgress)
                .SetEase(Ease.Linear)
                .SetUpdate(true);
        }

        public UniTask CompleteAsync()
        {
            Kill();

            var sequence = DOTween.Sequence()
                .SetUpdate(true)
                .Append(DOVirtual.Float(_progress, 1f, _completeDuration, SetProgress).SetEase(_completeEase));

            if (_punchTarget != null && _completePunchDuration > 0f)
                sequence.Append(_punchTarget.DOPunchScale(_completePunch, _completePunchDuration, 1, 0f));

            _tween = sequence;
            return _tween.WaitForCompletionAsync(destroyCancellationToken);
        }

        private void SetProgress(float progress)
        {
            _progress = progress;

            var anchorMax = _fill.anchorMax;
            anchorMax.x = progress;
            _fill.anchorMax = anchorMax;
        }

        private void Kill()
        {
            _tween?.Kill();
            _tween = null;

            if (_punchTarget != null)
                _punchTarget.localScale = _punchRestScale;
        }

        private void OnDestroy() => _tween?.Kill();
    }
}
