using SBabchuk.Runtime.Progress;
using UnityEngine;

namespace SBabchuk.Runtime.Analytics
{
    public static class BattleAnalyticsExtensions
    {
        private const int HundredPercent = 100;

        public static AnalyticsEvent AddBattle(this AnalyticsEvent analyticsEvent, BattleSave battle)
            => analyticsEvent
                .Add(AnalyticsParameters.Level, battle.LevelId + 1)
                .Add(AnalyticsParameters.Chapter, battle.ChapterId + 1)
                .Add(AnalyticsParameters.Attempt, battle.Attempt)
                .Add(AnalyticsParameters.Wave, battle.Wave);

        public static AnalyticsEvent AddBarricadeHealth(this AnalyticsEvent analyticsEvent, BattleSave battle)
            => analyticsEvent.Add(AnalyticsParameters.BarricadeHealth, Mathf.RoundToInt(battle.BarricadeHealth * HundredPercent));
    }
}
