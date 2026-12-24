using System;
using SBabchuk.Runtime.Architecture;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public abstract class AnalyticsListener : IInitializable, IDisposable
    {
        private readonly SignalSubscriptions _signals;

        protected AnalyticsListener(SignalBus signalBus)
        {
            _signals = new SignalSubscriptions(signalBus);
        }

        public virtual void Initialize()
            => _signals.Enable();

        public virtual void Dispose()
            => _signals.Disable();

        protected void Listen<TSignal>(Action<TSignal> handler)
            => _signals.Add<TSignal>(signal => Guard(() => handler(signal)));

        protected void Listen<TSignal>(Action handler)
            => _signals.Add<TSignal>(() => Guard(handler));

        protected static void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
