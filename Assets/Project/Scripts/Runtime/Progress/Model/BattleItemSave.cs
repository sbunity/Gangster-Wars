using System;
using UnityEngine;

namespace SBabchuk.Runtime.Progress
{
    [Serializable]
    public sealed class BattleItemSave
    {
        [SerializeField] private BattleItemType _type;
        public BattleItemType Type => _type;

        [SerializeField] private int _id;
        public int Id => _id;

        [SerializeField] private int _level;
        public int Level => _level;

        [SerializeField] private int _amount;
        public int Amount { get => _amount; set => _amount = value; }

        public BattleItemSave(BattleItemType type, int id, int level)
        {
            _type = type;
            _id = id;
            _level = level;
        }
    }
}
