using System;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using UnityEngine.Profiling;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsPerformanceSampler : IInitializable, ITickable, IDisposable
    {
        private const float WindowDuration = 1f;
        private const float BytesInMegabyte = 1024f * 1024f;

        private readonly IAnalyticsService _analytics;
        private readonly IApplicationLifecycle _lifecycle;
        private readonly AnalyticsSettings _settings;

        private float _elapsedTime;
        private int _frames;
        private float _windowTime;
        private int _windowFrames;
        private float _minimalFps = float.MaxValue;

        public AnalyticsPerformanceSampler(IAnalyticsService analytics, IApplicationLifecycle lifecycle, AnalyticsSettings settings)
        {
            _analytics = analytics;
            _lifecycle = lifecycle;
            _settings = settings;
        }

        public void Initialize()
            => _lifecycle.Paused += Reset;

        public void Dispose()
            => _lifecycle.Paused -= Reset;

        public void Tick()
        {
            if (_settings.TrackPerformance)
                AddFrame(Time.unscaledDeltaTime);
        }

        private void AddFrame(float deltaTime)
        {
            _elapsedTime += deltaTime;
            _frames++;

            _windowTime += deltaTime;
            _windowFrames++;

            if (_windowTime >= WindowDuration)
                CloseWindow();

            if (_elapsedTime >= _settings.PerformanceInterval)
                SendSnapshot();
        }

        private void CloseWindow()
        {
            _minimalFps = Mathf.Min(_minimalFps, _windowFrames / _windowTime);
            _windowTime = 0f;
            _windowFrames = 0;
        }

        private void SendSnapshot()
        {
            var averageFps = _frames / _elapsedTime;

            _analytics.Track(new AnalyticsEvent(AnalyticsEvents.PerformanceSnapshot)
                .Add(AnalyticsParameters.FpsAverage, Mathf.RoundToInt(averageFps))
                .Add(AnalyticsParameters.FpsMin, Mathf.RoundToInt(Mathf.Min(_minimalFps, averageFps)))
                .Add(AnalyticsParameters.Memory, Mathf.RoundToInt(Profiler.GetTotalAllocatedMemoryLong() / BytesInMegabyte))
                .Add(AnalyticsParameters.DeviceMemory, SystemInfo.systemMemorySize)
                .Add(AnalyticsParameters.Quality, QualitySettings.GetQualityLevel()));

            Reset();
        }

        private void Reset()
        {
            _elapsedTime = 0f;
            _frames = 0;
            _windowTime = 0f;
            _windowFrames = 0;
            _minimalFps = float.MaxValue;
        }
    }
}
