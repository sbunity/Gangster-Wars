using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.SafeArea;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Services
{
    public sealed class ScreenResolutionWatcher : ITickable
    {
        private readonly IScreenSafeAreaSource _source;
        private readonly SignalBus _signalBus;

        private Vector2Int _resolution;

        public ScreenResolutionWatcher(IScreenSafeAreaSource source, SignalBus signalBus)
        {
            _source = source;
            _signalBus = signalBus;
            _resolution = source.Resolution;
        }

        public void Tick()
        {
            var resolution = _source.Resolution;
            if (resolution == _resolution)
                return;

            _resolution = resolution;
            _signalBus.Fire(new ScreenResolutionChangedSignal(resolution));
        }
    }
}
