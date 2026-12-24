using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Factories;
using SBabchuk.Runtime.Services;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;
using SBabchuk.Runtime.Gameplay.Barricades;
using SBabchuk.Runtime.Gameplay.Cameras;
using SBabchuk.Runtime.Gameplay.Characters;
using SBabchuk.Runtime.Gameplay.Levels;
using SBabchuk.Runtime.Tutorial;
using SBabchuk.Runtime.Tutorial.Steps;
using SBabchuk.Runtime.UI;
using SBabchuk.Runtime.UI.FlyingCoins;
using SBabchuk.Runtime.UI.Intro;
using SBabchuk.Runtime.UI.Tutorial;

namespace SBabchuk.Runtime.Installers
{
    public sealed class GameSceneInstaller : MonoInstaller
    {
        [SerializeField] private LevelController _levelController;
        [SerializeField] private BarricadeController _barricadeController;
        [SerializeField] private BarricadeHitArea _barricadeHitArea;
        [SerializeField] private LeaderGangsterController _leaderController;
        [SerializeField] private HandController _handController;
        [SerializeField] private SightController _sightController;
        [SerializeField] private CameraShakeController _cameraShakeController;
        [SerializeField] private PoolManager _poolManager;
        [SerializeField] private FilledBarController _waveBar;
        [SerializeField] private CoinFlightSpawner _coinFlightSpawner;
        [SerializeField] private Transform _backgroundRoot;
        [SerializeField] private TutorialOverlayView _tutorialView;
        [SerializeField] private UIIntroView _uiIntro;
        [SerializeField] private DistrictDatabase _districts;
        [SerializeField, Range(0, 100)] private int _lossRewardPercent = 10;

        public override void InstallBindings()
        {
            ValidateReferences();

            Container.Bind<PoolManager>().FromInstance(_poolManager).AsSingle();
            Container.Bind<IPoolService>().To<PoolService>().AsSingle();
            Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeaponAmmoService>().AsSingle();
            Container.Bind<ILeaderWeaponSelectionService>().To<AssetDataController>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesTo<DefaultWeaponFallbackService>().AsSingle();

            Container.Bind<LevelEntityTracker>().AsSingle();
            Container.Bind<IEnemyTargetProvider>().To<LevelEntityTracker>().FromResolve();
            Container.Bind<ILevelSpawnService>().To<LevelSpawnService>().AsSingle();
            Container.BindInterfacesTo<LevelEndBonusCollector>().AsSingle();
            Container.BindInterfacesTo<LevelEndInterstitialService>().AsSingle();
            BindLevelBackground();
            BindLevelCoins();
            BindDistricts();

            BindInstance(_levelController);
            BindInstance(_barricadeController);
            Container.Bind<IBarricadeTarget>().FromInstance(_barricadeHitArea).AsSingle();
            Container.Bind<IBarricadeDamagePolicy>().FromMethod(CreateBarricadeDamagePolicy).AsSingle();
            BindInstance(_waveBar);
            BindInstance(_leaderController);
            BindInstance(_handController);
            BindInstance(_sightController);

            if (_levelController != null)
                Container.Bind<ILevelWaveControlService>().FromInstance(_levelController).AsSingle();
            if (_leaderController != null)
                Container.Bind<ILeaderWeaponController>().FromInstance(_leaderController).AsSingle();
            if (_handController != null)
                Container.Bind<IHandService>().FromInstance(_handController).AsSingle();
            if (_sightController != null)
                Container.Bind<IAimService>().FromInstance(_sightController).AsSingle();
            else
                Container.Bind<IAimService>().To<NullAimService>().AsSingle();

            if (_cameraShakeController != null)
                Container.Bind<ICameraShakeService>().FromInstance(_cameraShakeController).AsSingle();
            else
                Container.Bind<ICameraShakeService>().To<NullCameraShakeService>().AsSingle();

            if (_coinFlightSpawner != null)
                Container.Bind<ICoinFlightService>().FromInstance(_coinFlightSpawner).AsSingle();

            SceneIntroInstaller.Install(Container, _uiIntro);
            BindTutorial();
        }

        private void BindTutorial()
        {
            Container.BindInterfacesTo<TutorialWaveBreakGuard>().AsSingle();
            TutorialInstaller.Install(Container, _tutorialView, new[]
            {
                typeof(ShootTutorialStep),
                typeof(ReloadTutorialStep),
                typeof(BarricadeTutorialStep),
                typeof(NewEnemyTutorialStep),
                typeof(NextWaveTutorialStep),
                typeof(StarsTutorialStep),
                typeof(WinBackToMenuTutorialStep),
                typeof(GrenadeTutorialStep),
                typeof(BonusTutorialStep),
                typeof(SwitchWeaponTutorialStep),
            });
        }

        private void BindDistricts()
        {
            DistrictsInstaller.Install(Container, _districts);
            Container.BindInterfacesTo<DistrictUnlockNotifier>().AsSingle();
        }

        private void BindLevelCoins()
        {
            Container.BindInterfacesTo<LevelCoinsService>().AsSingle().WithArguments(_lossRewardPercent);
            Container.Bind<ICombatService>().To<CombatService>().AsSingle();
            Container.Bind<IWaveSkipRewardService>().To<WaveSkipRewardService>().AsSingle();
            Container.Bind<ILossCoinsOfferService>().To<LossCoinsOfferService>().AsSingle();
        }

        private void BindLevelBackground()
        {
            Container.Bind<ILevelBackgroundFactory>().To<LevelBackgroundFactory>().AsSingle();
            Container.Bind<LevelBackground>()
                .FromMethod(ctx => ctx.Container.Resolve<ILevelBackgroundFactory>()
                    .Create(ctx.Container.Resolve<IPlayerProgressService>().CurrentLevelId, _backgroundRoot))
                .AsSingle()
                .NonLazy();
            Container.Bind<ICameraBounds>()
                .FromMethod(ctx => ctx.Container.Resolve<LevelBackground>().CameraBounds)
                .AsSingle();
        }

        private static IBarricadeDamagePolicy CreateBarricadeDamagePolicy(InjectContext context)
        {
            var container = context.Container;
            return container.Resolve<ITutorialProgressService>().IsTutorialLevelActive
                ? container.Instantiate<TutorialBarricadeDamagePolicy>()
                : new DefaultBarricadeDamagePolicy();
        }

        private void ValidateReferences()
        {
            ValidateRequired(_levelController, nameof(_levelController));
            ValidateRequired(_barricadeController, nameof(_barricadeController));
            ValidateRequired(_barricadeHitArea, nameof(_barricadeHitArea));
            ValidateRequired(_leaderController, nameof(_leaderController));
            ValidateRequired(_handController, nameof(_handController));
            ValidateRequired(_poolManager, nameof(_poolManager));
            ValidateRequired(_waveBar, nameof(_waveBar));
            ValidateRequired(_backgroundRoot, nameof(_backgroundRoot));
        }

        private void ValidateRequired(Object reference, string fieldName)
        {
            if (reference == null)
                Debug.LogError($"{nameof(GameSceneInstaller)} missing required reference: {fieldName}.", this);
        }

        private void BindInstance<T>(T instance) where T : Object
        {
            if (instance != null)
                Container.Bind<T>().FromInstance(instance).AsSingle();
        }
    }
}
