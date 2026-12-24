using System;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class GameAnalyticsContext : IAnalyticsContext, IInitializable, IDisposable
    {
        private const double SecondsInMinute = 60d;

        private readonly IAnalyticsService _analytics;
        private readonly IPlayerProgressRepository _repository;
        private readonly IPlayerStatisticsService _statistics;
        private readonly IPlayTimeService _playTime;
        private readonly IGameScreenService _screen;

        public GameAnalyticsContext(
            IAnalyticsService analytics,
            IPlayerProgressRepository repository,
            IPlayerStatisticsService statistics,
            IPlayTimeService playTime,
            IGameScreenService screen)
        {
            _analytics = analytics;
            _repository = repository;
            _statistics = statistics;
            _playTime = playTime;
            _screen = screen;
        }

        public void Initialize()
            => _analytics.AddContext(this);

        public void Dispose()
            => _analytics.RemoveContext(this);

        public void AppendParameters(AnalyticsEvent analyticsEvent)
        {
            analyticsEvent.Add(AnalyticsParameters.Screen, _screen.Current);

            if (!_repository.IsLoaded)
                return;

            analyticsEvent
                .Add(AnalyticsParameters.LevelsCompleted, _statistics.LevelsCompleted)
                .Add(AnalyticsParameters.Coins, _repository.Progress.Coin)
                .Add(AnalyticsParameters.PlayTime, (int)(_playTime.TotalSeconds / SecondsInMinute));
        }
    }
}
