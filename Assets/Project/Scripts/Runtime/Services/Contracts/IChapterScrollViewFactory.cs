using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.UI.LevelSelect;
using UnityEngine;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IChapterScrollViewFactory
    {
        LevelChapterCarouselController Create(DistrictConfig district, Transform parent);
    }
}
