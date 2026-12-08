using System;
using System.Collections.Generic;
using SBabchuk.Runtime.Advertisement;
using SBabchuk.Runtime.Databases;
using SBabchuk.Runtime.Databases.BombStore;
using SBabchuk.Runtime.Databases.Bullets;
using SBabchuk.Runtime.Databases.CarSkins;
using SBabchuk.Runtime.Databases.DefenseStore;
using SBabchuk.Runtime.Databases.Enemies;
using SBabchuk.Runtime.Databases.Levels;
using SBabchuk.Runtime.Databases.MainPlayers;
using SBabchuk.Runtime.Databases.WeaponStore;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Purchasing;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.Tutorial;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SBabchuk.Runtime.Services
{
    public sealed class AssetProvider : IAssetProvider
    {
        private readonly IPoolAssetResolver _poolAssetResolver;
        private readonly Dictionary<Type, UnityEngine.Object> _databaseCache = new();

        public AssetProvider(IPoolAssetResolver poolAssetResolver)
        {
            _poolAssetResolver = poolAssetResolver;
        }

        public PlayerProgressDefaults PlayerProgressDefaults => GetDatabase<PlayerProgressDefaults>();
        public WeaponStoreDatabase WeaponStoreDatabase => GetDatabase<WeaponStoreDatabase>();
        public BombStoreDatabase BombStoreDatabase => GetDatabase<BombStoreDatabase>();
        public DefenseStoreDatabase DefenseStoreDatabase => GetDatabase<DefenseStoreDatabase>();
        public MainPlayerDatabase MainPlayerDatabase => GetDatabase<MainPlayerDatabase>();
        public EnemyDatabase EnemyDatabase => GetDatabase<EnemyDatabase>();
        public LevelDatabase LevelDatabase => GetDatabase<LevelDatabase>();
        public LevelBackgroundDatabase LevelBackgroundDatabase => GetDatabase<LevelBackgroundDatabase>();
        public BulletDatabase BulletDatabase => GetDatabase<BulletDatabase>();
        public CarSkinDatabase CarSkinDatabase => GetDatabase<CarSkinDatabase>();
        public TutorialConfig TutorialConfig => GetDatabase<TutorialConfig>();
        public AdPlacementConfig AdPlacementConfig => GetDatabase<AdPlacementConfig>();
        public IAPRewardsConfig IAPRewardsConfig => GetDatabase<IAPRewardsConfig>();

        public T LoadAsset<T>() where T : UnityEngine.Object
        {
#if UNITY_EDITOR
            var guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
            var asset = guids.Length > 0
                ? AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0]))
                : null;
            if (asset != null)
                return asset;
#endif
            return Resources.Load<T>("Databases/" + typeof(T).Name);
        }

        public T Load<T>(ResourceReference<T> reference) where T : UnityEngine.Object
        {
            if (reference == null || reference.IsEmpty)
                return null;

            if (!typeof(Component).IsAssignableFrom(typeof(T)))
                return Resources.Load<T>(reference.Path);

            var prefab = Resources.Load<GameObject>(reference.Path);
            return prefab != null ? prefab.GetComponent<T>() : null;
        }

        private T GetDatabase<T>() where T : UnityEngine.Object
        {
            if (_databaseCache.TryGetValue(typeof(T), out var cached) && cached != null)
                return (T)cached;

            var asset = LoadRequiredAsset<T>();
            _databaseCache[typeof(T)] = asset;
            return asset;
        }

        private T LoadRequiredAsset<T>() where T : UnityEngine.Object
        {
            var asset = LoadAsset<T>() ?? throw new MissingReferenceException("Required database asset was not found: " + typeof(T).Name);
            return asset;
        }

        public GameObject LoadPrefab(NamesPool pool, int id)
        {
            var path = _poolAssetResolver.GetPrefabResourcesPath(pool, id);
            if (string.IsNullOrEmpty(path))
                return null;
            return Resources.Load<GameObject>(path);
        }
    }
}
