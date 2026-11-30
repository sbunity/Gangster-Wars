using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;
using Zenject;

namespace SBabchuk.Runtime.Tutorial.Steps
{
    public sealed class GarageUpgradesTutorialStep : TapToTransitionTutorialStep
    {
        public GarageUpgradesTutorialStep(
            SignalBus signalBus,
            ITutorialProgressService tutorialProgress,
            ITutorialTargetRegistry targets,
            ITutorialView view,
            IAssetProvider assetProvider)
            : base(signalBus, tutorialProgress, targets, view, assetProvider)
        {
        }

        public override TutorialStepId Id => TutorialStepId.GarageUpgrades;
        protected override TutorialTargetKey Target => TutorialTargetId.Garage;
        protected override string Caption => Config.GarageUpgradesCaption;
        protected override Scene Destination => Scene.GarageScene;
        protected override bool IsActive => IsLeadingToGrenadeLevel && !TutorialProgress.IsCompleted(TutorialStepId.Play);
    }
}
