using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Tutorial.Steps
{
    public sealed class WinBackToMenuTutorialStep : TapToTransitionTutorialStep
    {
        public WinBackToMenuTutorialStep(
            SignalBus signalBus,
            ITutorialProgressService tutorialProgress,
            ITutorialTargetRegistry targets,
            ITutorialView view,
            IAssetProvider assetProvider)
            : base(signalBus, tutorialProgress, targets, view, assetProvider)
        {
        }

        public override TutorialStepId Id => TutorialStepId.WinBackToMenu;
        protected override TutorialTargetKey Target => TutorialTargetId.BackToMenuButton;
        protected override string Caption => Config.WinBackToMenuCaption;
        protected override Scene Destination => Scene.MainScene;
        protected override float HintDelay => Config.StarsHintDuration;

        public override UniTask WaitForTriggerAsync(CancellationToken cancellationToken)
            => SignalBus.WaitAsync<GameFinishedSignal>(cancellationToken, signal => signal.Panel == Panels.Win && IsActive);
    }
}
