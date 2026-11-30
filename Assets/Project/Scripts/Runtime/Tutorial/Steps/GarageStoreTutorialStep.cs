using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Tutorial.Steps
{
    public sealed class GarageStoreTutorialStep : TapToTransitionTutorialStep
    {
        public GarageStoreTutorialStep(
            SignalBus signalBus,
            ITutorialProgressService tutorialProgress,
            ITutorialTargetRegistry targets,
            ITutorialView view,
            IAssetProvider assetProvider)
            : base(signalBus, tutorialProgress, targets, view, assetProvider)
        {
        }

        public override TutorialStepId Id => TutorialStepId.GarageStore;
        protected override TutorialTargetKey Target => TutorialTargetId.Garage;
        protected override string Caption => Config.GarageStoreCaption;
        protected override Scene Destination => Scene.GarageScene;

        protected override bool IsActive
            => TutorialProgress.IsLevelCompleted(Config.StoreTourLevelId) && !TutorialProgress.IsCompleted(TutorialStepId.StoreTour);
    }
}
