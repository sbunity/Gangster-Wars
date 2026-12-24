using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Bootstrap;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsInitializeStep : IBootstrapStep
    {
        private readonly IAnalyticsService _analytics;

        public AnalyticsInitializeStep(IAnalyticsService analytics)
        {
            _analytics = analytics;
        }

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _analytics.InitializeAsync().Forget();
            return UniTask.CompletedTask;
        }
    }
}
