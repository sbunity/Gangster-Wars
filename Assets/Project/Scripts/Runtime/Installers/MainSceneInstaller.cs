using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Gameplay.Cameras;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Tutorial.Steps;
using SBabchuk.Runtime.UI.Intro;
using SBabchuk.Runtime.UI.Tutorial;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class MainSceneInstaller : MonoInstaller
    {
        [SerializeField] private TutorialOverlayView _tutorialView;
        [SerializeField] private UIIntroView _uiIntro;
        [SerializeField] private DistrictDatabase _districts;
        [SerializeField] private CameraBounds _cameraBounds;

        public override void InstallBindings()
        {
            Container.Bind<ICameraBounds>().FromInstance(_cameraBounds).AsSingle();
            SceneIntroInstaller.Install(Container, _uiIntro);
            DistrictsInstaller.Install(Container, _districts);

            TutorialInstaller.Install(Container, _tutorialView, new[]
            {
                typeof(GarageUpgradesTutorialStep),
                typeof(CityTutorialStep),
                typeof(GarageStoreTutorialStep),
            });
        }
    }
}
