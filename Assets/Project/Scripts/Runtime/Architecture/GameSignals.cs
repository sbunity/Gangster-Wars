using UnityEngine;
using SBabchuk.Runtime.Databases.WeaponStore;
using SBabchuk.Runtime.Gameplay.Bonuses;
using SBabchuk.Runtime.Gameplay.Enemies;
using SBabchuk.Runtime.UI;
using SBabchuk.Runtime.Advertisement;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Models;
using SBabchuk.Runtime.UI.WeaponStore.Info;

namespace SBabchuk.Runtime.Architecture
{
    public readonly struct EnemyDiedSignal
    {
        public EnemyDiedSignal(EnemyControllerBase enemy)
        {
            Enemy = enemy;
        }

        public EnemyControllerBase Enemy { get; }
    }

    public readonly struct EnemySpawnedSignal
    {
        public EnemySpawnedSignal(EnemyControllerBase enemy)
        {
            Enemy = enemy;
        }

        public EnemyControllerBase Enemy { get; }
    }

    public readonly struct WaveClearedSignal
    {
        public WaveClearedSignal(int waveIndex)
        {
            WaveIndex = waveIndex;
        }

        public int WaveIndex { get; }
    }

    public readonly struct NewEnemyDiscoveredSignal
    {
        public NewEnemyDiscoveredSignal(int enemyId, string enemyName, Sprite icon)
        {
            EnemyId = enemyId;
            EnemyName = enemyName;
            Icon = icon;
        }

        public int EnemyId { get; }
        public string EnemyName { get; }
        public Sprite Icon { get; }
    }

    public readonly struct NewEnemyNotificationSelectedSignal
    {
        public NewEnemyNotificationSelectedSignal(int enemyId)
        {
            EnemyId = enemyId;
        }

        public int EnemyId { get; }
    }

    public readonly struct EnemyInfoClosedSignal
    {
        public EnemyInfoClosedSignal(int enemyId)
        {
            EnemyId = enemyId;
        }

        public int EnemyId { get; }
    }

    public readonly struct BonusSpawnedSignal
    {
        public BonusSpawnedSignal(BonusController bonus)
        {
            Bonus = bonus;
        }

        public BonusController Bonus { get; }
    }

    public readonly struct BonusPoppedSignal
    {
        public BonusPoppedSignal(BonusController bonus)
        {
            Bonus = bonus;
        }

        public BonusController Bonus { get; }
    }

    public readonly struct GameFinishedSignal
    {
        public GameFinishedSignal(Panels panel, bool isSurrender = false)
        {
            Panel = panel;
            IsSurrender = isSurrender;
        }

        public Panels Panel { get; }
        public bool IsSurrender { get; }
    }

    public readonly struct CoinsChangedSignal
    {
        public CoinsChangedSignal(int coins, int delta = 0, CoinTransaction transaction = CoinTransaction.None)
        {
            Coins = coins;
            Delta = delta;
            Transaction = transaction;
        }

        public int Coins { get; }
        public int Delta { get; }
        public CoinTransaction Transaction { get; }
    }

    public readonly struct CoinFlightRequestedSignal
    {
        public CoinFlightRequestedSignal(Vector3 worldOrigin, int amount)
        {
            WorldOrigin = worldOrigin;
            Amount = amount;
        }

        public Vector3 WorldOrigin { get; }
        public int Amount { get; }
    }

    public readonly struct CoinFlightFromScreenRequestedSignal
    {
        public CoinFlightFromScreenRequestedSignal(Vector2 screenOrigin, int amount)
        {
            ScreenOrigin = screenOrigin;
            Amount = amount;
        }

        public Vector2 ScreenOrigin { get; }
        public int Amount { get; }
    }

    public readonly struct ProgressUpgradedSignal
    {
    }

    public readonly struct IAPInitializedSignal
    {
    }

    public readonly struct AdsRemovedSignal
    {
    }

    public readonly struct CarSkinChangedSignal
    {
        public CarSkinChangedSignal(int skinId)
        {
            SkinId = skinId;
        }

        public int SkinId { get; }
    }

    public readonly struct WeaponAmmoChangedSignal
    {
        public WeaponAmmoChangedSignal(WeaponsName weapon, int count)
        {
            Weapon = weapon;
            Count = count;
        }

        public WeaponsName Weapon { get; }
        public int Count { get; }
    }

    public readonly struct LeaderMagazineInitializedSignal
    {
        public LeaderMagazineInitializedSignal(int capacity)
        {
            Capacity = capacity;
        }

        public int Capacity { get; }
    }

