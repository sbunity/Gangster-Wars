using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Services
{
    public sealed class SceneTransitionService : ISceneTransitionService
    {
        private const int MaxSettleFrames = 30;

        private const float SmoothFrameSeconds = 1f / 30f;

        private readonly ISceneLoaderService _sceneLoaderService;
        private readonly ILoadingScreen _loadingScreen;
        private readonly SceneTransitionSettings _settings;
        private readonly SignalBus _signalBus;

        private UniTaskCompletionSource _sceneReveal;

        public SceneTransitionService(ISceneLoaderService sceneLoaderService, ILoadingScreen loadingScreen, SceneTransitionSettings settings, SignalBus signalBus)
        {
            _sceneLoaderService = sceneLoaderService;
            _loadingScreen = loadingScreen;
            _settings = settings;
            _signalBus = signalBus;
        }

        public UniTask TransitionToAsync(SBabchuk.Runtime.Scene scene)
            => TransitionToAsync(scene.ToString());

        public async UniTask TransitionToAsync(string sceneName)
        {
            var startTime = Time.realtimeSinceStartup;
            _signalBus.Fire(new SceneTransitionStartedSignal(sceneName));
            var sceneReveal = _sceneReveal = new UniTaskCompletionSource();

            try
            {
                await ShowLoadingScreenAsync();
                await _sceneLoaderService.LoadAsync(sceneName);
                Time.timeScale = 1f;
                await WaitForSceneToSettleAsync();
                await _loadingScreen.Progress.CompleteAsync();
            }
            finally
            {
                if (_sceneReveal == sceneReveal)
                    _sceneReveal = null;

                sceneReveal.TrySetResult();
            }

            await _loadingScreen.HideAsync();
            _signalBus.Fire(new SceneTransitionCompletedSignal(sceneName, Time.realtimeSinceStartup - startTime));
        }

        public UniTask WaitForSceneRevealAsync(CancellationToken cancellationToken)
            => _sceneReveal == null
                ? UniTask.CompletedTask
                : _sceneReveal.Task.AttachExternalCancellation(cancellationToken);

        private UniTask ShowLoadingScreenAsync()
        {
            if (_loadingScreen.IsVisible)
                return UniTask.CompletedTask;

            _loadingScreen.Progress.Begin(_settings.ExpectedLoadDuration);
            return _loadingScreen.ShowAsync();
        }

        private static async UniTask WaitForSceneToSettleAsync()
        {
            for (var frame = 0; frame < MaxSettleFrames; frame++)
            {
                await UniTask.Yield(PlayerLoopTiming.Update);

                if (Time.unscaledDeltaTime <= SmoothFrameSeconds)
                    break;
            }
        }
    }
}
