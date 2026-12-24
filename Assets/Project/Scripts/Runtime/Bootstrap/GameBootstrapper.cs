using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Architecture;
using Zenject;

namespace SBabchuk.Runtime.Bootstrap
{
    public sealed class GameBootstrapper : IGameBootstrapper
    {
        private readonly IReadOnlyList<IBootstrapStep> _steps;
        private readonly SignalBus _signalBus;

        public GameBootstrapper(List<IBootstrapStep> steps, SignalBus signalBus)
        {
            _steps = steps;
            _signalBus = signalBus;
        }

        public async UniTask RunAsync(CancellationToken cancellationToken)
        {
            foreach (var step in _steps)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
                await step.ExecuteAsync(cancellationToken);
            }

            _signalBus.Fire<BootstrapCompletedSignal>();
        }
    }
}
