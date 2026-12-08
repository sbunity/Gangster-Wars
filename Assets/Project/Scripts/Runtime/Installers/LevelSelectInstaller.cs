using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Factories;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Tutorial.Steps;
using SBabchuk.Runtime.UI.Intro;
using SBabchuk.Runtime.UI.Tutorial;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Installers
{
    public sealed class LevelSelectInstaller : MonoInstaller
    {
        private const int ChapterScrollViewIntroIndex = 0;

        [SerializeField] private TutorialOverlayView _tutorialView;
        [SerializeField] private UIIntroView _uiIntro;
        [SerializeField] private DistrictDatabase _districts;
        [SerializeField] private RectTransform _chapterScrollViewRoot;

        public override void InstallBindings()
        {
            SceneIntroInstaller.Install(Container, _uiIntro);
            DistrictsInstaller.Install(Container, _districts);
            BindSelectedDistrict();

            TutorialInstaller.Install(Container, _tutorialView, new[]
            {
                typeof(SelectLevelTutorialStep),
            });
        }

        private void BindSelectedDistrict()
        {
            Container.Bind<DistrictConfig>().FromMethod(GetSelectedDistrict).AsSingle();
            Container.Bind<IChapterScrollViewFactory>().To<ChapterScrollViewFactory>().AsSingle();
            Container.Bind<IChapterPager>().FromMethod(CreateChapterScrollView).AsSingle().NonLazy();
        }

        private DistrictConfig GetSelectedDistrict(InjectContext context)
        {
            var container = context.Container;
            var id = container.Resolve<IDistrictNavigationService>().SelectedDistrict;
            var districts = container.Resolve<DistrictDatabase>();
            var district = districts.GetDistrict(id);
            if (district == null)
                throw new MissingReferenceException($"District {id} is not in {districts.name}.");

            return district;
        }

        private IChapterPager CreateChapterScrollView(InjectContext context)
        {
            var container = context.Container;
            var scrollView = container.Resolve<IChapterScrollViewFactory>()
                .Create(container.Resolve<DistrictConfig>(), _chapterScrollViewRoot);

            _uiIntro.Insert(ChapterScrollViewIntroIndex, scrollView.IntroAnimation);
            return scrollView;
        }
    }
}
