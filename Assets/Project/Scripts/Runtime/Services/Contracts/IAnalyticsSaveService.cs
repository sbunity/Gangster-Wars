using SBabchuk.Runtime.Progress;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IAnalyticsSaveService
    {
        bool IsLoaded { get; }
        AnalyticsSave Data { get; }

        void Save();
    }
}
