using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SBabchuk.Runtime.Databases.Levels;

namespace SBabchuk.Runtime.Gameplay.Levels
{
    public sealed class LevelWaveScheduler
    {
        private readonly Action<EnemyOfWave> _spawnEnemy;
        private Tween _waveDelayTween;
        private Tween _nextWaveTween;
        private Tween _enemySpawnTween;
        private Tween _nextEnemyGroupTween;
        private readonly List<Tween> _activeTweens = new();
        private readonly List<Tween> _heldTweens = new();
        private bool[] _startedWaves;
        private bool[] _completedWaves;
        private Level _level;
        private bool _isStopped;
        private int _countdownHolds;

        public LevelWaveScheduler(Action<EnemyOfWave> spawnEnemy)
        {
            _spawnEnemy = spawnEnemy;
        }

        public event Action<int> WaveStarted;

        public event Action<float> CountdownStarted;

        public event Action CountdownSkipped;

        public event Action CountdownHeld;

        public event Action CountdownReleased;

        public int CurrentWave { get; private set; }
        public bool IsWaveFull { get; private set; }
        public bool CanStartNextWave => !_isStopped
                                        && _level != null
                                        && CurrentWave < _level.Waves.Count
                                        && (_startedWaves == null || !_startedWaves[CurrentWave]);
        public float SecondsUntilNextWave => CanStartNextWave ? GetSecondsUntilNextWave() : 0f;
        public bool IsCountdownHeld => _countdownHolds > 0;

        public void Initialize(Level level)
        {
            Stop();
            _level = level;
            CurrentWave = 0;
            IsWaveFull = false;
            _isStopped = false;
            _startedWaves = new bool[level?.Waves.Count ?? 0];
            _completedWaves = new bool[level?.Waves.Count ?? 0];
        }

        public void Wave()
        {
            if (_isStopped || _level == null)
                return;

            if (CanStartNextWave)
            {
                IsWaveFull = false;
                var waveIndex = CurrentWave;
                _waveDelayTween = TrackCountdown(DOVirtual.DelayedCall(_level.Waves[waveIndex].StartDelay, () =>
                {
                    if (!_isStopped)
                        StartWave(waveIndex);
                }).SetUpdate(false));
            }
        }

        public bool StartNextWave()
        {
            if (!CanStartNextWave)
                return false;

            CountdownSkipped?.Invoke();
            StartWave(CurrentWave);
            return true;
        }

        public void StartWave(int waveIndex)
        {
            if (_isStopped || _level == null || waveIndex < 0 || waveIndex >= _level.Waves.Count)
                return;

            if (_startedWaves != null && _startedWaves[waveIndex])
                return;

            if (_startedWaves != null)
                _startedWaves[waveIndex] = true;
            if (_completedWaves != null)
                _completedWaves[waveIndex] = false;

            IsWaveFull = false;
            var expectedNextWave = waveIndex + 1;
            if (CurrentWave < expectedNextWave)
                CurrentWave = expectedNextWave;

            WaveStarted?.Invoke(waveIndex);

            _nextWaveTween = TrackCountdown(DOVirtual.DelayedCall(_level.Waves[waveIndex].Delay, () =>
            {
                if (_isStopped)
                    return;

                if (CurrentWave == expectedNextWave)
                    Wave();
            }).SetUpdate(false));

            if (expectedNextWave < _level.Waves.Count)
            {
                var secondsUntilNextWave = _level.Waves[waveIndex].Delay + _level.Waves[expectedNextWave].StartDelay;
                CountdownStarted?.Invoke(secondsUntilNextWave);
            }

            WaveHandler(waveIndex, 0);
        }

