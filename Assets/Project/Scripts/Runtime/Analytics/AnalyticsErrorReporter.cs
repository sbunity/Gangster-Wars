using System;
using System.Collections.Generic;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsErrorReporter : IInitializable, IDisposable
    {
        private readonly IAnalyticsService _analytics;
        private readonly AnalyticsSettings _settings;
        private readonly HashSet<string> _reportedErrors = new();

        public AnalyticsErrorReporter(IAnalyticsService analytics, AnalyticsSettings settings)
        {
            _analytics = analytics;
            _settings = settings;
        }

        public void Initialize()
        {
            if (_settings.TrackErrors)
                Application.logMessageReceived += OnLogMessageReceived;
        }

        public void Dispose()
            => Application.logMessageReceived -= OnLogMessageReceived;

        private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Exception || _analytics.IsDispatching || _reportedErrors.Count >= _settings.MaxErrorsPerSession)
                return;

            var firstFrame = GetFirstLine(stackTrace);
            if (!_reportedErrors.Add(condition + firstFrame))
                return;

            _analytics.Track(new AnalyticsEvent(AnalyticsEvents.ErrorLogged)
                .Add(AnalyticsParameters.Type, GetExceptionType(condition))
                .Add(AnalyticsParameters.Message, condition)
                .Add(AnalyticsParameters.Stack, firstFrame));
        }

        private static string GetExceptionType(string condition)
        {
            var separatorIndex = condition.IndexOf(':');
            return separatorIndex > 0 ? condition.Substring(0, separatorIndex) : condition;
        }

        private static string GetFirstLine(string value)
        {
            var lineEnd = value.IndexOf('\n');
            return (lineEnd >= 0 ? value.Substring(0, lineEnd) : value).Trim();
        }
    }
}
