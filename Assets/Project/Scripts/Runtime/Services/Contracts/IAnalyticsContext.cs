using SBabchuk.Runtime.Analytics;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IAnalyticsContext
    {
        void AppendParameters(AnalyticsEvent analyticsEvent);
    }
}
