using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class DebugAnalyticsProvider : IAnalyticsProvider
    {
        public string Name => "Debug";

        public UniTask<bool> InitializeAsync()
            => UniTask.FromResult(true);

        public void LogEvent(AnalyticsEvent analyticsEvent)
            => Debug.Log($"[Analytics]: {analyticsEvent}");

        public void SetUserProperty(string name, string value)
            => Debug.Log($"[Analytics]: user property {name}={value}");

        public void SetUserId(string userId)
            => Debug.Log($"[Analytics]: user id {userId}");
    }
}
