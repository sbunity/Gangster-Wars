using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class SceneTapTransition : MonoBehaviour
    {
        [SerializeField] private Scene _target;

        private ISceneTransitionService _sceneTransitionService;
        private bool _isTransitioning;

        [Inject]
        public void Construct(ISceneTransitionService sceneTransitionService)
        {
            _sceneTransitionService = sceneTransitionService;
        }

        private void OnEnable()
            => EasyTouch.On_TouchUp += OnTouchUp;

        private void OnDisable()
            => EasyTouch.On_TouchUp -= OnTouchUp;

        private void OnTouchUp(Gesture gesture)
        {
            if (_isTransitioning || _sceneTransitionService == null || gesture.pickedObject != gameObject)
                return;

            _isTransitioning = true;
            _sceneTransitionService.TransitionToAsync(_target).Forget();
        }
    }
}
