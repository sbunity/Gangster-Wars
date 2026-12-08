using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services
{
    public sealed class DistrictNavigationService : IDistrictNavigationService
    {
        private readonly ISceneTransitionService _sceneTransition;

        public DistrictNavigationService(ISceneTransitionService sceneTransition)
        {
            _sceneTransition = sceneTransition;
        }

        public DistrictId SelectedDistrict { get; private set; }

        public UniTask OpenAsync(DistrictId district)
        {
            SelectedDistrict = district;
            return _sceneTransition.TransitionToAsync(Scene.LevelSelect);
        }
    }
}
