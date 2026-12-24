using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Bootstrap;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsSessionStep : IBootstrapStep
    {
        private readonly IAnalyticsSession _session;

        public AnalyticsSessionStep(IAnalyticsSession session)
        {
            _session = session;
        }

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _session.Begin();
            return UniTask.CompletedTask;
        }
    }
}
