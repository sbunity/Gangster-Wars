using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Services.Contracts;
using SBabchuk.Runtime.UI.Popups;
using TMPro;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI
{
    public sealed class LevelCoinsRewardView : CoinCounterView
    {
        [SerializeField, Min(0f)] private float _countUpDelay = 0.4f;
        [SerializeField, Min(0f)] private float _earnedHoldDuration = 0.5f;
        [SerializeField] private TMP_Text _keptLabel;
        [SerializeField] private string _keptFormat = "{0}% kept";

        private ILevelCoinsService _levelCoins;

        protected override bool IgnoreTimeScale => true;

        [Inject]
        public void Construct(ILevelCoinsService levelCoins)
        {
            _levelCoins = levelCoins;
        }

        public UniTask PlayAsync(CancellationToken cancellationToken)
        {
            SetImmediate(0);
            _keptLabel.gameObject.SetActive(false);

            if (_levelCoins.Payout < _levelCoins.Earned)
                AnimateThrough(_levelCoins.Earned, _levelCoins.Payout, _countUpDelay, _earnedHoldDuration, ShowKeptLabel);
            else if (_levelCoins.Earned > 0)
                AnimateTo(_levelCoins.Earned, _countUpDelay);

            return WaitForAnimationAsync(cancellationToken);
        }

        public void PlayRest()
        {
            if (!isActiveAndEnabled)
                return;

            _keptLabel.gameObject.HidePopup();
            AnimateTo(_levelCoins.Payout, _countUpDelay);
        }

        protected override string Format(int value)
            => value > 0 ? $"+{value}" : value.ToString();

        private void ShowKeptLabel()
        {
            _keptLabel.SetText(_keptFormat, _levelCoins.PayoutPercent);
            _keptLabel.gameObject.ShowPopup();
        }
    }
}
