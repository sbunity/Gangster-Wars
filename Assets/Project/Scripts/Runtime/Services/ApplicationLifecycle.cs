using System;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.Services
{
    public sealed class ApplicationLifecycle : MonoBehaviour, IApplicationLifecycle
    {
        public event Action Paused;
        public event Action Resumed;
        public event Action Quitting;

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                Paused?.Invoke();
            else
                Resumed?.Invoke();
        }

        private void OnApplicationQuit()
            => Quitting?.Invoke();
    }
}
