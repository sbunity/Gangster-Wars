using System;
using UnityEngine;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Gameplay.Levels;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine.Serialization;
using Zenject;
using SBabchuk.Runtime.Databases.BombStore;
using SBabchuk.Runtime.Databases.Bullets;
using SBabchuk.Runtime.Databases.Levels;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Gameplay.Barricades;
using SBabchuk.Runtime.Gameplay.Bonuses;
using SBabchuk.Runtime.Gameplay.Collisions;
using SBabchuk.Runtime.Gameplay.Enemies;
using SBabchuk.Runtime.Gameplay.Grenades;
using SBabchuk.Runtime.Gameplay.Projectiles;
using SBabchuk.Runtime.UI;

namespace SBabchuk.Runtime.Gameplay.Levels
{
    public class LevelController : MonoBehaviour, ILevelWaveControlService
    {
        [SerializeField, FormerlySerializedAs("WaveBar")]
        private FilledBarController _waveBar;

        private LevelDatabase _database;
        private RandomPathPicker _pathPicker;
        private LevelEntityTracker _entityTracker;
        private LevelWaveScheduler _waveScheduler;
        private Level _properties;
        private int _maxEnemyCount;
        private float _fillStep;
        private bool _isLevelFinished;
        private IAssetProvider _assetProvider;
        private IPlayerProgressService _progressService;
        private IWaveSkipRewardService _waveSkipRewardService;
        private IEnemyDiscoveryService _enemyDiscoveryService;
        private IGameFactory _gameFactory;
        private ILevelFlowService _levelFlowService;
        private BarricadeController _barricadeController;
        private LevelBackground _levelBackground;
        private SignalBus _signalBus;
        private SignalSubscriptions _signals;
        private bool _isWaveFull;
        public bool CanStartNextWave => !_isLevelFinished
                                        && _waveScheduler != null
                                        && _waveScheduler.CanStartNextWave;
        public float SecondsUntilNextWave => CanStartNextWave ? _waveScheduler.SecondsUntilNextWave : 0f;

        private void OnEnable()
        {
            _signals?.Enable();
        }

        private void OnDisable()
        {
            _signals?.Disable();
            StopLevelScheduling();
        }

        [Inject]
        public void Construct(IAssetProvider assetProvider, IPlayerProgressService progressService, IWaveSkipRewardService waveSkipRewardService, IEnemyDiscoveryService enemyDiscoveryService, IGameFactory gameFactory, ILevelFlowService levelFlowService, LevelEntityTracker entityTracker, BarricadeController barricadeController, LevelBackground levelBackground, SignalBus signalBus)
        {
            _assetProvider = assetProvider;
            _progressService = progressService;
            _waveSkipRewardService = waveSkipRewardService;
            _enemyDiscoveryService = enemyDiscoveryService;
            _gameFactory = gameFactory;
            _levelFlowService = levelFlowService;
            _entityTracker = entityTracker;
            _barricadeController = barricadeController;
            _levelBackground = levelBackground;
            _pathPicker = new RandomPathPicker(levelBackground.PathCount);
            _signalBus = signalBus;
            _signals = new SignalSubscriptions(signalBus)
                .Add<EnemyDiedSignal>(DeleteEnemy)
                .Add<BonusPoppedSignal>(PopBonus)
                .Add<GameFinishedSignal>(HandleGameOver);
            _signals.Enable();
        }

        private void Awake()
        {
            _waveScheduler = new LevelWaveScheduler(SpawnEnemies);
            _waveScheduler.WaveStarted += OnWaveStarted;
            _waveScheduler.CountdownStarted += OnWaveCountdownStarted;
            _waveScheduler.CountdownSkipped += OnWaveCountdownSkipped;
            _waveScheduler.CountdownHeld += OnWaveCountdownHeld;
            _waveScheduler.CountdownReleased += OnWaveCountdownReleased;
        }

        private void OnDestroy()
        {
            if (_waveScheduler == null)
                return;

            _waveScheduler.WaveStarted -= OnWaveStarted;
            _waveScheduler.CountdownStarted -= OnWaveCountdownStarted;
            _waveScheduler.CountdownSkipped -= OnWaveCountdownSkipped;
            _waveScheduler.CountdownHeld -= OnWaveCountdownHeld;
            _waveScheduler.CountdownReleased -= OnWaveCountdownReleased;
        }

        private void OnWaveStarted(int waveIndex)
            => _signalBus?.Fire(new WaveStartedSignal(waveIndex));

        private void OnWaveCountdownStarted(float duration)
            => _signalBus?.Fire(new WaveCountdownStartedSignal(duration));

        private void OnWaveCountdownSkipped()
            => _signalBus?.Fire(new WaveCountdownSkippedSignal());

        private void OnWaveCountdownHeld()
            => _signalBus?.Fire(new WaveCountdownHeldSignal());

        private void OnWaveCountdownReleased()
            => _signalBus?.Fire(new WaveCountdownReleasedSignal());

