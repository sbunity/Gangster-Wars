using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Purchasing;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class UserPropertiesTracker : AnalyticsListener
    {
        private readonly IAnalyticsService _analytics;
        private readonly IAnalyticsSession _session;
        private readonly IIAPService _iapService;
        private readonly IPlayerProgressRepository _repository;
        private readonly IPlayerStatisticsService _statistics;
        private readonly ITutorialProgressService _tutorialProgress;

        public UserPropertiesTracker(
            IAnalyticsService analytics,
            IAnalyticsSession session,
            IIAPService iapService,
            IPlayerProgressRepository repository,
            IPlayerStatisticsService statistics,
            ITutorialProgressService tutorialProgress,
            SignalBus signalBus)
            : base(signalBus)
        {
            _analytics = analytics;
            _session = session;
            _iapService = iapService;
            _repository = repository;
            _statistics = statistics;
            _tutorialProgress = tutorialProgress;

            Listen<LevelCompletedSignal>(Refresh);
            Listen<ProgressUpgradedSignal>(Refresh);
            Listen<CarSkinChangedSignal>(Refresh);
            Listen<AdsRemovedSignal>(Refresh);
            Listen<TutorialStepCompletedSignal>(Refresh);
        }

        private PlayerProgress Progress => _repository.Progress;

        public override void Initialize()
        {
            base.Initialize();
            _session.Started += OnSessionStarted;
            _iapService.PurchaseCompleted += OnPurchaseCompleted;
        }

        public override void Dispose()
        {
            base.Dispose();
            _session.Started -= OnSessionStarted;
            _iapService.PurchaseCompleted -= OnPurchaseCompleted;
        }

        private void OnSessionStarted()
            => Guard(Refresh);

        private void OnPurchaseCompleted(ProductKeyType product)
            => Guard(Refresh);

        private void Refresh()
        {
            if (!_repository.IsLoaded)
                return;

            _analytics.SetUserProperty(AnalyticsUserProperties.MaxLevel, _statistics.MaxLevel);
            _analytics.SetUserProperty(AnalyticsUserProperties.StarsTotal, _statistics.StarsTotal);
            _analytics.SetUserProperty(AnalyticsUserProperties.TutorialDone, _tutorialProgress.IsMenuTutorialCompleted);
            _analytics.SetUserProperty(AnalyticsUserProperties.IsPayer, Progress.IAP.FirstPurchase && !_iapService.IsTestStore);
            _analytics.SetUserProperty(AnalyticsUserProperties.NoAds, Progress.Ads.IsForcedAdDisabledForever);
            _analytics.SetUserProperty(AnalyticsUserProperties.Barricade, AnalyticsItems.GetBarricade(Progress.SelectedDefenceId));
            _analytics.SetUserProperty(AnalyticsUserProperties.CarSkin, AnalyticsItems.GetSkin(Progress.SelectedCarSkinId));

            foreach (var weapon in Progress.Weapons)
                SetUpgrade(StoreItem.Weapon(weapon.Id));

            foreach (var defence in Progress.Defences)
                SetUpgrade(StoreItem.Defence(defence.Id));

            SetUpgrade(StoreItem.Personage((int)PersonagesName.Sniper));
            SetUpgrade(StoreItem.Personage((int)PersonagesName.Bomber));
        }

        private void SetUpgrade(StoreItem item)
        {
            var name = AnalyticsUserProperties.UpgradePrefix + AnalyticsItems.GetItem(item);

            if (_statistics.IsOwned(item))
                _analytics.SetUserProperty(name, _statistics.GetUpgradeLevel(item));
            else
                _analytics.SetUserProperty(name, AnalyticsItems.None);
        }
    }
}
