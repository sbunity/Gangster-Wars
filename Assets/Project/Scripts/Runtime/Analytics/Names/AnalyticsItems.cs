using SBabchuk.Runtime.Services.Models;

namespace SBabchuk.Runtime.Analytics
{
    public static class AnalyticsItems
    {
        public const string Weapon = "weapon";
        public const string Grenade = "grenade";
        public const string Barricade = "barricade";
        public const string Gangster = "gangster";
        public const string Skin = "skin";
        public const string None = "none";

        public static string GetWeapon(int id)
            => ((WeaponsName)id).ToAnalyticsValue();

        public static string GetGrenade(int id)
            => ((GrenadesName)id).ToAnalyticsValue();

        public static string GetBarricade(int id)
            => $"{Barricade}_{id + 1}";

        public static string GetGangster(int id)
            => ((PersonagesName)id).ToAnalyticsValue();

        public static string GetSkin(int id)
            => ((CarSkinsName)id).ToAnalyticsValue();

        public static string GetItem(StoreItem item)
            => item.Type switch
            {
                StoreItemType.Weapon => GetWeapon(item.Id),
                StoreItemType.Defence => GetBarricade(item.Id),
                StoreItemType.Personage => GetGangster(item.Id),
                StoreItemType.CarSkin => GetSkin(item.Id),
                _ => None
            };

        public static string GetItemType(StoreItemType type)
            => type switch
            {
                StoreItemType.Weapon => Weapon,
                StoreItemType.Defence => Barricade,
                StoreItemType.Personage => Gangster,
                StoreItemType.CarSkin => Skin,
                _ => None
            };
    }
}
