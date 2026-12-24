using System;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine.SceneManagement;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class GameScreenService : AnalyticsListener, IGameScreenService
    {
        public GameScreenService(SignalBus signalBus)
            : base(signalBus)
        {
            Listen<SceneTransitionStartedSignal>(OnTransitionStarted);
        }

        public event Action<GameScreen> Changed;

        public GameScreen Current { get; private set; } = GameScreen.Loading;

        public override void Initialize()
        {
            base.Initialize();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public override void Dispose()
        {
            base.Dispose();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnTransitionStarted()
            => Set(GameScreen.Loading);

        private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single)
                Set(scene.name.ToGameScreen());
        }

        private void Set(GameScreen screen)
        {
            if (Current == screen)
                return;

            Current = screen;
            Changed?.Invoke(screen);
        }
    }
}
