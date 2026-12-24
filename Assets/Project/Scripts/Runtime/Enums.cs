using SBabchuk.Runtime.Databases.BombStore;
using SBabchuk.Runtime.Databases.MainPlayers;
using SBabchuk.Runtime.Databases.WeaponStore;
namespace SBabchuk.Runtime
{
    public enum WeaponsName
    {
        None = -1,
        Weapon_1 = 0,
        Weapon_2 = 1,
        Weapon_3 = 2,
        Weapon_4 = 3,
        Weapon_5 = 4,
    }

    public enum GrenadesName
    {
        None = -1,
        Grenade_1 = 0,
        Grenade_2 = 1,
        Grenade_3 = 2,
        Grenade_4 = 3,
    }

    // Detonation policy of a grenade. Drives whether it arms a delay timer, detonates on
    // enemy contact, or both. Contact-only grenades act as proximity mines.
    public enum GrenadeTriggerType
    {
        Timed = 0,           // only the delay timer (default)
        TimedAndContact = 1, // delay timer and detonation on enemy contact
        Contact = 2,         // no timer, detonates only on enemy contact (mine)
    }

    public enum CollisionsName
    {
        None = -1,
        Collision_1 = 0,
        Collision_2 = 1,
        Collision_3 = 2,
        Collision_4 = 3,
        Collision_5 = 4,
        Collision_6 = 5,
        Collision_7 = 6,
    }

    public enum PersonagesName
    {
        None = -1,
        Sniper = 0,
        Bomber = 1,
        Leader = 2,
    }

    public enum DefencesName
    {
        None = -1,
        Defence_1 = 0,
        Defence_2 = 1,
        Defence_3 = 2,
        Defence_4 = 3,
    }

    public enum CarSkinsName
    {
        None = -1,
        Black = 0,
        Red = 1,
    }

    public enum ShortInfoName
    {
        None = -1,
        Weapon = 0,
        Grenade = 1,
        Defence = 2,
        Shop = 3,
        Personage = 4
    }

    public enum EnemiesName
    {
        None = -1,
        Enemy_1 = 0,
        Enemy_2 = 1,
        Enemy_3 = 2,
        Enemy_4 = 3,
        Enemy_5 = 4,
        Enemy_6 = 5,
        Enemy_7 = 6,
        Enemy_8 = 7,
        Enemy_9 = 8,
        Enemy_10 = 9,
        Enemy_11 = 10,
        Enemy_12 = 11,
        Enemy_13 = 12,
        Enemy_14 = 13,
        Enemy_15 = 14,
        Enemy_16 = 15,
        Enemy_17 = 16,
    }

    public enum BulletsName
    {
        None = -1,
        Bullet_1 = 0,
        Bullet_2 = 1,
        Bullet_3 = 2,
        Bullet_4 = 3,
        Bullet_5 = 4,
        Bullet_6 = 5,
        Bullet_7 = 6,
        Bullet_8 = 7,
        Bullet_9 = 8,
        Bullet_10 = 9,
    }

    public enum NamesPool
    {
        None = 0,
        Levels,
        Enemies,
        Bullets,
        Grenades,
        Collisions,
        Bonuses,
    }

    public enum mySwitch
    {
        On = 0,
        Off = 1
    }

    public enum AnimationsName
    {
        Idle,
        Walk,
        Attack,
        Death,
        Reload,
        Shoot,
        Shoot_prev,
        Throwing
    }

    public enum Upgrades
    {
        Upgrade_0 = 0,
        Upgrade_1 = 1,
        Upgrade_2 = 2,
        Upgrade_3 = 3,
        Upgrade_4 = 4,
        Upgrade_5 = 5,
        Upgrade_6 = 6
    }

    public enum Scene
    {
        GarageScene = 0,
        LevelSelect = 1,
        GameScene = 2,
        MainScene = 3,
    }

    public enum Panels
    {
        None = 0,
        Win = 1,
        Lose = 2,
    }

    public enum LevelsName
    {
        None = -1,
        Level_1 = 0,
        Level_2 = 1,
        Level_3 = 2,
        Level_4 = 3,
        Level_5 = 4,
        Level_6 = 5,
        Level_7 = 6,
        Level_8 = 7,
        Level_9 = 8,
        Level_10 = 9,
    }

    public enum TutorialStepId
    {
        Shoot = 0,
        Reload = 1,
        Barricade = 2,
        NewEnemy = 3,
        NextWave = 4,
        Stars = 5,
        UpgradeWeapon = 6,
        Play = 7,
        SelectLevel = 8,
        Grenade = 9,
        Bonus = 10,
        SwitchWeapon = 11,
        StoreTour = 12,
        WinBackToMenu = 13,
        GarageUpgrades = 14,
        City = 15,
        GarageStore = 16,
    }

    public enum TutorialStepScope
    {
        Battle = 0,
        Scene = 1,
    }

    public enum TutorialTargetId
    {
        None = -1,
        Magazine = 0,
        BarricadeHealth = 1,
        NextWaveButton = 2,
        NewEnemyIcon = 3,
        WinStars = 4,
        WeaponSlot = 5,
        GrenadeSlot = 6,
        WeaponUpgradeButton = 7,
        BackToMenuButton = 8,
        LevelButton = 9,
        Store = 10,
        Showroom = 11,
        StoreTabButton = 12,
        Garage = 13,
        Downtown = 14,
        Districts = 15,
    }

    public enum TutorialGesture
    {
        None = 0,
        Tap = 1,
        HoldAndDrag = 2,
        Point = 3,
    }

    public enum TutorialInputMode
    {
        PassThrough = 0,
        TargetOnly = 1,
        TapToContinue = 2,
    }

    public enum StoreTab
    {
        None = -1,
        Weapons = 0,
        Grenades = 1,
        Barricades = 2,
        Coins = 3,
    }

    public enum LevelEntryPoint
    {
        FirstLaunch = 0,
        LevelSelect = 1,
        NextLevel = 2,
        Restart = 3,
    }

    public enum LevelResultAction
    {
        Menu = 0,
        NextLevel = 1,
        Restart = 2,
    }

    public enum CoinTransaction
    {
        None = 0,
        LevelWin = 1,
        RewardedAd = 2,
        IAP = 3,
        Weapon = 4,
        WeaponUpgrade = 5,
        Ammo = 6,
        Grenade = 7,
        Barricade = 8,
        BarricadeUpgrade = 9,
        Gangster = 10,
        GangsterUpgrade = 11,
        Skin = 12,
        LevelLose = 13,
    }

    public enum ConsumableType
    {
        Ammo = 0,
        Grenade = 1,
    }

    public enum CarSkinUnlockSource
    {
        Coins = 0,
        IAP = 1,
    }

    public enum GameSetting
    {
        Music = 0,
        Sound = 1,
        Vibration = 2,
    }

    public enum ConsentType
    {
        ATT = 0,
        UMP = 1,
    }

    public enum ConsentAnswer
    {
        Granted = 0,
        Denied = 1,
        Restricted = 2,
    }

    public enum GameScreen
    {
        Loading = 0,
        Hub = 1,
        Garage = 2,
        LevelSelect = 3,
        Battle = 4,
    }
}
