using System;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class LaunchAnalyticsTracker : AnalyticsTracker
    {
        private const string LaunchScene = "launch";

        private float _dialogDuration;
        private string _previousScene = LaunchScene;

        public LaunchAnalyticsTracker(IAnalyticsService analytics, SignalBus signalBus)
            : base(analytics, signalBus)
        {
            Listen<ConsentAnsweredSignal>(OnConsentAnswered);
            Listen<BootstrapCompletedSignal>(OnBootstrapCompleted);
            Listen<SceneTransitionCompletedSignal>(OnTransitionCompleted);
        }

        private void OnConsentAnswered(ConsentAnsweredSignal signal)
        {
            _dialogDuration += signal.Duration;

            Track(new AnalyticsEvent(AnalyticsEvents.ConsentResult)
                .Add(AnalyticsParameters.Type, signal.Type)
                .Add(AnalyticsParameters.Status, signal.Answer));
        }

        private void OnBootstrapCompleted()
            => Track(new AnalyticsEvent(AnalyticsEvents.AppLoaded)
                .Add(AnalyticsParameters.LoadTime, RoundSeconds(Time.realtimeSinceStartup - _dialogDuration)));

        private void OnTransitionCompleted(SceneTransitionCompletedSignal signal)
        {
            var scene = signal.SceneName.ToGameScreen().ToAnalyticsValue();

            Track(new AnalyticsEvent(AnalyticsEvents.SceneLoaded)
                .Add(AnalyticsParameters.Scene, scene)
                .Add(AnalyticsParameters.From, _previousScene)
                .Add(AnalyticsParameters.LoadTime, RoundSeconds(signal.Duration)));

            _previousScene = scene;
        }

        private static double RoundSeconds(float seconds)
            => Math.Round(Math.Max(0f, seconds), 1);
    }
}
