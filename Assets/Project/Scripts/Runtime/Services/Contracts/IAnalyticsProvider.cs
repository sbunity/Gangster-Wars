using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Analytics;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IAnalyticsProvider
    {
        string Name { get; }

        UniTask<bool> InitializeAsync();
        void LogEvent(AnalyticsEvent analyticsEvent);
        void SetUserProperty(string name, string value);
        void SetUserId(string userId);
    }
}
