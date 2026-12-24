using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public class LosePanelController : GameResultPanelController
    {
        [SerializeField] private Button _continueButton;

        [SerializeField] private Button _restartButton;

        [SerializeField] private LossCoinsOfferView _coinsOfferView;

        private ILossCoinsOfferService _coinsOffer;

        [Inject]
        public void Construct(ILossCoinsOfferService coinsOffer)
        {
            _coinsOffer = coinsOffer;
        }

        private void Awake()
        {
            AddChoice(_continueButton, LevelResultAction.Menu, ReturnToMainMenu);
            AddChoice(_restartButton, LevelResultAction.Restart, RestartLevel);
            _coinsOffer.Claimed += OnCoinsClaimed;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _coinsOffer.Claimed -= OnCoinsClaimed;
        }

        public void ReturnToMainMenu() => TransitionTo(Scene.MainScene);

        public void RestartLevel() => EnterLevel(LevelEntryPoint.Restart);

        protected override void OnShow() => _coinsOfferView.Show();

        protected override void ScheduleInterstitial(UniTask presentation)
        {
            presentation.Forget();
            Interstitial.ScheduleOnChoice();
        }

        private void OnCoinsClaimed()
        {
            Interstitial.Cancel();
            _coinsOfferView.Hide();
            CoinsReward.PlayRest();
        }
    }
}
