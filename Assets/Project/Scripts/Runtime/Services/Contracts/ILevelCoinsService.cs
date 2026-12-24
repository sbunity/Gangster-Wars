namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILevelCoinsService
    {
        int Earned { get; }

        int Payout { get; }

        int PayoutPercent { get; }

        void Earn(int amount);

        void PayOutRest();
    }
}
