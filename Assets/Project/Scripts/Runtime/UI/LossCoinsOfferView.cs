using SBabchuk.Runtime.Advertisement;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class LossCoinsOfferView : MonoBehaviour
    {
        [SerializeField] private Button _watchButton;

        private ILossCoinsOfferService _offer;
        private SignalBus _signalBus;

        [Inject]
        public void Construct(ILossCoinsOfferService offer, SignalBus signalBus)
        {
            _offer = offer;
            _signalBus = signalBus;
        }

        public void Show()
        {
            var isAvailable = _offer.CanWatch;
            gameObject.SetActive(isAvailable);

            if (isAvailable)
                _signalBus.Fire(new RewardedAdOfferShownSignal(AdPlacement.LossCoins, true));
        }

        public void Hide() => gameObject.SetActive(false);

        private void Awake()
        {
            _watchButton.onClick.AddListener(Watch);
        }

        private void OnDestroy()
        {
            _watchButton.onClick.RemoveListener(Watch);
        }

        private void Update() => _watchButton.interactable = _offer.CanWatch;

        private void Watch() => _offer.Watch();
    }
}
