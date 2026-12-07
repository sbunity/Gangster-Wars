using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Tutorial.Steps
{
    public abstract class TapToTransitionTutorialStep : ITutorialStep
    {
        private readonly ITutorialTargetRegistry _targets;
        private readonly ITutorialView _view;

        protected TapToTransitionTutorialStep(
            SignalBus signalBus,
            ITutorialProgressService tutorialProgress,
            ITutorialTargetRegistry targets,
            ITutorialView view,
            IAssetProvider assetProvider)
        {
            SignalBus = signalBus;
            TutorialProgress = tutorialProgress;
            _targets = targets;
            _view = view;
            Config = assetProvider.TutorialConfig;
        }

        public abstract TutorialStepId Id { get; }
        public TutorialStepScope Scope => TutorialStepScope.Scene;

        protected SignalBus SignalBus { get; }
        protected ITutorialProgressService TutorialProgress { get; }
        protected TutorialConfig Config { get; }
        protected abstract TutorialTargetKey Target { get; }
        protected abstract string Caption { get; }
        protected abstract Scene Destination { get; }
        protected virtual float HintDelay => 0f;
        protected virtual bool IsActive => IsLeadingToGrenadeLevel;

        protected bool IsLeadingToGrenadeLevel
            => TutorialProgress.IsTutorialLevelCompleted && !TutorialProgress.IsLevelCompleted(Config.GrenadeLevelId);

        public virtual UniTask WaitForTriggerAsync(CancellationToken cancellationToken)
            => IsActive ? UniTask.CompletedTask : UniTask.Never(cancellationToken);

        public async UniTask<bool> RunAsync(CancellationToken cancellationToken)
        {
            using var hintLifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            try
            {
                var transition = SignalBus.WaitAsync<SceneTransitionStartedSignal>(cancellationToken, signal => signal.Is(Destination));
                ShowHintAsync(hintLifetime.Token).Forget();
                await transition;
            }
            finally
            {
                hintLifetime.Cancel();
                _view.Hide();
            }

            return true;
        }

        public void Dispose()
        {
        }

        protected virtual UniTask ShowIntroAsync(ITutorialTargetRegistry targets, ITutorialView view, CancellationToken cancellationToken)
            => UniTask.CompletedTask;

        private async UniTaskVoid ShowHintAsync(CancellationToken cancellationToken)
        {
            if (HintDelay > 0f)
                await UniTask.Delay(TimeSpan.FromSeconds(HintDelay), true, cancellationToken: cancellationToken);

            await ShowIntroAsync(_targets, _view, cancellationToken);
            var target = await _targets.WaitForAsync(Target, cancellationToken);
            _view.Show(new TutorialHint(target, Caption, TutorialGesture.Tap, TutorialInputMode.TargetOnly, true));
        }
    }
}
