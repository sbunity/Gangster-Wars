using System;
using SBabchuk.Runtime.Advertisement;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services
{
    public sealed class LossCoinsOfferService : ILossCoinsOfferService
    {
        private readonly IAdsService _adsService;
        private readonly ILevelCoinsService _levelCoins;

        private bool _isWatching;

        public LossCoinsOfferService(IAdsService adsService, ILevelCoinsService levelCoins)
        {
            _adsService = adsService;
            _levelCoins = levelCoins;
        }

        public event Action Claimed;

        public bool CanWatch => !_isWatching
            && _levelCoins.Payout < _levelCoins.Earned
            && _adsService.IsRewardBasedVideoLoaded();

        public void Watch()
        {
            if (!CanWatch)
                return;

            _isWatching = true;
            _adsService.ShowRewardBasedVideo(AdPlacement.LossCoins, OnAdFinished);
        }

        private void OnAdFinished(bool isRewarded)
        {
            _isWatching = false;

            if (!isRewarded)
                return;

            _levelCoins.PayOutRest();
            Claimed?.Invoke();
        }
    }
}
