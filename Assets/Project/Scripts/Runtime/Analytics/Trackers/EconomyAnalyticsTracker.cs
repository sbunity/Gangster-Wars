using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class EconomyAnalyticsTracker : AnalyticsTracker, ITickable
    {
        private readonly IAnalyticsSession _session;
        private readonly IApplicationLifecycle _lifecycle;
        private readonly ConsumablePurchaseBatch _consumables = new();

        private int _gained;
        private int _spent;

        public EconomyAnalyticsTracker(
            IAnalyticsService analytics,
            IAnalyticsSession session,
            IApplicationLifecycle lifecycle,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _session = session;
            _lifecycle = lifecycle;

            Listen<CoinsChangedSignal>(OnCoinsChanged);
            Listen<StoreItemPurchasedSignal>(OnItemPurchased);
            Listen<StoreItemUpgradedSignal>(OnItemUpgraded);
            Listen<ConsumablePurchasedSignal>(OnConsumablePurchased);
            Listen<SceneTransitionStartedSignal>(FlushConsumables);
        }

        public override void Initialize()
        {
            base.Initialize();
            _session.Started += OnSessionStarted;
            _session.Ending += OnSessionEnding;
            _lifecycle.Paused += OnPaused;
        }

        public override void Dispose()
        {
            base.Dispose();
            _session.Started -= OnSessionStarted;
            _session.Ending -= OnSessionEnding;
            _lifecycle.Paused -= OnPaused;
        }

        public void Tick()
        {
            if (_consumables.IsExpired)
                FlushConsumables();
        }

        private void OnSessionStarted()
        {
            _gained = 0;
            _spent = 0;
        }

        private void OnSessionEnding(AnalyticsEvent sessionEnd)
            => Guard(() =>
            {
                FlushConsumables();

                if (_gained > 0 || _spent > 0)
                    Track(new AnalyticsEvent(AnalyticsEvents.EconomySummary)
                        .Add(AnalyticsParameters.Gained, _gained)
                        .Add(AnalyticsParameters.Spent, _spent));
            });

        private void OnPaused()
            => Guard(FlushConsumables);

        private void OnCoinsChanged(CoinsChangedSignal signal)
        {
            if (signal.Transaction == CoinTransaction.None || signal.Delta == 0)
                return;

            if (signal.Delta > 0)
            {
                _gained += signal.Delta;
                TrackCurrency(AnalyticsEvents.CurrencySource, signal.Transaction, signal.Delta);
                return;
            }

            _spent -= signal.Delta;

            if (signal.Transaction is not (CoinTransaction.Ammo or CoinTransaction.Grenade))
                TrackCurrency(AnalyticsEvents.CurrencySink, signal.Transaction, -signal.Delta);
        }

        private void OnItemPurchased(StoreItemPurchasedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.ItemPurchased)
                .Add(AnalyticsParameters.ItemType, AnalyticsItems.GetItemType(signal.Item.Type))
                .Add(AnalyticsParameters.Item, AnalyticsItems.GetItem(signal.Item))
                .Add(AnalyticsParameters.Price, signal.Price));

        private void OnItemUpgraded(StoreItemUpgradedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.UpgradePurchased)
                .Add(AnalyticsParameters.ItemType, AnalyticsItems.GetItemType(signal.Item.Type))
                .Add(AnalyticsParameters.Item, AnalyticsItems.GetItem(signal.Item))
                .Add(AnalyticsParameters.ItemLevel, signal.UpgradeId + 1)
                .Add(AnalyticsParameters.Price, signal.Price));

        private void OnConsumablePurchased(ConsumablePurchasedSignal signal)
        {
            if (!_consumables.Accepts(signal.Type, signal.ItemId))
                FlushConsumables();

            _consumables.Add(signal.Type, signal.ItemId, signal.Amount, signal.Price);
        }

        private void FlushConsumables()
        {
            if (_consumables.IsEmpty)
                return;

            var isAmmo = _consumables.Type == ConsumableType.Ammo;
            var item = isAmmo ? AnalyticsItems.GetWeapon(_consumables.ItemId) : AnalyticsItems.GetGrenade(_consumables.ItemId);
            var price = _consumables.Price;

            Track(new AnalyticsEvent(AnalyticsEvents.ConsumablePurchased)
                .Add(AnalyticsParameters.Screen, GameScreen.Garage)
                .Add(AnalyticsParameters.ItemType, _consumables.Type)
                .Add(AnalyticsParameters.Item, item)
                .Add(AnalyticsParameters.Amount, _consumables.Amount)
                .Add(AnalyticsParameters.Price, price));

            _consumables.Clear();

            Track(new AnalyticsEvent(AnalyticsEvents.CurrencySink)
                .Add(AnalyticsParameters.Screen, GameScreen.Garage)
                .Add(AnalyticsParameters.Source, isAmmo ? CoinTransaction.Ammo : CoinTransaction.Grenade)
                .Add(AnalyticsParameters.Amount, price));
        }

        private void TrackCurrency(string eventName, CoinTransaction transaction, int amount)
            => Track(new AnalyticsEvent(eventName)
                .Add(AnalyticsParameters.Source, transaction)
                .Add(AnalyticsParameters.Amount, amount));
    }
}
