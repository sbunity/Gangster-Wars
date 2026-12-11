using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Audio;
using SBabchuk.Runtime.Factories;
using SBabchuk.Runtime.SafeArea;
using SBabchuk.Runtime.Services;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.UI.Intro;
using SBabchuk.Runtime.UI.Loading;
using SBabchuk.Runtime.Vibration;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        [SerializeField]
        private LoadingScreenView _loadingScreenPrefab;

        [SerializeField]
        private SceneTransitionSettings _sceneTransitionSettings = new();

        [SerializeField]
        private UISoundsConfig _uiSounds;

        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            BindServices();
            DeclareSignals();
        }

        private void BindServices()
        {
            Container.Bind<IPoolAssetResolver>().To<PoolAssetResolver>().AsSingle();
            Container.Bind<IAssetProvider>().To<AssetProvider>().AsSingle();
            BindProgress();
            Container.Bind<ISceneLoaderService>().To<SceneLoaderService>().AsSingle();
            Container.Bind<ILoadingScreenFactory>().To<LoadingScreenFactory>().AsSingle()
                .WithArguments(_loadingScreenPrefab);
            Container.Bind<ILoadingScreen>().FromMethod(context => context.Container.Resolve<ILoadingScreenFactory>().Create()).AsSingle();
            Container.Bind<ISceneTransitionService>().To<SceneTransitionService>().AsSingle()
                .WithArguments(_sceneTransitionSettings);
            Container.Bind<IDistrictNavigationService>().To<DistrictNavigationService>().AsSingle();
            Container.Bind<ISceneIntro>().To<NoSceneIntro>().AsSingle();
            Container.BindInterfacesTo<LevelService>().AsSingle();
            Container.Bind<IDamageService>().To<DamageService>().AsSingle();
            Container.Bind<IEnemyDiscoveryService>().To<EnemyDiscoveryService>().AsSingle();
            Container.Bind<IEnemyInfoService>().To<EnemyInfoService>().AsSingle();
            Container.Bind<IBonusDropService>().To<BonusDropService>().AsSingle();
            Container.Bind<IBonusRewardService>().To<BonusRewardService>().AsSingle();
            Container.Bind<IBonusCollectTargetRegistry>().To<BonusCollectTargetRegistry>().AsSingle();
            Container.Bind<ITutorialTargetRegistry>().To<TutorialTargetRegistry>().AsSingle();
            Container.Bind<IStoreItemStatsService>().To<StoreItemStatsService>().AsSingle();
            Container.Bind<IMainPlayerStatsService>().To<MainPlayerStatsService>().AsSingle();
            Container.Bind<IAudioSettingsService>().To<AudioSettingsService>().AsSingle();
            Container.BindInterfacesTo<AudioService>().AsSingle();
            Container.BindInterfacesTo<MusicService>().AsSingle();
            Container.Bind<UISoundsConfig>().FromInstance(_uiSounds).AsSingle();
            Container.Bind<IInputService>().To<InputService>().AsSingle();
            BindScreen();
            BindVibration();
            BindMonetization();
        }

        private void BindMonetization()
        {
            Container.Bind<IServiceLogger>().To<ServiceLogger>().AsSingle();
            Container.Bind<ISystemMessageService>().To<LogSystemMessageService>().AsSingle();
            Container.BindInterfacesTo<MainThreadDispatcher>().AsSingle();
            Container.Bind<IUserService>().To<UserService>().AsSingle();
            Container.Bind<IConsentData>().To<ConsentData>().AsSingle();
            Container.BindInterfacesTo<AdsService>().AsSingle();
            Container.BindInterfacesTo<NoAdsService>().AsSingle();
            Container.BindInterfacesTo<IAPService>().AsSingle();
            Container.BindInterfacesTo<IAPShopService>().AsSingle();
            Container.Bind<IStoreItemPurchaseService>().To<StoreItemPurchaseService>().AsSingle();
            Container.BindInterfacesTo<IAPRewardService>().AsSingle();
        }

        private void BindScreen()
        {
            Container.Bind<IScreenSafeAreaSource>().To<ScreenSafeAreaSource>().AsSingle();
            Container.BindInterfacesTo<SafeAreaService>().AsSingle();
            Container.BindInterfacesTo<ScreenResolutionWatcher>().AsSingle();
        }

        private void BindProgress()
        {
            Container.Bind<IDataSerializer>().To<JsonUtilityDataSerializer>().AsSingle();
            Container.Bind<IProgressStorage>().To<FileProgressStorage>().AsSingle()
                .WithArguments(SaveFileLocations.Progress);
            Container.Bind<IPlayerProgressNormalizer>().To<PlayerProgressNormalizer>().AsSingle();
            Container.Bind<IPlayerProgressFactory>().To<PlayerProgressFactory>().AsSingle();
            Container.Bind<IPlayerProgressRepository>().To<PlayerProgressRepository>().AsSingle();
            Container.Bind<IPlayerProgressService>().To<PlayerProgressService>().AsSingle();
            Container.Bind<ILevelProgressionService>().To<LevelProgressionService>().AsSingle();
            Container.BindInterfacesTo<PlayerCoinBalance>().AsSingle();
            Container.Bind<ITutorialProgressService>().To<TutorialProgressService>().AsSingle();
            Container.Bind<ICarSkinService>().To<CarSkinService>().AsSingle();
        }

        private void BindVibration()
        {
            Container.Bind<IVibrationSettingsService>().To<VibrationSettingsService>().AsSingle();
            Container.Bind<IVibrationService>().To<VibrationService>().AsSingle();
#if UNITY_ANDROID && !UNITY_EDITOR
            Container.BindInterfacesTo<AndroidHapticDevice>().AsSingle();
#elif UNITY_IOS && !UNITY_EDITOR
            Container.Bind<IHapticDevice>().To<IosHapticDevice>().AsSingle();
#else
            Container.Bind<IHapticDevice>().To<NullHapticDevice>().AsSingle();
#endif
        }

        private void DeclareSignals()
        {
            Container.DeclareSignal<EnemyDiedSignal>().OptionalSubscriber();
            Container.DeclareSignal<EnemySpawnedSignal>().OptionalSubscriber();
            Container.DeclareSignal<WaveClearedSignal>().OptionalSubscriber();
            Container.DeclareSignal<NewEnemyDiscoveredSignal>().OptionalSubscriber();
            Container.DeclareSignal<NewEnemyNotificationSelectedSignal>().OptionalSubscriber();
            Container.DeclareSignal<EnemyInfoClosedSignal>().OptionalSubscriber();
            Container.DeclareSignal<BonusSpawnedSignal>().OptionalSubscriber();
            Container.DeclareSignal<BonusPoppedSignal>().OptionalSubscriber();
            Container.DeclareSignal<GameFinishedSignal>().OptionalSubscriber();
            Container.DeclareSignal<CoinsChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<CoinFlightRequestedSignal>().OptionalSubscriber();
            Container.DeclareSignal<CoinFlightFromScreenRequestedSignal>().OptionalSubscriber();
            Container.DeclareSignal<ProgressUpgradedSignal>().OptionalSubscriber();
            Container.DeclareSignal<CarSkinChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<IAPInitializedSignal>().OptionalSubscriber();
            Container.DeclareSignal<AdsRemovedSignal>().OptionalSubscriber();
            Container.DeclareSignal<WeaponAmmoChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<LeaderMagazineInitializedSignal>().OptionalSubscriber();
            Container.DeclareSignal<LeaderPatronsChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<WaveCountdownStartedSignal>().OptionalSubscriber();
            Container.DeclareSignal<WaveCountdownSkippedSignal>().OptionalSubscriber();
            Container.DeclareSignal<WaveCountdownHeldSignal>().OptionalSubscriber();
            Container.DeclareSignal<WaveCountdownReleasedSignal>().OptionalSubscriber();
            Container.DeclareSignal<BarricadeHealthChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<BarricadeDamagedSignal>().OptionalSubscriber();
            Container.DeclareSignal<GrenadeThrownSignal>().OptionalSubscriber();
            Container.DeclareSignal<GrenadeDamageSignal>().OptionalSubscriber();
            Container.DeclareSignal<AudioSettingsChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<UIPanelReplaceSignal>().OptionalSubscriber();
            Container.DeclareSignal<SceneTransitionStartedSignal>().OptionalSubscriber();
            Container.DeclareSignal<SafeAreaChangedSignal>().OptionalSubscriber();
            Container.DeclareSignal<ScreenResolutionChangedSignal>().OptionalSubscriber();
        }
    }
}
