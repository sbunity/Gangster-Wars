using UnityEngine;

namespace SBabchuk.Runtime.Analytics
{
    [CreateAssetMenu(menuName = "Analytics/Create AnalyticsSettings", fileName = "AnalyticsSettings")]
    public sealed class AnalyticsSettings : ScriptableObject
    {
        [Header("Analytics")]
        [SerializeField] private bool _isEnabled = true;
        [SerializeField] private bool _logEvents = true;

        [Header("Session")]
        [SerializeField, Min(0f)] private float _sessionTimeout = 30f;

        [Header("Errors")]
        [SerializeField] private bool _trackErrors = true;
        [SerializeField, Min(1)] private int _maxErrorsPerSession = 10;

        [Header("Performance")]
        [SerializeField] private bool _trackPerformance = true;
        [SerializeField, Min(10f)] private float _performanceInterval = 300f;

        public bool IsEnabled => _isEnabled;
        public bool LogEvents => _logEvents;
        public float SessionTimeout => _sessionTimeout;
        public bool TrackErrors => _isEnabled && _trackErrors;
        public int MaxErrorsPerSession => _maxErrorsPerSession;
        public bool TrackPerformance => _isEnabled && _trackPerformance;
        public float PerformanceInterval => _performanceInterval;
    }
}
