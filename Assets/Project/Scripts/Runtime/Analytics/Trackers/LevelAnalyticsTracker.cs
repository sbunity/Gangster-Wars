using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class LevelAnalyticsTracker : AnalyticsTracker
    {
        private readonly IBattleRecorder _recorder;
        private readonly IAnalyticsSession _session;
        private readonly IPlayerProgressService _progressService;
        private readonly IPlayerStatisticsService _statistics;

        private LevelEntryPoint _entryPoint = LevelEntryPoint.LevelSelect;
        private BattleResult _result;
        private int _stars;

        public LevelAnalyticsTracker(
            IAnalyticsService analytics,
            IBattleRecorder recorder,
            IAnalyticsSession session,
            IPlayerProgressService progressService,
            IPlayerStatisticsService statistics,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _recorder = recorder;
            _session = session;
            _progressService = progressService;
            _statistics = statistics;

            Listen<LevelRequestedSignal>(OnLevelRequested);
            Listen<LevelStartedSignal>(OnLevelStarted);
            Listen<LevelCompletedSignal>(OnLevelCompleted);
            Listen<GameFinishedSignal>(OnGameFinished);
            Listen<LevelResultActionSelectedSignal>(OnResultActionSelected);
        }

        public override void Initialize()
        {
            base.Initialize();
            _session.Started += OnSessionStarted;
        }

        public override void Dispose()
        {
            base.Dispose();
            _session.Started -= OnSessionStarted;
        }

        private void OnSessionStarted()
            => Guard(ReportInterruptedBattle);

        private void ReportInterruptedBattle()
        {
            if (_recorder.TryTakeInterrupted(out var battle))
                TrackLevelEnd(battle, BattleResult.Interrupted, 0);
        }

        private void OnLevelRequested(LevelRequestedSignal signal)
            => _entryPoint = signal.EntryPoint;

        private void OnLevelStarted()
        {
            var barricadeId = _progressService.SelectedDefenceId;
            _stars = 0;

            Track(new AnalyticsEvent(AnalyticsEvents.LevelStart)
                .Add(AnalyticsParameters.Source, _entryPoint)
                .Add(AnalyticsParameters.IsReplay, _recorder.Current.IsReplay)
                .Add(AnalyticsParameters.Barricade, AnalyticsItems.GetBarricade(barricadeId))
                .Add(AnalyticsParameters.BarricadeLevel, _statistics.GetUpgradeLevel(StoreItem.Defence(barricadeId)))
                .Add(AnalyticsParameters.WeaponsOwned, _statistics.WeaponsOwned)
                .Add(AnalyticsParameters.GangstersOwned, _statistics.GangstersOwned)
                .Add(AnalyticsParameters.GrenadesCount, _statistics.GrenadesCount));
        }

        private void OnLevelCompleted(LevelCompletedSignal signal)
            => _stars = signal.Stars;

        private void OnGameFinished(GameFinishedSignal signal)
        {
            _result = GetResult(signal);

            if (_recorder.Current != null)
                TrackLevelEnd(_recorder.Current, _result, _result == BattleResult.Win ? _stars : 0);
        }

        private void OnResultActionSelected(LevelResultActionSelectedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.LevelResultClick)
                .Add(AnalyticsParameters.Result, _result)
                .Add(AnalyticsParameters.Action, signal.Action));

        private void TrackLevelEnd(BattleSave battle, BattleResult result, int stars)
        {
            Track(new AnalyticsEvent(AnalyticsEvents.LevelEnd)
                .AddBattle(battle)
                .Add(AnalyticsParameters.Result, result)
                .Add(AnalyticsParameters.Stars, stars)
                .AddBarricadeHealth(battle)
                .Add(AnalyticsParameters.Duration, Mathf.RoundToInt(battle.Duration))
                .Add(AnalyticsParameters.Kills, battle.Kills)
                .Add(AnalyticsParameters.CoinsEarned, battle.CoinsEarned)
                .Add(AnalyticsParameters.GrenadesUsed, battle.GetUsedAmount(BattleItemType.Grenade))
                .Add(AnalyticsParameters.BonusesCollected, battle.BonusesCollected)
                .Add(AnalyticsParameters.WavesSkipped, battle.WavesSkipped)
                .Add(AnalyticsParameters.IsReplay, battle.IsReplay));

            foreach (var item in battle.Items)
                TrackItemSummary(battle, item);
        }

        private void TrackItemSummary(BattleSave battle, BattleItemSave item)
            => Track(new AnalyticsEvent(AnalyticsEvents.BattleItemSummary)
                .AddBattle(battle)
                .Add(AnalyticsParameters.ItemType, item.Type)
                .Add(AnalyticsParameters.Item, item.Type == BattleItemType.Weapon ? AnalyticsItems.GetWeapon(item.Id) : AnalyticsItems.GetGrenade(item.Id))
                .Add(AnalyticsParameters.ItemLevel, item.Level)
                .Add(AnalyticsParameters.Amount, item.Amount));

        private static BattleResult GetResult(GameFinishedSignal signal)
        {
            if (signal.Panel == Panels.Win)
                return BattleResult.Win;

            return signal.IsSurrender ? BattleResult.Surrender : BattleResult.Lose;
        }
    }
}