    public readonly struct LeaderPatronsChangedSignal
    {
        public LeaderPatronsChangedSignal(int count)
        {
            Count = count;
        }

        public int Count { get; }
    }

    public readonly struct WaveCountdownStartedSignal
    {
        public WaveCountdownStartedSignal(float duration)
        {
            Duration = duration;
        }

        public float Duration { get; }
    }

    public readonly struct WaveCountdownSkippedSignal
    {
    }

    public readonly struct WaveCountdownHeldSignal
    {
    }

    public readonly struct WaveCountdownReleasedSignal
    {
    }

    public readonly struct BarricadeHealthChangedSignal
    {
        public BarricadeHealthChangedSignal(float normalizedHealth)
        {
            NormalizedHealth = normalizedHealth;
        }

        public float NormalizedHealth { get; }
    }

    public readonly struct BarricadeDamagedSignal
    {
        public BarricadeDamagedSignal(int damage)
        {
            Damage = damage;
        }

        public int Damage { get; }
    }

    public readonly struct GrenadeThrownSignal
    {
        public GrenadeThrownSignal(GrenadesName grenade)
        {
            Grenade = grenade;
        }

        public GrenadesName Grenade { get; }
    }

    public readonly struct GrenadeDamageSignal
    {
        public GrenadeDamageSignal(Vector3 position, int damage, float radius)
        {
            Position = position;
            Damage = damage;
            Radius = radius;
        }

        public Vector3 Position { get; }
        public int Damage { get; }
        public float Radius { get; }
    }

    public readonly struct SceneTransitionStartedSignal
    {
        public SceneTransitionStartedSignal(string sceneName)
        {
            SceneName = sceneName;
        }

        public string SceneName { get; }

        public bool Is(Scene scene)
            => SceneName == scene.ToString();
    }

    public readonly struct AudioSettingsChangedSignal
    {
    }

    public readonly struct UIPanelReplaceSignal
    {
        public UIPanelReplaceSignal(UIPanelController panel)
        {
            Panel = panel;
        }

        public UIPanelController Panel { get; }
    }

    public readonly struct SafeAreaChangedSignal
    {
        public SafeAreaChangedSignal(Rect normalizedArea)
        {
            NormalizedArea = normalizedArea;
        }

        public Rect NormalizedArea { get; }
    }

    public readonly struct ScreenResolutionChangedSignal
    {
        public ScreenResolutionChangedSignal(Vector2Int resolution)
        {
            Resolution = resolution;
        }

        public Vector2Int Resolution { get; }
    }

    public readonly struct LevelRequestedSignal
    {
        public LevelRequestedSignal(LevelEntryPoint entryPoint)
        {
            EntryPoint = entryPoint;
        }

        public LevelEntryPoint EntryPoint { get; }
    }

    public readonly struct LevelStartedSignal
    {
        public LevelStartedSignal(int levelId)
        {
            LevelId = levelId;
        }

        public int LevelId { get; }
    }

    public readonly struct LevelCompletedSignal
    {
        public LevelCompletedSignal(int levelId, int stars, bool isFirstCompletion)
        {
            LevelId = levelId;
            Stars = stars;
            IsFirstCompletion = isFirstCompletion;
        }

        public int LevelId { get; }
        public int Stars { get; }
        public bool IsFirstCompletion { get; }
    }

    public readonly struct LevelResultActionSelectedSignal
    {
        public LevelResultActionSelectedSignal(LevelResultAction action)
        {
            Action = action;
        }

        public LevelResultAction Action { get; }
    }

    public readonly struct LevelCoinsEarnedSignal
    {
        public LevelCoinsEarnedSignal(int amount)
        {
            Amount = amount;
        }

        public int Amount { get; }
    }

    public readonly struct DistrictUnlockedSignal
    {
        public DistrictUnlockedSignal(DistrictId district)
        {
            District = district;
        }

        public DistrictId District { get; }
    }

    public readonly struct LockedLevelSelectedSignal
    {
        public LockedLevelSelectedSignal(int levelId)
        {
            LevelId = levelId;
        }

        public int LevelId { get; }
    }

    public readonly struct LockedDistrictSelectedSignal
    {
        public LockedDistrictSelectedSignal(DistrictId district)
        {
            District = district;
        }

        public DistrictId District { get; }
    }

    public readonly struct WaveStartedSignal
    {
        public WaveStartedSignal(int waveIndex)
        {
            WaveIndex = waveIndex;
        }

        public int WaveIndex { get; }
    }

    public readonly struct NextWaveCalledSignal
    {
        public NextWaveCalledSignal(int reward)
        {
            Reward = reward;
        }

        public int Reward { get; }
    }

