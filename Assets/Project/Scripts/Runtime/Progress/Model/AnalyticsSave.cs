using System;
using System.Collections.Generic;
using UnityEngine;

namespace SBabchuk.Runtime.Progress
{
    [Serializable]
    public sealed class AnalyticsSave
    {
        [SerializeField] private double _playTimeSeconds;
        public double PlayTimeSeconds { get => _playTimeSeconds; set => _playTimeSeconds = value; }

        [SerializeField] private List<LevelAttemptsSave> _levelAttempts = new();

        [SerializeField] private BattleSave _battle = new();
        public BattleSave Battle { get => _battle; set => _battle = value; }

        public int AddAttempt(int levelId)
        {
            var attempts = _levelAttempts.Find(entry => entry.LevelId == levelId);
            if (attempts == null)
            {
                attempts = new LevelAttemptsSave(levelId);
                _levelAttempts.Add(attempts);
            }

            return ++attempts.Count;
        }
    }
}
