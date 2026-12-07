using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Tutorial.Steps
{
    public sealed class CityTutorialStep : TapToTransitionTutorialStep
    {
        public CityTutorialStep(
            SignalBus signalBus,
            ITutorialProgressService tutorialProgress,
            ITutorialTargetRegistry targets,
            ITutorialView view,
            IAssetProvider assetProvider)
            : base(signalBus, tutorialProgress, targets, view, assetProvider)
        {
        }

        public override TutorialStepId Id => TutorialStepId.City;
        protected override TutorialTargetKey Target => TutorialTargetId.Downtown;
        protected override string Caption => Config.DowntownCaption;
        protected override Scene Destination => Scene.LevelSelect;
        protected override bool IsActive => IsLeadingToGrenadeLevel && TutorialProgress.IsCompleted(TutorialStepId.Play);

        protected override async UniTask ShowIntroAsync(ITutorialTargetRegistry targets, ITutorialView view, CancellationToken cancellationToken)
        {
            var districts = await targets.WaitForAsync(TutorialTargetId.Districts, cancellationToken);
            view.Show(new TutorialHint(districts, Config.DistrictsCaption, TutorialGesture.None, TutorialInputMode.TapToContinue, true));
            await UniTask.Delay(TimeSpan.FromSeconds(Config.DistrictsMinDuration), true, cancellationToken: cancellationToken);
            await view.WaitForTapAsync(cancellationToken);
        }
    }
}
