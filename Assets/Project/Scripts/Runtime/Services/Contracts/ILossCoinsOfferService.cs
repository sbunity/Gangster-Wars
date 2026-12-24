using System;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILossCoinsOfferService
    {
        event Action Claimed;

        bool CanWatch { get; }

        void Watch();
    }
}
