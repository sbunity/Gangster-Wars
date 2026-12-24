using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Debug = UnityEngine.Debug;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsNameValidator
    {
        private const int MaxNameLength = 40;
        private const int MaxParameters = 25;

        private static readonly Regex NamePattern = new("^[A-Za-z][A-Za-z0-9_]*$");
        private static readonly string[] ReservedPrefixes = { "firebase_", "google_", "ga_" };
        private static readonly HashSet<string> ReservedEventNames = new()
        {
            "ad_activeview", "ad_click", "ad_exposure", "ad_query", "ad_reward", "adunit_exposure",
            "app_background", "app_clear_data", "app_exception", "app_remove", "app_store_refund",
            "app_store_subscription_cancel", "app_store_subscription_convert", "app_store_subscription_renew",
            "app_update", "app_upgrade", "dynamic_link_app_open", "dynamic_link_app_update", "dynamic_link_first_open",
            "error", "first_open", "first_visit", "in_app_purchase", "notification_dismiss", "notification_foreground",
            "notification_open", "notification_receive", "os_update", "session_start", "session_start_with_rollout",
            "user_engagement",
        };

        private readonly HashSet<string> _validatedEvents = new();

        [Conditional("UNITY_EDITOR")]
        public void Validate(AnalyticsEvent analyticsEvent)
        {
            if (!_validatedEvents.Add(analyticsEvent.Name))
                return;

            if (!IsValidName(analyticsEvent.Name) || ReservedEventNames.Contains(analyticsEvent.Name))
                Debug.LogWarning($"[Analytics]: event name '{analyticsEvent.Name}' is not accepted by Firebase.");

            if (analyticsEvent.Parameters.Count > MaxParameters)
                Debug.LogWarning($"[Analytics]: event '{analyticsEvent.Name}' has {analyticsEvent.Parameters.Count} parameters, Firebase keeps only {MaxParameters}.");

            foreach (var parameter in analyticsEvent.Parameters)
            {
                if (!IsValidName(parameter.Name))
                    Debug.LogWarning($"[Analytics]: parameter '{parameter.Name}' of event '{analyticsEvent.Name}' is not accepted by Firebase.");
            }
        }

        private static bool IsValidName(string value)
            => !string.IsNullOrEmpty(value)
               && value.Length <= MaxNameLength
               && NamePattern.IsMatch(value)
               && !Array.Exists(ReservedPrefixes, prefix => value.StartsWith(prefix, StringComparison.Ordinal));
    }
}
