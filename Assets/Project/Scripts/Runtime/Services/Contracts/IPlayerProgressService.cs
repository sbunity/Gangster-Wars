using SBabchuk.Runtime.Progress;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IPlayerProgressService
    {
        int Coins { get; }

        int CurrentLevelId { get; }

        int CurrentChapterId { get; }

        int SelectedWeaponId { get; }

        int SelectedGrenadeId { get; }

        int SelectedDefenceId { get; }

        void AddCoins(int value, CoinTransaction transaction);
        bool CanBuy(int price);
        bool TryGetNextWeaponUpgradePrice(int id, out int price);
        bool TryGetNextDefenceUpgradePrice(int id, out int price);
        bool TryGetNextPersonageUpgradePrice(int id, out int price);
        void SetCurrentLevel(int id);
        void CompleteCurrentLevel(float barricadeHealthPercent);
        WeaponShortInfo GetWeaponShortInfo(int id);
        GrenadeShortInfo GetGrenadeShortInfo(int id);
        DefenceShortInfo GetDefenceShortInfo(int id);
        PersonageShortInfo GetPersonageShortInfo(int id);
        LevelShortInfo GetLevelShortInfo(int id);
        ChapterShortInfo GetChapterShortInfo(int id);
        void SetWeaponAmmo(WeaponsName weapon, int value);
        void BuyWeapon(int id);
        void UnlockWeapon(int id);
        void BuyWeaponMagazine(int id, bool isFree = false);
        void BuyWeaponUpgrade(int id);
        void BuyGrenade(int id, bool isFree = false);
        bool CanUseGrenade(int id);
        bool UseGrenade(int id);
        void BuyDefence(int id);
        void UnlockDefence(int id);
        void SelectDefence(int id);
        void BuyDefenceUpgrade(int id);
        void BuyPersonage(int id);
        void UnlockPersonage(int id);
        void BuyPersonageUpgrade(int id);
    }
}
