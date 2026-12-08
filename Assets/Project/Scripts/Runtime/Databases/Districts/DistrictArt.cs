using System;
using UnityEngine;

namespace SBabchuk.Runtime.Databases.Districts
{
    [Serializable]
    public sealed class DistrictArt
    {
        [SerializeField] private Sprite _building;
        [SerializeField] private Sprite _label;

        public Sprite Building => _building;
        public Sprite Label => _label;
        public bool IsComplete => _building != null && _label != null;
    }
}
