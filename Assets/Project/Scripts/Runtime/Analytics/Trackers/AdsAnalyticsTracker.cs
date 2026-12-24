using SBabchuk.Runtime.Advertisement;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AdsAnalyticsTracker : AnalyticsTracker
    {
        private readonly IAdsService _adsService;

        public AdsAnalyticsTracker(IAnalyticsService analytics, IAdsService adsService, SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _adsService = adsService;
            Listen<RewardedAdOfferShownSignal>(OnOfferShown);
        }

        public override void Initialize()
        {
            base.Initialize();
            _adsService.RewardedVideoRequested += OnRewardedVideoRequested;
            _adsService.RewardedVideoFinished += OnRewardedVideoFinished;
            _adsService.InterstitialDisplayed += OnInterstitialDisplayed;
            _adsService.RevenueReceived += OnRevenueReceived;
        }

        public override void Dispose()
        {
            base.Dispose();
            _adsService.RewardedVideoRequested -= OnRewardedVideoRequested;
            _adsService.RewardedVideoFinished -= OnRewardedVideoFinished;
            _adsService.InterstitialDisplayed -= OnInterstitialDisplayed;
            _adsService.RevenueReceived -= OnRevenueReceived;
        }

        private void OnOfferShown(RewardedAdOfferShownSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.RewardedAdOfferShown)
                .Add(AnalyticsParameters.Placement, signal.Placement)
                .Add(AnalyticsParameters.IsAvailable, signal.IsAvailable));

        private void OnRewardedVideoRequested(AdPlacement placement)
            => Guard(() => Track(new AnalyticsEvent(AnalyticsEvents.RewardedAdClick)
                .Add(AnalyticsParameters.Placement, placement)));

        private void OnRewardedVideoFinished(AdPlacement placement, RewardedAdResult result)
            => Guard(() => Track(new AnalyticsEvent(AnalyticsEvents.RewardedAdResult)
                .Add(AnalyticsParameters.Placement, placement)
                .Add(AnalyticsParameters.Result, result)));

        private void OnInterstitialDisplayed(AdPlacement placement)
            => Guard(() => Track(new AnalyticsEvent(AnalyticsEvents.InterstitialShown)
                .Add(AnalyticsParameters.Placement, placement)));

        private void OnRevenueReceived(AdPlacement placement, AdRevenue revenue)
            => Guard(() => Track(new AnalyticsEvent(AnalyticsEvents.AdImpression)
                .Add(AnalyticsParameters.AdPlatform, revenue.Platform)
                .Add(AnalyticsParameters.AdSource, revenue.Source)
                .Add(AnalyticsParameters.AdFormat, revenue.AdType)
                .Add(AnalyticsParameters.AdUnitName, revenue.AdUnitName)
                .Add(AnalyticsParameters.Placement, placement)
                .Add(AnalyticsParameters.Value, revenue.Value)
                .Add(AnalyticsParameters.Currency, revenue.Currency)));
    }
}
