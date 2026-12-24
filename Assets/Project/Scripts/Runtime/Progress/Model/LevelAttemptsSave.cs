using System;
using UnityEngine;

namespace SBabchuk.Runtime.Progress
{
    [Serializable]
    public sealed class LevelAttemptsSave
    {
        [SerializeField] private int _levelId;
        public int LevelId => _levelId;

        [SerializeField] private int _count;
        public int Count { get => _count; set => _count = value; }

        public LevelAttemptsSave(int levelId)
        {
            _levelId = levelId;
        }
    }
}
