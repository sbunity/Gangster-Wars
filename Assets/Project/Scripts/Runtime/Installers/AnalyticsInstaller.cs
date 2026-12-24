using SBabchuk.Runtime.Analytics;
using SBabchuk.Runtime.Services;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class AnalyticsInstaller : Installer<AnalyticsSettings, AnalyticsInstaller>
    {
        private const string LifecycleObjectName = "[Application Lifecycle]";

        private readonly AnalyticsSettings _settings;

        public AnalyticsInstaller(AnalyticsSettings settings)
        {
            _settings = settings;
        }

        public override void InstallBindings()
        {
            if (_settings == null)
                throw new MissingReferenceException($"{nameof(AnalyticsInstaller)} needs {nameof(AnalyticsSettings)}.");

            BindModule();
            BindProviders();
            BindGameState();
            BindTrackers();
        }

        private void BindModule()
        {
            Container.Bind<AnalyticsSettings>().FromInstance(_settings).AsSingle();
            Container.Bind<IApplicationLifecycle>().To<ApplicationLifecycle>()
                .FromNewComponentOnNewGameObject()
                .WithGameObjectName(LifecycleObjectName)
                .AsSingle();
            Container.BindInterfacesTo<AnalyticsService>().AsSingle();
            Container.BindInterfacesTo<AnalyticsSession>().AsSingle();
            Container.BindInterfacesTo<AnalyticsErrorReporter>().AsSingle();
            Container.BindInterfacesTo<AnalyticsPerformanceSampler>().AsSingle();
        }

        private void BindProviders()
        {
#if MODULE_FIREBASE_ANALYTICS
            Container.Bind<IAnalyticsProvider>().To<FirebaseAnalyticsProvider>().AsSingle();
#endif

            if (_settings.LogEvents && Debug.isDebugBuild)
                Container.Bind<IAnalyticsProvider>().To<DebugAnalyticsProvider>().AsSingle();
        }

        private void BindGameState()
        {
            Container.Bind<IPlayerStatisticsService>().To<PlayerStatisticsService>().AsSingle();
            Container.BindInterfacesTo<AnalyticsSaveService>().AsSingle();
            Container.BindInterfacesTo<PlayTimeCounter>().AsSingle();
            Container.BindInterfacesTo<GameScreenService>().AsSingle();
            Container.BindInterfacesTo<GameAnalyticsContext>().AsSingle();
            Container.BindInterfacesTo<BattleRecorder>().AsSingle();
        }

        private void BindTrackers()
        {
            Container.BindInterfacesTo<UserPropertiesTracker>().AsSingle();
            Container.BindInterfacesTo<LaunchAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<SessionAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<LevelAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<LevelProgressionAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<BattleAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<TutorialAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<GarageAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<EconomyAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<AdsAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<IAPAnalyticsTracker>().AsSingle();
            Container.BindInterfacesTo<SettingsAnalyticsTracker>().AsSingle();
        }
    }
}
