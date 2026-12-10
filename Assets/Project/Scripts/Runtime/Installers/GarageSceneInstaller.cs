using SBabchuk.Runtime.Gameplay.Cameras;
using SBabchuk.Runtime.Services;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Tutorial.Steps;
using SBabchuk.Runtime.UI.Intro;
using SBabchuk.Runtime.UI.Tutorial;
using SBabchuk.Runtime.UI.WeaponStore;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class GarageSceneInstaller : MonoInstaller
    {
        [SerializeField] private TutorialOverlayView _tutorialView;
        [SerializeField] private StoreTabsView _storeTabs;
        [SerializeField] private UIIntroView _uiIntro;
        [SerializeField] private CameraBounds _cameraBounds;

        public override void InstallBindings()
        {
            Container.Bind<ICameraBounds>().FromInstance(_cameraBounds).AsSingle();
            Container.Bind<IStoreTabs>().FromInstance(_storeTabs).AsSingle();
            Container.Bind<IRewardedCoinsService>().To<RewardedCoinsService>().AsSingle();
            SceneIntroInstaller.Install(Container, _uiIntro);

            TutorialInstaller.Install(Container, _tutorialView, new[]
            {
                typeof(UpgradeWeaponTutorialStep),
                typeof(PlayTutorialStep),
                typeof(StoreTourTutorialStep),
            });
        }
    }
}
