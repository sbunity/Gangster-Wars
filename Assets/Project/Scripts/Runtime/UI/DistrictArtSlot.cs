using System;
using SBabchuk.Runtime.Databases.Districts;
using UnityEngine;

namespace SBabchuk.Runtime.UI
{
    [Serializable]
    public sealed class DistrictArtSlot
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private SpriteRenderer _building;
        [SerializeField] private SpriteRenderer _label;

        public void Show(bool isVisible, DistrictArt art)
        {
            if (_root != null)
                _root.SetActive(isVisible);

            if (isVisible)
                Apply(art);
        }

        public void Apply(DistrictArt art)
        {
            SetSprite(_building, art.Building);
            SetSprite(_label, art.Label);
        }

        private static void SetSprite(SpriteRenderer renderer, Sprite sprite)
        {
            if (renderer != null && sprite != null)
                renderer.sprite = sprite;
        }
    }
}