    public readonly struct WeaponFiredSignal
    {
        public WeaponFiredSignal(WeaponsName weapon)
        {
            Weapon = weapon;
        }

        public WeaponsName Weapon { get; }
    }

    public readonly struct WeaponAmmoDepletedSignal
    {
        public WeaponAmmoDepletedSignal(WeaponsName weapon)
        {
            Weapon = weapon;
        }

        public WeaponsName Weapon { get; }
    }

    public readonly struct TutorialStepStartedSignal
    {
        public TutorialStepStartedSignal(TutorialStepId step)
        {
            Step = step;
        }

        public TutorialStepId Step { get; }
    }

    public readonly struct TutorialStepCompletedSignal
    {
        public TutorialStepCompletedSignal(TutorialStepId step)
        {
            Step = step;
        }

        public TutorialStepId Step { get; }
    }

    public readonly struct BootstrapCompletedSignal
    {
    }

    public readonly struct SceneTransitionCompletedSignal
    {
        public SceneTransitionCompletedSignal(string sceneName, float duration)
        {
            SceneName = sceneName;
            Duration = duration;
        }

        public string SceneName { get; }
        public float Duration { get; }
    }

    public readonly struct ConsentAnsweredSignal
    {
        public ConsentAnsweredSignal(ConsentType type, ConsentAnswer answer, float duration)
        {
            Type = type;
            Answer = answer;
            Duration = duration;
        }

        public ConsentType Type { get; }
        public ConsentAnswer Answer { get; }
        public float Duration { get; }
    }

    public readonly struct SettingChangedSignal
    {
        public SettingChangedSignal(GameSetting setting, bool isEnabled)
        {
            Setting = setting;
            IsEnabled = isEnabled;
        }

        public GameSetting Setting { get; }
        public bool IsEnabled { get; }
    }

    public readonly struct StoreTabSelectedSignal
    {
        public StoreTabSelectedSignal(StoreTab tab)
        {
            Tab = tab;
        }

        public StoreTab Tab { get; }
    }

    public readonly struct StoreItemInfoOpenedSignal
    {
        public StoreItemInfoOpenedSignal(StoreInfoItemType itemType, int itemId)
        {
            ItemType = itemType;
            ItemId = itemId;
        }

        public StoreInfoItemType ItemType { get; }
        public int ItemId { get; }
    }

    public readonly struct StoreItemPurchasedSignal
    {
        public StoreItemPurchasedSignal(StoreItem item, int price)
        {
            Item = item;
            Price = price;
        }

        public StoreItem Item { get; }
        public int Price { get; }
    }

    public readonly struct StoreItemUpgradedSignal
    {
        public StoreItemUpgradedSignal(StoreItem item, int upgradeId, int price)
        {
            Item = item;
            UpgradeId = upgradeId;
            Price = price;
        }

        public StoreItem Item { get; }
        public int UpgradeId { get; }
        public int Price { get; }
    }

    public readonly struct ConsumablePurchasedSignal
    {
        public ConsumablePurchasedSignal(ConsumableType type, int itemId, int amount, int price)
        {
            Type = type;
            ItemId = itemId;
            Amount = amount;
            Price = price;
        }

        public ConsumableType Type { get; }
        public int ItemId { get; }
        public int Amount { get; }
        public int Price { get; }
    }

    public readonly struct BarricadeSelectedSignal
    {
        public BarricadeSelectedSignal(int barricadeId)
        {
            BarricadeId = barricadeId;
        }

        public int BarricadeId { get; }
    }

    public readonly struct GangsterPanelOpenedSignal
    {
        public GangsterPanelOpenedSignal(PersonagesName gangster)
        {
            Gangster = gangster;
        }

        public PersonagesName Gangster { get; }
    }

    public readonly struct CarSkinsOpenedSignal
    {
    }

    public readonly struct CarSkinUnlockedSignal
    {
        public CarSkinUnlockedSignal(int skinId, CarSkinUnlockSource source)
        {
            SkinId = skinId;
            Source = source;
        }

        public int SkinId { get; }
        public CarSkinUnlockSource Source { get; }
    }

    public readonly struct CarSkinSelectedSignal
    {
        public CarSkinSelectedSignal(int skinId)
        {
            SkinId = skinId;
        }

        public int SkinId { get; }
    }

    public readonly struct RewardedAdOfferShownSignal
    {
        public RewardedAdOfferShownSignal(AdPlacement placement, bool isAvailable)
        {
            Placement = placement;
            IsAvailable = isAvailable;
        }

        public AdPlacement Placement { get; }
        public bool IsAvailable { get; }
    }
}
