using System;
using System.Collections.Generic;
using System.Linq;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Services
{
    public sealed class DistrictUnlockNotifier : IInitializable, IDisposable
    {
        private readonly DistrictDatabase _districts;
        private readonly IDistrictProgressService _districtProgress;
        private readonly SignalBus _signalBus;
        private readonly SignalSubscriptions _signals;
        private readonly HashSet<DistrictId> _lockedDistricts = new();

        public DistrictUnlockNotifier(DistrictDatabase districts, IDistrictProgressService districtProgress, SignalBus signalBus)
        {
            _districts = districts;
            _districtProgress = districtProgress;
            _signalBus = signalBus;
            _signals = new SignalSubscriptions(signalBus)
                .Add<LevelCompletedSignal>(OnLevelCompleted);
        }

        public void Initialize()
        {
            foreach (var district in _districts.Districts)
            {
                if (district != null && !_districtProgress.IsUnlocked(district.Id))
                    _lockedDistricts.Add(district.Id);
            }

            _signals.Enable();
        }

        public void Dispose()
            => _signals.Disable();

        private void OnLevelCompleted()
        {
            foreach (var district in _lockedDistricts.Where(_districtProgress.IsUnlocked).ToList())
            {
                _lockedDistricts.Remove(district);
                _signalBus.Fire(new DistrictUnlockedSignal(district));
            }
        }
    }
}
