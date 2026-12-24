#if MODULE_FIREBASE_ANALYTICS
using System.Linq;
using Cysharp.Threading.Tasks;
using Firebase;
using Firebase.Analytics;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.Scripting;

namespace SBabchuk.Runtime.Analytics
{
    [Preserve]
    public sealed class FirebaseAnalyticsProvider : IAnalyticsProvider
    {
        private const int MaxStringLength = 100;
        private const int MaxUserPropertyLength = 36;

        public string Name => "Firebase";

        public async UniTask<bool> InitializeAsync()
        {
            var status = await FirebaseApp.CheckAndFixDependenciesAsync().AsUniTask();
            await UniTask.SwitchToMainThread();

            if (status != DependencyStatus.Available)
            {
                Debug.LogError($"[Analytics]: Firebase dependencies are not available ({status}).");
                return false;
            }

            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            return true;
        }

        public void LogEvent(AnalyticsEvent analyticsEvent)
        {
            if (analyticsEvent.Parameters.Count == 0)
                FirebaseAnalytics.LogEvent(analyticsEvent.Name);
            else
                FirebaseAnalytics.LogEvent(analyticsEvent.Name, analyticsEvent.Parameters.Select(Convert).ToArray());
        }

        public void SetUserProperty(string name, string value)
            => FirebaseAnalytics.SetUserProperty(name, Truncate(value, MaxUserPropertyLength));

        public void SetUserId(string userId)
            => FirebaseAnalytics.SetUserId(userId);

        private static Parameter Convert(AnalyticsParameter parameter)
            => parameter.Type switch
            {
                AnalyticsParameterType.Long => new Parameter(parameter.Name, parameter.LongValue),
                AnalyticsParameterType.Double => new Parameter(parameter.Name, parameter.DoubleValue),
                _ => new Parameter(parameter.Name, Truncate(parameter.StringValue, MaxStringLength))
            };

        private static string Truncate(string value, int length)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value.Length > length ? value.Substring(0, length) : value;
        }
    }
}
#endif
