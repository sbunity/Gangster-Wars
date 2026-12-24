using SBabchuk.Runtime.Architecture;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI.CarSkins
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class CarSkinPopupTrigger : MonoBehaviour
    {
        [SerializeField] private CarSkinPopupView _popup;

        private SignalBus _signalBus;
        private WorldTapDetector _tap;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void Awake()
            => _tap = new WorldTapDetector(gameObject, OnTapped);

        private void OnEnable()
            => _tap.Enable();

        private void OnDisable()
            => _tap.Disable();

        private void OnTapped()
        {
            _popup.Open();
            _signalBus.Fire<CarSkinsOpenedSignal>();
        }
    }
}
