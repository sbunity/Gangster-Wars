using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class SceneTapTransition : WorldTapTransition
    {
        [SerializeField] private Scene _target;

        private ISceneTransitionService _sceneTransitionService;

        [Inject]
        public void Construct(ISceneTransitionService sceneTransitionService)
        {
            _sceneTransitionService = sceneTransitionService;
        }

        protected override bool CanTransition => _sceneTransitionService != null;

        protected override UniTask TransitionAsync()
            => _sceneTransitionService.TransitionToAsync(_target);
    }
}
