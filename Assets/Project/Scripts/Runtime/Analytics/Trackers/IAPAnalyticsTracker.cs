using System.Linq;
using SBabchuk.Runtime.Purchasing;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class IAPAnalyticsTracker : AnalyticsTracker
    {
        private readonly IIAPService _iapService;
        private readonly IPlayerProgressRepository _repository;

        public IAPAnalyticsTracker(
            IAnalyticsService analytics,
            IIAPService iapService,
            IPlayerProgressRepository repository,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _iapService = iapService;
            _repository = repository;
        }

        public override void Initialize()
        {
            base.Initialize();
            _iapService.PurchaseStarted += OnPurchaseStarted;
            _iapService.PurchaseCompleted += OnPurchaseCompleted;
            _iapService.PurchaseFailed += OnPurchaseFailed;
            _iapService.RestoreStarted += OnRestoreStarted;
        }

        public override void Dispose()
        {
            base.Dispose();
            _iapService.PurchaseStarted -= OnPurchaseStarted;
            _iapService.PurchaseCompleted -= OnPurchaseCompleted;
            _iapService.PurchaseFailed -= OnPurchaseFailed;
            _iapService.RestoreStarted -= OnRestoreStarted;
        }

        private void OnPurchaseStarted(ProductKeyType product)
            => Guard(() => Track(CreateEvent(AnalyticsEvents.PurchaseClick, product)));

        private void OnPurchaseCompleted(ProductKeyType product)
        {
            if (!_iapService.IsTestStore)
                Guard(() => TrackPurchase(product));
        }

        private void OnPurchaseFailed(ProductKeyType product, PurchaseFailureReason reason)
            => Guard(() => Track(CreateEvent(AnalyticsEvents.PurchaseFailed, product)
                .Add(AnalyticsParameters.Reason, reason)));

        private void OnRestoreStarted()
            => Guard(() => Track(AnalyticsEvents.PurchaseRestore));

        private void TrackPurchase(ProductKeyType product)
        {
            var data = _iapService.GetProductData(product);

            Track(CreateEvent(AnalyticsEvents.PurchaseCompleted, product)
                .Add(AnalyticsParameters.Price, data != null ? (double)data.Price : 0d)
                .Add(AnalyticsParameters.Currency, data?.ISOCurrencyCode)
                .Add(AnalyticsParameters.IsFirst, _repository.Progress.IAP.Products.Sum(save => save.TimesPurchased) == 1));
        }

        private AnalyticsEvent CreateEvent(string eventName, ProductKeyType product)
            => new AnalyticsEvent(eventName)
                .Add(AnalyticsParameters.Product, product)
                .Add(AnalyticsParameters.ProductId, _iapService.GetIAPItem(product)?.ID);
    }
}
