using System.Collections.Generic;
using UnityEngine;

namespace SBabchuk.Runtime.Databases.Districts
{
    [CreateAssetMenu(menuName = "Databases/Create DistrictDatabase", fileName = "DistrictDatabase")]
    public sealed class DistrictDatabase : ScriptableObject
    {
        [SerializeField] private List<DistrictConfig> _districts = new();

        public IReadOnlyList<DistrictConfig> Districts => _districts;

        public DistrictConfig GetDistrict(DistrictId id)
            => _districts.Find(district => district != null && district.Id == id);

        public bool TryGetPreviousDistrict(DistrictConfig district, out DistrictConfig previous)
        {
            var index = _districts.IndexOf(district);
            previous = index > 0 ? _districts[index - 1] : null;
            return previous != null;
        }
    }
}
