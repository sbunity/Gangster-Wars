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
        private WorldTapDetector _tap;
        private bool _isTransitioning;

        [Inject]
        public void Construct(ISceneTransitionService sceneTransitionService)
        {
            _sceneTransitionService = sceneTransitionService;
        }

        private void Awake()
            => _tap = new WorldTapDetector(gameObject, OnTapped);

        private void OnEnable()
            => _tap.Enable();

        private void OnDisable()
            => _tap.Disable();

        private void OnTapped()
        {
            if (_isTransitioning || _sceneTransitionService == null)
                return;

            _isTransitioning = true;
            _sceneTransitionService.TransitionToAsync(_target).Forget();
        }
    }
}
