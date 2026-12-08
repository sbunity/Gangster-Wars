using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.UI.LevelSelect;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Factories
{
    public sealed class ChapterScrollViewFactory : IChapterScrollViewFactory
    {
        private readonly IInstantiator _instantiator;
        private readonly IAssetProvider _assetProvider;

        public ChapterScrollViewFactory(IInstantiator instantiator, IAssetProvider assetProvider)
        {
            _instantiator = instantiator;
            _assetProvider = assetProvider;
        }

        public LevelChapterCarouselController Create(DistrictConfig district, Transform parent)
        {
            var prefab = _assetProvider.Load(district.ChapterScrollView);
            if (prefab == null)
                throw new MissingReferenceException($"District {district.Id} has no chapter scroll view prefab at Resources path '{district.ChapterScrollView.Path}'.");

            return _instantiator.InstantiatePrefabForComponent<LevelChapterCarouselController>(prefab, parent);
        }
    }
}
