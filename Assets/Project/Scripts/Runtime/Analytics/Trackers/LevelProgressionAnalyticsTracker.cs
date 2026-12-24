using System.Globalization;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class LevelProgressionAnalyticsTracker : AnalyticsTracker
    {
        private const string LevelTarget = "level";
        private const string DistrictTarget = "district";

        private readonly IAssetProvider _assetProvider;
        private readonly IPlayerProgressService _progressService;
        private readonly IPlayerStatisticsService _statistics;

        public LevelProgressionAnalyticsTracker(
            IAnalyticsService analytics,
            IAssetProvider assetProvider,
            IPlayerProgressService progressService,
            IPlayerStatisticsService statistics,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _assetProvider = assetProvider;
            _progressService = progressService;
            _statistics = statistics;

            Listen<LevelCompletedSignal>(OnLevelCompleted);
            Listen<DistrictUnlockedSignal>(OnDistrictUnlocked);
            Listen<LockedLevelSelectedSignal>(OnLockedLevelSelected);
            Listen<LockedDistrictSelectedSignal>(OnLockedDistrictSelected);
        }

        private void OnLevelCompleted(LevelCompletedSignal signal)
        {
            if (!signal.IsFirstCompletion)
                return;

            var levels = _assetProvider.LevelDatabase;
            var chapterId = levels.GetChapterIdByLevelId(signal.LevelId);

            if (_progressService.GetChapterShortInfo(chapterId)?.IsCompleted == mySwitch.On)
                Track(new AnalyticsEvent(AnalyticsEvents.ChapterComplete)
                    .Add(AnalyticsParameters.ChapterStars, _statistics.GetChapterStars(chapterId)));

            if (!levels.TryGetNextLevelId(signal.LevelId, out _))
                Track(new AnalyticsEvent(AnalyticsEvents.ContentEndReached)
                    .Add(AnalyticsParameters.StarsTotal, _statistics.StarsTotal));
        }

        private void OnDistrictUnlocked(DistrictUnlockedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.DistrictUnlocked)
                .Add(AnalyticsParameters.District, signal.District));

        private void OnLockedLevelSelected(LockedLevelSelectedSignal signal)
            => TrackLockedContent(LevelTarget, (signal.LevelId + 1).ToString(CultureInfo.InvariantCulture));

        private void OnLockedDistrictSelected(LockedDistrictSelectedSignal signal)
            => TrackLockedContent(DistrictTarget, signal.District.ToAnalyticsValue());

        private void TrackLockedContent(string targetType, string target)
            => Track(new AnalyticsEvent(AnalyticsEvents.LockedContentClick)
                .Add(AnalyticsParameters.TargetType, targetType)
                .Add(AnalyticsParameters.Target, target));
    }
}
