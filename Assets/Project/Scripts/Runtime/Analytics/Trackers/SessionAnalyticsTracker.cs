using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class SessionAnalyticsTracker : AnalyticsTracker
    {
        private readonly IAnalyticsSession _session;

        private int _levelsPlayed;
        private int _levelsWon;

        public SessionAnalyticsTracker(IAnalyticsService analytics, IAnalyticsSession session, SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _session = session;
            Listen<GameFinishedSignal>(OnGameFinished);
        }

        public override void Initialize()
        {
            base.Initialize();
            _session.Started += OnSessionStarted;
            _session.Ending += OnSessionEnding;
        }

        public override void Dispose()
        {
            base.Dispose();
            _session.Started -= OnSessionStarted;
            _session.Ending -= OnSessionEnding;
        }

        private void OnSessionStarted()
        {
            _levelsPlayed = 0;
            _levelsWon = 0;
        }

        private void OnSessionEnding(AnalyticsEvent sessionEnd)
            => sessionEnd
                .Add(AnalyticsParameters.LevelsPlayed, _levelsPlayed)
                .Add(AnalyticsParameters.LevelsWon, _levelsWon);

        private void OnGameFinished(GameFinishedSignal signal)
        {
            _levelsPlayed++;

            if (signal.Panel == Panels.Win)
                _levelsWon++;
        }
    }
}
