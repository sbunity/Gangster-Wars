using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Services
{
    public sealed class VibrationSettingsService : IVibrationSettingsService
    {
        private readonly IPlayerProgressRepository _repository;
        private readonly SignalBus _signalBus;

        public VibrationSettingsService(IPlayerProgressRepository repository, SignalBus signalBus)
        {
            _repository = repository;
            _signalBus = signalBus;
        }

        public bool IsVibrationEnabled => _repository.Progress.Vibration == mySwitch.On;

        public void SetVibrationEnabled(bool value)
        {
            var isChanged = IsVibrationEnabled != value;

            _repository.Progress.Vibration = value ? mySwitch.On : mySwitch.Off;
            _repository.Save();

            if (isChanged)
                _signalBus.Fire(new SettingChangedSignal(GameSetting.Vibration, value));
        }
    }
}
