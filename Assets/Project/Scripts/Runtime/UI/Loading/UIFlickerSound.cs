using SBabchuk.Runtime.Audio;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.UI.Loading
{
    [RequireComponent(typeof(UIFlickerAnimation))]
    public sealed class UIFlickerSound : MonoBehaviour
    {
        [SerializeField]
        private SoundConfig _sound;

        private UIFlickerAnimation _flicker;
        private IAudioService _audioService;

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService;
        }

        private void Awake() => _flicker = GetComponent<UIFlickerAnimation>();

        private void OnEnable() => _flicker.BlinkStarted += Play;

        private void OnDisable() => _flicker.BlinkStarted -= Play;

        private void Play() => _audioService?.Play(_sound);
    }
}