        private void Start()
        {
            _database = _assetProvider.LevelDatabase;
            Init(_progressService.CurrentLevelId);
            StartLevel();
        }

        public void Init(int id = 0)
        {
            _properties = _database.GetLevel(id);
            _levelFlowService?.Start(_properties);
            _entityTracker.Clear();
            _maxEnemyCount = 0;

            foreach (Waves wave in _properties.Waves)
            {
                foreach (EnemyOfWave enemies in wave.Enemies)
                {
                    _maxEnemyCount += enemies.CountEnemy;
                }
            }

            _fillStep = 1.0f / _maxEnemyCount;
            _waveScheduler.Initialize(_properties);
        }

        public void Restart()
        {
            Time.timeScale = 1;
        }

        public void StartLevel()
        {
            if (_properties != null)
            {
                _isLevelFinished = false;
                Wave();
            }
            else
            {
                Debug.LogWarning("Level properties are missing.");
            }
        }

        public void ContinueLevel()
        {
            StartLevel();
        }

        public void Wave()
        {
            if (_isLevelFinished)
                return;

            _isWaveFull = false;
            _waveScheduler.Wave();
        }

        public void StartWave(int waveIndex)
        {
            if (_isLevelFinished)
                return;

            _waveScheduler.StartWave(waveIndex);
        }

        public int StartNextWave()
        {
            if (_isLevelFinished)
                return 0;

            if (_waveScheduler == null)
                return 0;

            var secondsUntilNextWave = _waveScheduler.SecondsUntilNextWave;
            if (!_waveScheduler.StartNextWave())
                return 0;

            var reward = _waveSkipRewardService?.GrantReward(secondsUntilNextWave) ?? 0;
            _signalBus?.Fire(new NextWaveCalledSignal(reward));
            return reward;
        }

        public IDisposable HoldCountdown()
        {
            var scheduler = _waveScheduler;
            scheduler.HoldCountdown();
            return new DisposableAction(scheduler.ReleaseCountdown);
        }

        public void WaveHandler(int waveIndex, int currentEnemyIndex)
        {
            if (_isLevelFinished)
                return;

            _waveScheduler.WaveHandler(waveIndex, currentEnemyIndex);
        }

        public void SpawnEnemies(EnemyOfWave enemyOfWave)
        {
            if (_isLevelFinished)
                return;

            var path = _pathPicker.Next();
            var enemy = _gameFactory.CreateEnemy(enemyOfWave, _levelBackground.SpawnPoints[path], _levelBackground.TargetPoints[path]);
            if (enemy != null)
            {
                _entityTracker.AddEnemy(enemy);
                _signalBus?.Fire(new EnemySpawnedSignal(enemy));
                _enemyDiscoveryService?.TryDiscover(enemy.Properties);
                _waveBar.UpdateFilled(_fillStep);
            }
            else
            {
                Debug.LogWarning("EnemyControllerBase is missing from the spawned enemy.");
            }
        }

        private void DeleteEnemy(EnemyDiedSignal signal)
        {
            DeleteEnemy(signal.Enemy);
        }

        public void DeleteEnemy(EnemyControllerBase enemy)
        {
            _entityTracker.RemoveEnemy(enemy);
            if (_entityTracker.EnemyCount == 0)
            {
                CheckGameOver();
                NotifyWaveCleared();
            }
        }

        private void NotifyWaveCleared()
        {
            if (_isLevelFinished || _levelFlowService.IsFinished || !_waveScheduler.IsWaveFull)
                return;

            _signalBus?.Fire(new WaveClearedSignal(_waveScheduler.CurrentWave - 1));
        }

        private void CheckGameOver()
        {
            if (_isLevelFinished || _levelFlowService.IsFinished)
                return;

            _isWaveFull = _waveScheduler.IsWaveFull;
            if (_waveScheduler.CurrentWave == _properties.Waves.Count)
            {
                if (_isWaveFull)
                {
                    if (_entityTracker.EnemyCount == 0)
                    {
                        var barricadeController = _barricadeController;
                        if (barricadeController == null)
                            return;

                        var healthPercent = (float)barricadeController.CurrentHealth / (float)barricadeController.MaxHealth;
                        _progressService.CompleteCurrentLevel(healthPercent);
                        _levelFlowService.Finish(Panels.Win);
                    }
                }
            }
        }

        private void HandleGameOver(GameFinishedSignal signal)
        {
            HandleGameOver(signal.Panel);
        }

        private void HandleGameOver(Panels panel)
        {
            _isLevelFinished = true;
            StopLevelScheduling();
        }

        private void StopLevelScheduling()
        {
            _waveScheduler?.Stop();
        }

        private void PopBonus(BonusPoppedSignal signal)
        {
            PopBonus(signal.Bonus);
        }

        public void PopBonus(BonusController bonus)
        {
            _entityTracker.RemoveBonus(bonus);
        }
    }
}
