using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Analytics;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IAnalyticsService
    {
        bool IsReady { get; }
        bool IsDispatching { get; }

        UniTask InitializeAsync();
        void Track(string eventName);
        void Track(AnalyticsEvent analyticsEvent);
        void AddContext(IAnalyticsContext context);
        void RemoveContext(IAnalyticsContext context);
        void SetUserProperty(string name, int value);
        void SetUserProperty(string name, bool value);
        void SetUserProperty(string name, string value);
        void SetUserId(string userId);
    }
}
