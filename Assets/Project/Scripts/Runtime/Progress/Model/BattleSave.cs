using System;
using System.Collections.Generic;
using UnityEngine;

namespace SBabchuk.Runtime.Progress
{
    [Serializable]
    public sealed class BattleSave
    {
        private const int FirstWave = 1;
        private const float FullHealth = 1f;

        [SerializeField] private bool _isActive;
        public bool IsActive { get => _isActive; set => _isActive = value; }

        [SerializeField] private int _levelId;
        public int LevelId => _levelId;

        [SerializeField] private int _chapterId;
        public int ChapterId => _chapterId;

        [SerializeField] private int _attempt;
        public int Attempt => _attempt;

        [SerializeField] private bool _isReplay;
        public bool IsReplay => _isReplay;

        [SerializeField] private int _wave = FirstWave;
        public int Wave { get => _wave; set => _wave = value; }

        [SerializeField] private float _duration;
        public float Duration { get => _duration; set => _duration = value; }

        [SerializeField] private float _barricadeHealth = FullHealth;
        public float BarricadeHealth { get => _barricadeHealth; set => _barricadeHealth = value; }

        [SerializeField] private int _kills;
        public int Kills { get => _kills; set => _kills = value; }

        [SerializeField] private int _coinsEarned;
        public int CoinsEarned { get => _coinsEarned; set => _coinsEarned = value; }

        [SerializeField] private int _bonusesCollected;
        public int BonusesCollected { get => _bonusesCollected; set => _bonusesCollected = value; }

        [SerializeField] private int _wavesSkipped;
        public int WavesSkipped { get => _wavesSkipped; set => _wavesSkipped = value; }

        [SerializeField] private List<BattleItemSave> _items = new();
        public IReadOnlyList<BattleItemSave> Items => _items;

        public BattleSave()
        {
        }

        public BattleSave(int levelId, int chapterId, int attempt, bool isReplay)
        {
            _isActive = true;
            _levelId = levelId;
            _chapterId = chapterId;
            _attempt = attempt;
            _isReplay = isReplay;
        }

        public BattleItemSave GetItem(BattleItemType type, int id)
            => _items.Find(item => item.Type == type && item.Id == id);

        public BattleItemSave AddItem(BattleItemType type, int id, int level)
        {
            var item = new BattleItemSave(type, id, level);
            _items.Add(item);
            return item;
        }

        public int GetUsedAmount(BattleItemType type)
        {
            var amount = 0;
            foreach (var item in _items)
            {
                if (item.Type == type)
                    amount += item.Amount;
            }

            return amount;
        }
    }
}
