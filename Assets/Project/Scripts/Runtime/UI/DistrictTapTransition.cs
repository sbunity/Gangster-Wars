using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class DistrictTapTransition : WorldTapTransition
    {
        [SerializeField] private DistrictConfig _district;

        private IDistrictNavigationService _districtNavigation;
        private IDistrictProgressService _districtProgress;
        private SignalBus _signalBus;

        [Inject]
        public void Construct(IDistrictNavigationService districtNavigation, IDistrictProgressService districtProgress, SignalBus signalBus)
        {
            _districtNavigation = districtNavigation;
            _districtProgress = districtProgress;
            _signalBus = signalBus;
        }

        protected override bool CanTransition
            => _district != null && _district.IsPlayable && _districtProgress.IsUnlocked(_district.Id);

        protected override UniTask TransitionAsync()
            => _districtNavigation.OpenAsync(_district.Id);

        protected override void OnBlocked()
        {
            if (_district != null)
                _signalBus.Fire(new LockedDistrictSelectedSignal(_district.Id));
        }
    }
}
