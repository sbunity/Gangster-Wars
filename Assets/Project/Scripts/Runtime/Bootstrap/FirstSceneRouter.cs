using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Bootstrap
{
    public sealed class FirstSceneRouter : IFirstSceneRouter
    {
        private readonly ITutorialProgressService _tutorialProgress;
        private readonly IPlayerProgressService _progressService;
        private readonly BootstrapSettings _settings;
        private readonly SignalBus _signalBus;

        public FirstSceneRouter(ITutorialProgressService tutorialProgress, IPlayerProgressService progressService, BootstrapSettings settings, SignalBus signalBus)
        {
            _tutorialProgress = tutorialProgress;
            _progressService = progressService;
            _settings = settings;
            _signalBus = signalBus;
        }

        public Scene PrepareFirstScene()
        {
            if (_tutorialProgress.IsTutorialLevelCompleted)
                return _settings.FirstScene;

            _progressService.SetCurrentLevel(_tutorialProgress.TutorialLevelId);
            _signalBus.Fire(new LevelRequestedSignal(LevelEntryPoint.FirstLaunch));
            return Scene.GameScene;
        }
    }
}
