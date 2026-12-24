using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SBabchuk.Runtime.UI
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class WorldTapTransition : MonoBehaviour
    {
        private WorldTapDetector _tap;
        private bool _isTransitioning;

        protected abstract bool CanTransition { get; }

        protected abstract UniTask TransitionAsync();

        protected virtual void OnBlocked()
        {
        }

        private void Awake()
            => _tap = new WorldTapDetector(gameObject, OnTapped);

        private void OnEnable()
            => _tap.Enable();

        private void OnDisable()
            => _tap.Disable();

        private void OnTapped()
        {
            if (_isTransitioning)
                return;

            if (!CanTransition)
            {
                OnBlocked();
                return;
            }

            _isTransitioning = true;
            TransitionAsync().Forget();
        }
    }
}
