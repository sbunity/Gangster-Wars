using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Analytics;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.Services
{
    public sealed class AnalyticsService : IAnalyticsService, IDisposable
    {
        private const int MaxPendingEvents = 256;
        private const string TrueValue = "true";
        private const string FalseValue = "false";

        private readonly AnalyticsSettings _settings;
        private readonly IReadOnlyList<IAnalyticsProvider> _candidates;
        private readonly List<IAnalyticsProvider> _providers = new();
        private readonly List<IAnalyticsContext> _contexts = new();
        private readonly Queue<AnalyticsEvent> _pendingEvents = new();
        private readonly Dictionary<string, string> _userProperties = new();
        private readonly AnalyticsNameValidator _validator = new();

        private string _userId;
        private bool _isInitializing;
        private bool _isDisposed;

        public AnalyticsService(AnalyticsSettings settings, List<IAnalyticsProvider> candidates)
        {
            _settings = settings;
            _candidates = candidates;
        }

        public bool IsReady { get; private set; }
        public bool IsDispatching { get; private set; }

        public async UniTask InitializeAsync()
        {
            if (IsReady || _isInitializing)
                return;

            _isInitializing = true;

            if (_settings.IsEnabled)
                await UniTask.WhenAll(_candidates.Select(InitializeProviderAsync));

            if (!_isDisposed)
                Complete();
        }

        public void Dispose()
        {
            _isDisposed = true;
            _providers.Clear();
            _contexts.Clear();
            _pendingEvents.Clear();
        }

        public void Track(string eventName)
            => Track(new AnalyticsEvent(eventName));

        public void Track(AnalyticsEvent analyticsEvent)
        {
            if (_isDisposed || (IsReady && _providers.Count == 0))
                return;

            AppendContext(analyticsEvent);
            _validator.Validate(analyticsEvent);

            if (IsReady)
                Deliver(analyticsEvent);
            else
                Enqueue(analyticsEvent);
        }

        public void AddContext(IAnalyticsContext context)
        {
            if (!_contexts.Contains(context))
                _contexts.Add(context);
        }

        public void RemoveContext(IAnalyticsContext context)
            => _contexts.Remove(context);

        public void SetUserProperty(string name, int value)
            => SetUserProperty(name, value.ToString(CultureInfo.InvariantCulture));

        public void SetUserProperty(string name, bool value)
            => SetUserProperty(name, value ? TrueValue : FalseValue);

        public void SetUserProperty(string name, string value)
        {
            value ??= string.Empty;

            if (_userProperties.TryGetValue(name, out var current) && current == value)
                return;

            _userProperties[name] = value;

            if (IsReady)
                ForEachProvider(provider => provider.SetUserProperty(name, value));
        }

        public void SetUserId(string userId)
        {
            if (_userId == userId)
                return;

            _userId = userId;

            if (IsReady)
                ForEachProvider(provider => provider.SetUserId(userId));
        }

        private async UniTask InitializeProviderAsync(IAnalyticsProvider provider)
        {
            var isInitialized = false;

            try
            {
                isInitialized = await provider.InitializeAsync();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            if (isInitialized)
                _providers.Add(provider);
            else
                Debug.LogWarning($"[Analytics]: {provider.Name} provider failed to initialize.");
        }

        private void Complete()
        {
            _isInitializing = false;
            IsReady = true;

            if (_providers.Count == 0)
            {
                _pendingEvents.Clear();
                return;
            }

            if (!string.IsNullOrEmpty(_userId))
                ForEachProvider(provider => provider.SetUserId(_userId));

            foreach (var property in _userProperties)
                ForEachProvider(provider => provider.SetUserProperty(property.Key, property.Value));

            while (_pendingEvents.Count > 0)
                Deliver(_pendingEvents.Dequeue());
        }

        private void Enqueue(AnalyticsEvent analyticsEvent)
        {
            if (_pendingEvents.Count >= MaxPendingEvents)
                _pendingEvents.Dequeue();

            _pendingEvents.Enqueue(analyticsEvent);
        }

        private void Deliver(AnalyticsEvent analyticsEvent)
        {
            IsDispatching = true;
            ForEachProvider(provider => provider.LogEvent(analyticsEvent));
            IsDispatching = false;
        }

        private void AppendContext(AnalyticsEvent analyticsEvent)
        {
            var context = new AnalyticsEvent(analyticsEvent.Name);

            foreach (var source in _contexts)
                Guard(() => source.AppendParameters(context));

            foreach (var parameter in context.Parameters)
            {
                if (!analyticsEvent.Has(parameter.Name))
                    analyticsEvent.Add(parameter);
            }
        }

        private void ForEachProvider(Action<IAnalyticsProvider> action)
        {
            foreach (var provider in _providers)
                Guard(() => action(provider));
        }

        private static void Guard(Action action)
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
