using System;
using System.Collections.Generic;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class TutorialAnalyticsTracker : AnalyticsTracker
    {
        private const TutorialStepId LastStep = TutorialStepId.StoreTour;

        private static readonly TutorialStepId[] StepOrder =
        {
            TutorialStepId.Shoot,
            TutorialStepId.Reload,
            TutorialStepId.Barricade,
            TutorialStepId.NewEnemy,
            TutorialStepId.NextWave,
            TutorialStepId.Stars,
            TutorialStepId.WinBackToMenu,
            TutorialStepId.GarageUpgrades,
            TutorialStepId.UpgradeWeapon,
            TutorialStepId.Play,
            TutorialStepId.City,
            TutorialStepId.SelectLevel,
            TutorialStepId.Grenade,
            TutorialStepId.GarageStore,
            TutorialStepId.StoreTour,
            TutorialStepId.Bonus,
            TutorialStepId.SwitchWeapon,
        };

        private readonly ITutorialProgressService _tutorialProgress;
        private readonly IBattleRecorder _recorder;
        private readonly IPlayTimeService _playTime;
        private readonly Dictionary<TutorialStepId, double> _stepStartTimes = new();

        public TutorialAnalyticsTracker(
            IAnalyticsService analytics,
            ITutorialProgressService tutorialProgress,
            IBattleRecorder recorder,
            IPlayTimeService playTime,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _tutorialProgress = tutorialProgress;
            _recorder = recorder;
            _playTime = playTime;

            Listen<LevelStartedSignal>(OnLevelStarted);
            Listen<TutorialStepStartedSignal>(OnStepStarted);
            Listen<TutorialStepCompletedSignal>(OnStepCompleted);
        }

        private void OnLevelStarted(LevelStartedSignal signal)
        {
            var battle = _recorder.Current;
            if (signal.LevelId == _tutorialProgress.TutorialLevelId && battle.Attempt == 1 && !battle.IsReplay)
                Track(AnalyticsEvents.TutorialBegin);
        }

        private void OnStepStarted(TutorialStepStartedSignal signal)
        {
            _stepStartTimes[signal.Step] = _playTime.TotalSeconds;
            Track(CreateStepEvent(AnalyticsEvents.TutorialStepStart, signal.Step));
        }

        private void OnStepCompleted(TutorialStepCompletedSignal signal)
        {
            var step = signal.Step;
            var startTime = _stepStartTimes.TryGetValue(step, out var time) ? time : _playTime.TotalSeconds;

            Track(CreateStepEvent(AnalyticsEvents.TutorialStepComplete, step)
                .Add(AnalyticsParameters.Duration, (int)Math.Round(_playTime.TotalSeconds - startTime)));

            if (step == LastStep)
                Track(AnalyticsEvents.TutorialComplete);
        }

        private static AnalyticsEvent CreateStepEvent(string eventName, TutorialStepId step)
            => new AnalyticsEvent(eventName)
                .Add(AnalyticsParameters.Step, step)
                .Add(AnalyticsParameters.StepIndex, Array.IndexOf(StepOrder, step) + 1);
    }
}
