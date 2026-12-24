namespace SBabchuk.Runtime.Analytics
{
    public static class AnalyticsEvents
    {
        public const string FirstLaunch = "game_first_launch";
        public const string SessionStart = "game_session_start";
        public const string SessionEnd = "game_session_end";
        public const string AppLoaded = "app_loaded";
        public const string SceneLoaded = "scene_loaded";
        public const string ConsentResult = "consent_result";

        public const string TutorialBegin = "tutorial_begin";
        public const string TutorialStepStart = "tutorial_step_start";
        public const string TutorialStepComplete = "tutorial_step_complete";
        public const string TutorialComplete = "tutorial_complete";

        public const string LevelStart = "level_start";
        public const string LevelEnd = "level_end";
        public const string LevelResultClick = "level_result_click";
        public const string ChapterComplete = "chapter_complete";
        public const string DistrictUnlocked = "district_unlocked";
        public const string ContentEndReached = "content_end_reached";
        public const string LockedContentClick = "locked_content_click";

        public const string WaveComplete = "wave_complete";
        public const string NextWaveCalled = "next_wave_called";
        public const string BossFightStart = "boss_fight_start";
        public const string BossDefeated = "boss_defeated";
        public const string WeaponAmmoDepleted = "weapon_ammo_depleted";
        public const string BattleItemSummary = "battle_item_summary";
        public const string EnemyDiscovered = "enemy_discovered";
        public const string EnemyInfoOpen = "enemy_info_open";

        public const string GarageOpen = "garage_open";
        public const string GarageClose = "garage_close";
        public const string StoreTabOpen = "store_tab_open";
        public const string ItemInfoOpen = "item_info_open";
        public const string ItemPurchased = "item_purchased";
        public const string UpgradePurchased = "upgrade_purchased";
        public const string ConsumablePurchased = "consumable_purchased";
        public const string BarricadeSelected = "barricade_selected";
        public const string GangsterPanelOpen = "gangster_panel_open";
        public const string SkinsPageOpen = "skins_page_open";
        public const string SkinUnlocked = "skin_unlocked";
        public const string SkinSelected = "skin_selected";

        public const string CurrencySource = "currency_source";
        public const string CurrencySink = "currency_sink";
        public const string EconomySummary = "economy_summary";

        public const string RewardedAdOfferShown = "ad_rewarded_offer_shown";
        public const string RewardedAdClick = "ad_rewarded_click";
        public const string RewardedAdResult = "ad_rewarded_result";
        public const string InterstitialShown = "ad_interstitial_shown";
        public const string AdImpression = "ad_impression";

        public const string PurchaseClick = "iap_click";
        public const string PurchaseCompleted = "iap_purchase";
        public const string PurchaseFailed = "iap_failed";
        public const string PurchaseRestore = "iap_restore";

        public const string SettingsChanged = "settings_changed";
        public const string PerformanceSnapshot = "perf_snapshot";
        public const string ErrorLogged = "error_logged";
    }
}