        public void WaveHandler(int waveIndex, int currentEnemyIndex)
        {
            if (_isStopped || _level == null || waveIndex < 0 || waveIndex >= _level.Waves.Count)
                return;

            var wave = _level.Waves[waveIndex];
            if (currentEnemyIndex < 0)
                return;

            if (currentEnemyIndex >= wave.Enemies.Count)
            {
                CompleteWaveSpawn(waveIndex);
                return;
            }

            IsWaveFull = false;
            var enemyOfWave = wave.Enemies[currentEnemyIndex];
            if (enemyOfWave.CountEnemy <= 0)
            {
                CompleteEnemyGroup(waveIndex, currentEnemyIndex);
                return;
            }

            _enemySpawnTween = Track(DOVirtual.DelayedCall(0, () =>
            {
                if (!_isStopped)
                    _spawnEnemy?.Invoke(enemyOfWave);
            }).SetLoops(enemyOfWave.CountEnemy).OnComplete(() => CompleteEnemyGroup(waveIndex, currentEnemyIndex)).SetUpdate(false));
        }

        private void CompleteEnemyGroup(int waveIndex, int currentEnemyIndex)
        {
            if (_isStopped || _level == null || waveIndex < 0 || waveIndex >= _level.Waves.Count)
                return;

            var wave = _level.Waves[waveIndex];
            var nextEnemy = currentEnemyIndex + 1;
            if (nextEnemy >= wave.Enemies.Count)
            {
                CompleteWaveSpawn(waveIndex);
                return;
            }

            _nextEnemyGroupTween = Track(DOVirtual.DelayedCall(wave.Enemies[nextEnemy].Interval, () =>
            {
                WaveHandler(waveIndex, nextEnemy);
            }).SetUpdate(false));
        }

        private void CompleteWaveSpawn(int waveIndex)
        {
            if (_completedWaves != null && waveIndex >= 0 && waveIndex < _completedWaves.Length)
                _completedWaves[waveIndex] = true;

            IsWaveFull = AreStartedWavesCompleted();
        }

        private bool AreStartedWavesCompleted()
        {
            if (_startedWaves == null || _completedWaves == null)
                return false;

            return !_startedWaves.Where((started, index) => started && !_completedWaves[index]).Any();
        }

        public void HoldCountdown()
        {
            _countdownHolds++;
            if (_countdownHolds > 1)
                return;

            HoldTween(_waveDelayTween);
            HoldTween(_nextWaveTween);
            CountdownHeld?.Invoke();
        }

        public void ReleaseCountdown()
        {
            if (_countdownHolds == 0)
                return;

            _countdownHolds--;
            if (_countdownHolds > 0)
                return;

            foreach (var tween in _heldTweens)
            {
                if (tween != null && tween.IsActive())
                    tween.Play();
            }

            _heldTweens.Clear();
            CountdownReleased?.Invoke();
        }

        private Tween Track(Tween tween)
        {
            _activeTweens.Add(tween);
            tween.OnKill(() => _activeTweens.Remove(tween));
            return tween;
        }

        private Tween TrackCountdown(Tween tween)
        {
            Track(tween);
            if (IsCountdownHeld)
                HoldTween(tween);

            return tween;
        }

        private void HoldTween(Tween tween)
        {
            if (tween == null || !tween.IsActive() || _heldTweens.Contains(tween))
                return;

            tween.Pause();
            _heldTweens.Add(tween);
        }

        public void Stop()
        {
            _isStopped = true;
            for (var i = _activeTweens.Count - 1; i >= 0; i--)
            {
                _activeTweens[i]?.Kill();
            }

            _activeTweens.Clear();
            _heldTweens.Clear();
            _waveDelayTween = null;
            _nextWaveTween = null;
            _enemySpawnTween = null;
            _nextEnemyGroupTween = null;
        }

        private float GetSecondsUntilNextWave()
        {
            if (_waveDelayTween != null && _waveDelayTween.IsActive())
                return GetRemainingSeconds(_waveDelayTween);

            var scheduledDelay = _nextWaveTween != null && _nextWaveTween.IsActive()
                ? GetRemainingSeconds(_nextWaveTween)
                : 0f;

            var nextWaveDelay = _level?.Waves[CurrentWave].StartDelay ?? 0f;
            return scheduledDelay + nextWaveDelay;
        }

        private static float GetRemainingSeconds(Tween tween)
        {
            if (tween == null || !tween.IsActive())
                return 0f;

            return Math.Max(0f, tween.Duration(false) - tween.Elapsed(false));
        }
    }
}
