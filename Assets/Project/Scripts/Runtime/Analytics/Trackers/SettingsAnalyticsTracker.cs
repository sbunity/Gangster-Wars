using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class SettingsAnalyticsTracker : AnalyticsTracker
    {
        public SettingsAnalyticsTracker(IAnalyticsService analytics, SignalBus signalBus)
            : base(analytics, signalBus)
        {
            Listen<SettingChangedSignal>(OnSettingChanged);
        }

        private void OnSettingChanged(SettingChangedSignal signal)
            => Track(new AnalyticsEvent(AnalyticsEvents.SettingsChanged)
                .Add(AnalyticsParameters.Setting, signal.Setting)
                .Add(AnalyticsParameters.Enabled, signal.IsEnabled));
    }
}
