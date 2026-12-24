using System;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class PlayTimeCounter : IPlayTimeService, ITickable
    {
        private const float MaxFrameDuration = 1f;

        private readonly IAnalyticsSaveService _save;

        public PlayTimeCounter(IAnalyticsSaveService save)
        {
            _save = save;
        }

        public double TotalSeconds => _save.IsLoaded ? _save.Data.PlayTimeSeconds : 0d;

        public void Tick()
        {
            if (_save.IsLoaded)
                _save.Data.PlayTimeSeconds += Math.Min(Time.unscaledDeltaTime, MaxFrameDuration);
        }
    }
}
