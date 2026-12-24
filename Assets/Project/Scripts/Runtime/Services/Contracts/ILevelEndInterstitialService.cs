using System;
using Cysharp.Threading.Tasks;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILevelEndInterstitialService
    {
        void ScheduleAfter(UniTask presentation);
        void ScheduleOnChoice();
        void RunAfterAd(Action action);
        void Cancel();
    }
}
