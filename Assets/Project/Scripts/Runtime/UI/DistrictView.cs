using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class DistrictView : MonoBehaviour
    {
        [SerializeField] private DistrictConfig _district;
        [SerializeField] private DistrictArtSlot _unlockedArt;
        [SerializeField] private DistrictArtSlot _lockedArt;

        private IDistrictProgressService _districtProgress;

        [Inject]
        public void Construct(IDistrictProgressService districtProgress)
        {
            _districtProgress = districtProgress;
        }

        private void Start()
        {
            if (_district == null)
            {
                Debug.LogError($"{name} has no {nameof(DistrictConfig)}.", this);
                return;
            }

            var isUnlocked = _districtProgress.IsUnlocked(_district.Id);
            _unlockedArt.Show(isUnlocked, _district.UnlockedArt);
            _lockedArt.Show(!isUnlocked, _district.LockedArt);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_district == null || Application.isPlaying)
                return;

            _unlockedArt?.Apply(_district.UnlockedArt);
            _lockedArt?.Apply(_district.LockedArt);
        }
#endif
    }
}
