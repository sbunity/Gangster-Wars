using DG.Tweening;
using UnityEngine;

namespace SBabchuk.Runtime.UI.Tutorial
{
    public sealed class TutorialHolePulse : MonoBehaviour
    {
        [SerializeField, Range(1f, 1.2f)] private float _peakScale = 1.05f;
        [SerializeField, Min(0f)] private float _minGrowth = 12f;
        [SerializeField, Min(0.1f)] private float _halfCycle = 0.6f;
        [SerializeField] private Ease _ease = Ease.InOutSine;

        private Tween _tween;
        private float _progress;

        private void OnDisable() => Stop();

        public void Play()
        {
            Stop();
            _tween = DOTween.To(() => _progress, value => _progress = value, 1f, _halfCycle)
                .SetEase(_ease)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        public void Stop()
        {
            _tween?.Kill();
            _tween = null;
            _progress = 0f;
        }

        public Rect Apply(Rect hole) => Grow(hole, _progress);

        public Rect ApplyPeak(Rect hole) => Grow(hole, 1f);

        private Rect Grow(Rect hole, float progress)
        {
            var proportional = hole.size * ((_peakScale - 1f) * 0.5f);
            var growth = Vector2.Max(proportional, new Vector2(_minGrowth, _minGrowth)) * progress;
            return new Rect(hole.position - growth, hole.size + growth * 2f);
        }
    }
}
