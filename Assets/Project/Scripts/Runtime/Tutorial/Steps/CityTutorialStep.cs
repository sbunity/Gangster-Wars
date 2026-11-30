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
        protected override TutorialTargetKey Target => TutorialTargetId.City;
        protected override string Caption => Config.CityCaption;
        protected override Scene Destination => Scene.LevelSelect;
        protected override bool IsActive => IsLeadingToGrenadeLevel && TutorialProgress.IsCompleted(TutorialStepId.Play);
    }
}
