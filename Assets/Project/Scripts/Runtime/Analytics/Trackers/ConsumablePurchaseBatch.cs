using UnityEngine;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class ConsumablePurchaseBatch
    {
        private const float Window = 10f;

        private float _startTime;

        public ConsumableType Type { get; private set; }
        public int ItemId { get; private set; }
        public int Amount { get; private set; }
        public int Price { get; private set; }

        public bool IsEmpty => Amount == 0;
        public bool IsExpired => !IsEmpty && Time.realtimeSinceStartup - _startTime > Window;

        public bool Accepts(ConsumableType type, int itemId)
            => IsEmpty || (Type == type && ItemId == itemId && !IsExpired);

        public void Add(ConsumableType type, int itemId, int amount, int price)
        {
            if (IsEmpty)
                _startTime = Time.realtimeSinceStartup;

            Type = type;
            ItemId = itemId;
            Amount += amount;
            Price += price;
        }

        public void Clear()
        {
            Amount = 0;
            Price = 0;
        }
    }
}
