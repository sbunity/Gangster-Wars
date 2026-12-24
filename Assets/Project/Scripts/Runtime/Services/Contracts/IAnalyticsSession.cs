using System;
using SBabchuk.Runtime.Analytics;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IAnalyticsSession
    {
        event Action Started;
        event Action<AnalyticsEvent> Ending;

        int Number { get; }
        bool IsActive { get; }

        void Begin();
    }
}
