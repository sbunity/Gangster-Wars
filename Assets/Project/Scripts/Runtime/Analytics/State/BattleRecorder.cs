using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class BattleRecorder : AnalyticsListener, IBattleRecorder, IAnalyticsContext, ITickable
    {
        private readonly IAnalyticsService _analytics;
        private readonly IAnalyticsSaveService _save;
        private readonly IAssetProvider _assetProvider;
        private readonly ITutorialProgressService _levelProgress;
        private readonly IPlayerStatisticsService _statistics;

        public BattleRecorder(
            IAnalyticsService analytics,
            IAnalyticsSaveService save,
            IAssetProvider assetProvider,
            ITutorialProgressService levelProgress,
            IPlayerStatisticsService statistics,
            SignalBus signalBus)
            : base(signalBus)
        {
            _analytics = analytics;
            _save = save;
            _assetProvider = assetProvider;
            _levelProgress = levelProgress;
            _statistics = statistics;

            Listen<LevelStartedSignal>(OnLevelStarted);
            Listen<WaveStartedSignal>(OnWaveStarted);
            Listen<NextWaveCalledSignal>(OnNextWaveCalled);
            Listen<BarricadeHealthChangedSignal>(OnBarricadeHealthChanged);
            Listen<EnemyDiedSignal>(OnEnemyDied);
            Listen<BonusPoppedSignal>(OnBonusCollected);
            Listen<LevelCoinsEarnedSignal>(OnCoinsEarned);
            Listen<WeaponFiredSignal>(OnWeaponFired);
            Listen<GrenadeThrownSignal>(OnGrenadeThrown);
            Listen<GameFinishedSignal>(OnGameFinished);
            Listen<SceneTransitionStartedSignal>(OnTransitionStarted);
        }

        public BattleSave Current { get; private set; }

        private bool IsActive => Current != null && Current.IsActive;

        public override void Initialize()
        {
            base.Initialize();
            _analytics.AddContext(this);
        }

        public override void Dispose()
        {
            base.Dispose();
            _analytics.RemoveContext(this);
        }

        public void Tick()
        {
            if (IsActive)
                Current.Duration += Time.deltaTime;
        }

        public bool TryTakeInterrupted(out BattleSave battle)
        {
            battle = null;
            if (Current != null || !_save.IsLoaded || !_save.Data.Battle.IsActive)
                return false;

            battle = _save.Data.Battle;
            _save.Data.Battle = new BattleSave();
            _save.Save();
            return true;
        }

        public void AppendParameters(AnalyticsEvent analyticsEvent)
        {
            if (Current != null)
                analyticsEvent.AddBattle(Current);
        }

        private void OnLevelStarted(LevelStartedSignal signal)
        {
            var levelId = signal.LevelId;
            Current = new BattleSave(
                levelId,
                _assetProvider.LevelDatabase.GetChapterIdByLevelId(levelId),
                _save.Data.AddAttempt(levelId),
                _levelProgress.IsLevelCompleted(levelId));

            _save.Data.Battle = Current;
            _save.Save();
        }

        private void OnWaveStarted(WaveStartedSignal signal)
        {
            if (!IsActive)
                return;

            Current.Wave = signal.WaveIndex + 1;
            _save.Save();
        }

        private void OnNextWaveCalled()
        {
            if (IsActive)
                Current.WavesSkipped++;
        }

        private void OnBarricadeHealthChanged(BarricadeHealthChangedSignal signal)
        {
            if (IsActive)
                Current.BarricadeHealth = Mathf.Clamp01(signal.NormalizedHealth);
        }

        private void OnEnemyDied()
        {
            if (IsActive)
                Current.Kills++;
        }

        private void OnBonusCollected()
        {
            if (IsActive)
                Current.BonusesCollected++;
        }

        private void OnCoinsEarned(LevelCoinsEarnedSignal signal)
        {
            if (IsActive)
                Current.CoinsEarned += signal.Amount;
        }

        private void OnWeaponFired(WeaponFiredSignal signal)
        {
            var id = (int)signal.Weapon;
            AddUsage(BattleItemType.Weapon, id, _statistics.GetUpgradeLevel(StoreItem.Weapon(id)));
        }

        private void OnGrenadeThrown(GrenadeThrownSignal signal)
            => AddUsage(BattleItemType.Grenade, (int)signal.Grenade, 0);

        private void AddUsage(BattleItemType type, int id, int level)
        {
            if (!IsActive)
                return;

            var item = Current.GetItem(type, id) ?? Current.AddItem(type, id, level);
            item.Amount++;
        }

        private void OnGameFinished()
        {
            if (!IsActive)
                return;

            Current.IsActive = false;
            _save.Save();
        }

        private void OnTransitionStarted()
            => Current = null;
    }
}
