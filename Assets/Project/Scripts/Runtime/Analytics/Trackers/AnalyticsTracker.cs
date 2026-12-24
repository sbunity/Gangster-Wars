using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public abstract class AnalyticsTracker : AnalyticsListener
    {
        private readonly IAnalyticsService _analytics;

        protected AnalyticsTracker(IAnalyticsService analytics, SignalBus signalBus)
            : base(signalBus)
        {
            _analytics = analytics;
        }

        protected void Track(string eventName)
            => _analytics.Track(eventName);

        protected void Track(AnalyticsEvent analyticsEvent)
            => _analytics.Track(analyticsEvent);
    }
}
