using UnityEngine;

namespace SBabchuk.Runtime.UI.CarSkins
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class CarSkinPopupTrigger : MonoBehaviour
    {
        [SerializeField] private CarSkinPopupView _popup;

        private WorldTapDetector _tap;

        private void Awake()
            => _tap = new WorldTapDetector(gameObject, () => _popup.Open());

        private void OnEnable()
            => _tap.Enable();

        private void OnDisable()
            => _tap.Disable();
    }
}
