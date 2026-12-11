using System;
using UnityEngine;

namespace SBabchuk.Runtime.Services
{
    [Serializable]
    public sealed class SceneTransitionSettings
    {
        [SerializeField, Min(0f)]
        private float _expectedLoadDuration = 1.5f;

        public TimeSpan ExpectedLoadDuration => TimeSpan.FromSeconds(_expectedLoadDuration);
    }
}
