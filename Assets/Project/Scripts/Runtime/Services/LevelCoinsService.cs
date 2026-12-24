using System;
using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Services
{
    public sealed class LevelCoinsService : ILevelCoinsService, ICoinBalance, IInitializable, IDisposable
    {
        private readonly IPlayerProgressService _progressService;
        private readonly ILevelFlowService _levelFlowService;
        private readonly SignalBus _signalBus;
        private readonly int _lossRewardPercent;
        private bool _isSettled;

        public LevelCoinsService(IPlayerProgressService progressService, ILevelFlowService levelFlowService, SignalBus signalBus, int lossRewardPercent)
        {
            _progressService = progressService;
            _levelFlowService = levelFlowService;
            _signalBus = signalBus;
            _lossRewardPercent = lossRewardPercent;
        }

        public event Action<int> Changed;

        public int Earned { get; private set; }

        public int Payout { get; private set; }

        public int PayoutPercent { get; private set; }

        public int Coins => _isSettled ? _progressService.Coins : _progressService.Coins + Earned;

        public void Initialize() => _levelFlowService.Finished += Settle;

        public void Dispose() => _levelFlowService.Finished -= Settle;

        public void Earn(int amount)
        {
            if (_isSettled || amount <= 0)
                return;

            Earned += amount;
            Changed?.Invoke(amount);
            _signalBus.Fire(new LevelCoinsEarnedSignal(amount));
        }

        public void PayOutRest()
        {
            var rest = Earned - Payout;
            if (!_isSettled || rest <= 0)
                return;

            Payout = Earned;
            PayoutPercent = 100;
            _progressService.AddCoins(rest, CoinTransaction.RewardedAd);
            Changed?.Invoke(rest);
        }

        private void Settle(Panels result)
        {
            if (_isSettled)
                return;

            _isSettled = true;
            PayoutPercent = GetPayoutPercent(result);
            Payout = (Earned * PayoutPercent + 99) / 100;

            if (Payout > 0)
                _progressService.AddCoins(Payout, result == Panels.Win ? CoinTransaction.LevelWin : CoinTransaction.LevelLose);

            if (Payout != Earned)
                Changed?.Invoke(Payout - Earned);
        }

        private int GetPayoutPercent(Panels result)
            => result switch
            {
                Panels.Win => 100,
                Panels.Lose => _lossRewardPercent,
                _ => 0,
            };
    }
}
