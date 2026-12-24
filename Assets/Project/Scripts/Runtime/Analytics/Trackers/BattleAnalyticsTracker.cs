using System.Collections.Generic;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Databases.Enemies;
using SBabchuk.Runtime.Gameplay.Enemies;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class BattleAnalyticsTracker : AnalyticsTracker
    {
        private readonly IBattleRecorder _recorder;
        private readonly IAssetProvider _assetProvider;
        private readonly Dictionary<int, float> _waveStartTimes = new();
        private readonly Dictionary<EnemyControllerBase, float> _bossSpawnTimes = new();
        private readonly HashSet<WeaponsName> _depletedWeapons = new();

        public BattleAnalyticsTracker(
            IAnalyticsService analytics,
            IBattleRecorder recorder,
            IAssetProvider assetProvider,
            SignalBus signalBus)
            : base(analytics, signalBus)
        {
            _recorder = recorder;
            _assetProvider = assetProvider;

            Listen<LevelStartedSignal>(OnLevelStarted);
            Listen<WaveStartedSignal>(OnWaveStarted);
            Listen<WaveClearedSignal>(OnWaveCleared);
            Listen<NextWaveCalledSignal>(OnNextWaveCalled);
            Listen<EnemySpawnedSignal>(OnEnemySpawned);
            Listen<EnemyDiedSignal>(OnEnemyDied);
            Listen<WeaponAmmoDepletedSignal>(OnWeaponAmmoDepleted);
            Listen<NewEnemyDiscoveredSignal>(OnEnemyDiscovered);
            Listen<NewEnemyNotificationSelectedSignal>(OnEnemyInfoOpened);
        }

        private void OnLevelStarted()
        {
            _waveStartTimes.Clear();
            _bossSpawnTimes.Clear();
            _depletedWeapons.Clear();
        }

        private void OnWaveStarted(WaveStartedSignal signal)
            => _waveStartTimes[signal.WaveIndex] = _recorder.Current.Duration;

        private void OnWaveCleared(WaveClearedSignal signal)
        {
            _waveStartTimes.TryGetValue(signal.WaveIndex, out var startTime);

            Track(new AnalyticsEvent(AnalyticsEvents.WaveComplete)
                .Add(AnalyticsParameters.Duration, GetElapsedSeconds(startTime))
                .AddBarricadeHealth(_recorder.Current));
        }

        private void OnNextWaveCalled(NextWaveCalledSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.NextWaveCalled)
                .Add(AnalyticsParameters.Reward, signal.Reward));

        private void OnEnemySpawned(EnemySpawnedSignal signal)
        {
            var enemy = signal.Enemy;
            if (enemy.Properties.Kind != EnemyKind.Boss)
                return;

            _bossSpawnTimes[enemy] = _recorder.Current.Duration;

            Track(new AnalyticsEvent(AnalyticsEvents.BossFightStart)
                .Add(AnalyticsParameters.Boss, GetEnemyName(enemy.Properties.Id)));
        }

        private void OnEnemyDied(EnemyDiedSignal signal)
        {
            var enemy = signal.Enemy;
            if (!_bossSpawnTimes.Remove(enemy, out var spawnTime))
                return;

            Track(new AnalyticsEvent(AnalyticsEvents.BossDefeated)
                .Add(AnalyticsParameters.Boss, GetEnemyName(enemy.Properties.Id))
                .Add(AnalyticsParameters.Duration, GetElapsedSeconds(spawnTime))
                .AddBarricadeHealth(_recorder.Current));
        }

        private void OnWeaponAmmoDepleted(WeaponAmmoDepletedSignal signal)
        {
            if (_depletedWeapons.Add(signal.Weapon))
                Track(new AnalyticsEvent(AnalyticsEvents.WeaponAmmoDepleted)
                    .Add(AnalyticsParameters.Weapon, signal.Weapon));
        }

        private void OnEnemyDiscovered(NewEnemyDiscoveredSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.EnemyDiscovered)
                .Add(AnalyticsParameters.Enemy, GetEnemyName(signal.EnemyId)));

        private void OnEnemyInfoOpened(NewEnemyNotificationSelectedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.EnemyInfoOpen)
                .Add(AnalyticsParameters.Enemy, GetEnemyName(signal.EnemyId)));

        private int GetElapsedSeconds(float startTime)
            => Mathf.RoundToInt(_recorder.Current.Duration - startTime);

        private string GetEnemyName(int enemyId)
            => _assetProvider.EnemyDatabase.GetEnemy(enemyId)?.DisplayName.ToAnalyticsValue();
    }
}
