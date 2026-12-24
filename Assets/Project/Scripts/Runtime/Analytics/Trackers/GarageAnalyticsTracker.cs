using System;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Purchasing;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using SBabchuk.Runtime.UI.WeaponStore.Info;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class GarageAnalyticsTracker : AnalyticsTracker
    {
        private readonly IGameScreenService _screen;
        private readonly IPlayTimeService _playTime;
        private readonly IPlayerStatisticsService _statistics;
        private readonly IIAPService _iapService;

        private bool _isOpen;
        private double _openTime;
        private int _purchases;
        private int _coinsSpent;

        public GarageAnalyticsTracker(
            IAnalyticsService analytics,
            IGameScreenService screen,
            IPlayTimeService playTime,
            IPlayerStatisticsService statistics,
            IIAPService iapService,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _screen = screen;
            _playTime = playTime;
            _statistics = statistics;
            _iapService = iapService;

            Listen<CoinsChangedSignal>(OnCoinsChanged);
            Listen<StoreTabSelectedSignal>(OnTabSelected);
            Listen<StoreItemInfoOpenedSignal>(OnItemInfoOpened);
            Listen<BarricadeSelectedSignal>(OnBarricadeSelected);
            Listen<GangsterPanelOpenedSignal>(OnGangsterPanelOpened);
            Listen<CarSkinsOpenedSignal>(OnCarSkinsOpened);
            Listen<CarSkinUnlockedSignal>(OnCarSkinUnlocked);
            Listen<CarSkinSelectedSignal>(OnCarSkinSelected);
        }

        public override void Initialize()
        {
            base.Initialize();
            _screen.Changed += OnScreenChanged;
            _iapService.PurchaseCompleted += OnPurchaseCompleted;
        }

        public override void Dispose()
        {
            base.Dispose();
            _screen.Changed -= OnScreenChanged;
            _iapService.PurchaseCompleted -= OnPurchaseCompleted;
        }

        private void OnScreenChanged(GameScreen screen)
            => Guard(() =>
            {
                if (_isOpen)
                    Close();

                if (screen == GameScreen.Garage)
                    Open();
            });

        private void Open()
        {
            _isOpen = true;
            _openTime = _playTime.TotalSeconds;
            _purchases = 0;
            _coinsSpent = 0;

            Track(new AnalyticsEvent(AnalyticsEvents.GarageOpen)
                .Add(AnalyticsParameters.AffordableItems, _statistics.CountAffordableItems()));
        }

        private void Close()
        {
            _isOpen = false;

            Track(new AnalyticsEvent(AnalyticsEvents.GarageClose)
                .Add(AnalyticsParameters.Screen, GameScreen.Garage)
                .Add(AnalyticsParameters.Duration, (int)Math.Round(_playTime.TotalSeconds - _openTime))
                .Add(AnalyticsParameters.Purchases, _purchases)
                .Add(AnalyticsParameters.CoinsSpent, _coinsSpent));
        }

        private void OnCoinsChanged(CoinsChangedSignal signal)
        {
            if (!_isOpen || signal.Delta >= 0)
                return;

            _purchases++;
            _coinsSpent -= signal.Delta;
        }

        private void OnPurchaseCompleted(ProductKeyType product)
        {
            if (_isOpen && !_iapService.IsTestStore)
                _purchases++;
        }

        private void OnTabSelected(StoreTabSelectedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.StoreTabOpen)
                .Add(AnalyticsParameters.Tab, signal.Tab));

        private void OnItemInfoOpened(StoreItemInfoOpenedSignal signal)
        {
            var (itemType, item) = signal.ItemType switch
            {
                StoreInfoItemType.Weapon => (AnalyticsItems.Weapon, AnalyticsItems.GetWeapon(signal.ItemId)),
                StoreInfoItemType.Grenade => (AnalyticsItems.Grenade, AnalyticsItems.GetGrenade(signal.ItemId)),
                _ => (AnalyticsItems.Barricade, AnalyticsItems.GetBarricade(signal.ItemId))
            };

            Track(new AnalyticsEvent(AnalyticsEvents.ItemInfoOpen)
                .Add(AnalyticsParameters.ItemType, itemType)
                .Add(AnalyticsParameters.Item, item));
        }

        private void OnBarricadeSelected(BarricadeSelectedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.BarricadeSelected)
                .Add(AnalyticsParameters.Item, AnalyticsItems.GetBarricade(signal.BarricadeId)));

        private void OnGangsterPanelOpened(GangsterPanelOpenedSignal signal)
        {
            var gangster = StoreItem.Personage((int)signal.Gangster);

            Track(new AnalyticsEvent(AnalyticsEvents.GangsterPanelOpen)
                .Add(AnalyticsParameters.Item, AnalyticsItems.GetItem(gangster))
                .Add(AnalyticsParameters.IsOwned, _statistics.IsOwned(gangster)));
        }

        private void OnCarSkinsOpened()
            => Track(AnalyticsEvents.SkinsPageOpen);

        private void OnCarSkinUnlocked(CarSkinUnlockedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.SkinUnlocked)
                .Add(AnalyticsParameters.Skin, AnalyticsItems.GetSkin(signal.SkinId))
                .Add(AnalyticsParameters.Source, signal.Source));

        private void OnCarSkinSelected(CarSkinSelectedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.SkinSelected)
                .Add(AnalyticsParameters.Skin, AnalyticsItems.GetSkin(signal.SkinId)));
    }
}
