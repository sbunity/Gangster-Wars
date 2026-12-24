using System.Collections.Generic;
using System.Linq;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Services.Models;

namespace SBabchuk.Runtime.Services
{
    public sealed class PlayerStatisticsService : IPlayerStatisticsService
    {
        private readonly IPlayerProgressRepository _repository;
        private readonly IPlayerProgressService _progressService;
        private readonly IStoreItemPurchaseService _purchaseService;

        public PlayerStatisticsService(
            IPlayerProgressRepository repository,
            IPlayerProgressService progressService,
            IStoreItemPurchaseService purchaseService)
        {
            _repository = repository;
            _progressService = progressService;
            _purchaseService = purchaseService;
        }

        private PlayerProgress Progress => _repository.Progress;
        private IEnumerable<LevelShortInfo> CompletedLevels => Progress.Levels.Where(level => level.IsCompleted == mySwitch.On);

        public int LevelsCompleted => CompletedLevels.Count();
        public int MaxLevel => CompletedLevels.Select(level => level.Id + 1).DefaultIfEmpty(0).Max();
        public int StarsTotal => Progress.Levels.Sum(level => level.Stars);
        public int WeaponsOwned => Progress.Weapons.Count(weapon => weapon.IsBuy == mySwitch.On);
        public int GangstersOwned => Progress.Personages.Count(personage => IsGangster(personage.Id) && personage.IsBuy == mySwitch.On);
        public int GrenadesCount => Progress.Grenades.Sum(grenade => grenade.Count);

        public int GetChapterStars(int chapterId)
            => Progress.Levels.Where(level => level.ChapterId == chapterId).Sum(level => level.Stars);

        public bool IsOwned(StoreItem item)
            => item.Type switch
            {
                StoreItemType.Weapon => Progress.GetWeaponShortInfo(item.Id)?.IsBuy == mySwitch.On,
                StoreItemType.Defence => Progress.GetDefenceShortInfo(item.Id)?.IsBuy == mySwitch.On,
                StoreItemType.Personage => Progress.GetPersonageShortInfo(item.Id)?.IsBuy == mySwitch.On,
                StoreItemType.CarSkin => Progress.HasCarSkin(item.Id),
                _ => false
            };

        public int GetUpgradeLevel(StoreItem item)
            => item.Type switch
            {
                StoreItemType.Weapon => Progress.GetWeaponShortInfo(item.Id)?.UpgradeId + 1 ?? 0,
                StoreItemType.Defence => Progress.GetDefenceShortInfo(item.Id)?.UpgradeId + 1 ?? 0,
                StoreItemType.Personage => Progress.GetPersonageShortInfo(item.Id)?.UpgradeId + 1 ?? 0,
                _ => 0
            };

        public int CountAffordableItems()
            => GetUpgradableItems().Count(IsAffordable);

        private IEnumerable<StoreItem> GetUpgradableItems()
            => Progress.Weapons.Select(weapon => StoreItem.Weapon(weapon.Id))
                .Concat(Progress.Defences.Select(defence => StoreItem.Defence(defence.Id)))
                .Concat(Progress.Personages.Where(personage => IsGangster(personage.Id)).Select(personage => StoreItem.Personage(personage.Id)));

        private bool IsAffordable(StoreItem item)
        {
            if (IsOwned(item))
                return TryGetUpgradePrice(item, out var upgradePrice) && _progressService.CanBuy(upgradePrice);

            var price = _purchaseService.GetPrice(item);
            return !price.IsRealMoney && price.CanBuy;
        }

        private bool TryGetUpgradePrice(StoreItem item, out int price)
        {
            price = 0;
            return item.Type switch
            {
                StoreItemType.Weapon => _progressService.TryGetNextWeaponUpgradePrice(item.Id, out price),
                StoreItemType.Defence => _progressService.TryGetNextDefenceUpgradePrice(item.Id, out price),
                StoreItemType.Personage => _progressService.TryGetNextPersonageUpgradePrice(item.Id, out price),
                _ => false
            };
        }

        private static bool IsGangster(int id)
            => id is (int)PersonagesName.Sniper or (int)PersonagesName.Bomber;
    }
}
