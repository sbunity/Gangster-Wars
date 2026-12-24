using SBabchuk.Runtime.Services.Models;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IPlayerStatisticsService
    {
        int LevelsCompleted { get; }
        int MaxLevel { get; }
        int StarsTotal { get; }
        int WeaponsOwned { get; }
        int GangstersOwned { get; }
        int GrenadesCount { get; }

        int GetChapterStars(int chapterId);
        bool IsOwned(StoreItem item);
        int GetUpgradeLevel(StoreItem item);
        int CountAffordableItems();
    }
}
