using UnityEngine;
using SBabchuk.Runtime.Databases.WeaponStore;
using SBabchuk.Runtime.Gameplay.Bonuses;
using SBabchuk.Runtime.Gameplay.Enemies;
using SBabchuk.Runtime.UI;

namespace SBabchuk.Runtime.Architecture
{
    public readonly struct EnemyDiedSignal
    {
        public EnemyDiedSignal(int enemyId)
        {
            EnemyId = enemyId;
        }

        public int EnemyId { get; }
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
        public GameFinishedSignal(Panels panel)
        {
            Panel = panel;
        }

        public Panels Panel { get; }
    }

    public readonly struct CoinsChangedSignal
    {
        public CoinsChangedSignal(int coins, int delta = 0)
        {
            Coins = coins;
            Delta = delta;
        }

        public int Coins { get; }
        public int Delta { get; }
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
}
