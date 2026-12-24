using System;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsSession : IAnalyticsSession, IAnalyticsContext, IInitializable, IDisposable
    {
        private const string SessionNumberKey = "analytics_session_number";
        private const string FirstLaunchKey = "analytics_first_launch";
        private const string PendingDurationKey = "analytics_pending_session_duration";

        private readonly IAnalyticsService _analytics;
        private readonly IApplicationLifecycle _lifecycle;
        private readonly AnalyticsSettings _settings;

        private float _startTime;
        private float _pauseTime;
        private bool _isPaused;

        public AnalyticsSession(IAnalyticsService analytics, IApplicationLifecycle lifecycle, AnalyticsSettings settings)
        {
            _analytics = analytics;
            _lifecycle = lifecycle;
            _settings = settings;
        }

        public event Action Started;
        public event Action<AnalyticsEvent> Ending;

        public int Number { get; private set; }
        public bool IsActive { get; private set; }

        private float CurrentTime => _isPaused ? _pauseTime : Time.realtimeSinceStartup;
        private float Duration => Mathf.Max(0f, CurrentTime - _startTime);

        public void Initialize()
        {
            _analytics.AddContext(this);
            _lifecycle.Paused += Pause;
            _lifecycle.Resumed += Resume;
            _lifecycle.Quitting += End;
        }

        public void Dispose()
        {
            _analytics.RemoveContext(this);
            _lifecycle.Paused -= Pause;
            _lifecycle.Resumed -= Resume;
            _lifecycle.Quitting -= End;
        }

        public void Begin()
        {
            if (IsActive || !_settings.IsEnabled)
                return;

            Number = PlayerPrefs.GetInt(SessionNumberKey, 0);

            ReportInterruptedSession();
            ReportFirstLaunch();
            StartSession();
        }

        public void AppendParameters(AnalyticsEvent analyticsEvent)
        {
            if (Number > 0)
                analyticsEvent.Add(AnalyticsParameters.SessionNumber, Number);
        }

        private void Pause()
        {
            if (!IsActive || _isPaused)
                return;

            _pauseTime = Time.realtimeSinceStartup;
            _isPaused = true;

            PlayerPrefs.SetFloat(PendingDurationKey, Duration);
            PlayerPrefs.Save();
        }

        private void Resume()
        {
            if (!_isPaused)
                return;

            if (Time.realtimeSinceStartup - _pauseTime < _settings.SessionTimeout)
            {
                _isPaused = false;
                ClearPendingSession();
                return;
            }

            FinishSession();
            StartSession();
        }

        private void End()
        {
            if (IsActive)
                FinishSession();
        }

        private void StartSession()
        {
            _isPaused = false;
            Number++;

            PlayerPrefs.SetInt(SessionNumberKey, Number);
            PlayerPrefs.Save();

            _startTime = Time.realtimeSinceStartup;
            IsActive = true;

            _analytics.Track(AnalyticsEvents.SessionStart);
            Started?.Invoke();
        }

        private void FinishSession()
        {
            var sessionEnd = new AnalyticsEvent(AnalyticsEvents.SessionEnd)
                .Add(AnalyticsParameters.Duration, Mathf.RoundToInt(Duration))
                .Add(AnalyticsParameters.Interrupted, false);

            Ending?.Invoke(sessionEnd);

            IsActive = false;
            _isPaused = false;
            ClearPendingSession();

            _analytics.Track(sessionEnd);
        }

        private void ReportInterruptedSession()
        {
            if (!PlayerPrefs.HasKey(PendingDurationKey))
                return;

            var duration = PlayerPrefs.GetFloat(PendingDurationKey, 0f);
            ClearPendingSession();

            _analytics.Track(new AnalyticsEvent(AnalyticsEvents.SessionEnd)
                .Add(AnalyticsParameters.Duration, Mathf.RoundToInt(duration))
                .Add(AnalyticsParameters.Interrupted, true));
        }

        private void ReportFirstLaunch()
        {
            if (PlayerPrefs.HasKey(FirstLaunchKey))
                return;

            PlayerPrefs.SetInt(FirstLaunchKey, 1);
            _analytics.Track(AnalyticsEvents.FirstLaunch);
        }

        private static void ClearPendingSession()
        {
            if (!PlayerPrefs.HasKey(PendingDurationKey))
                return;

            PlayerPrefs.DeleteKey(PendingDurationKey);
            PlayerPrefs.Save();
        }
    }
}
