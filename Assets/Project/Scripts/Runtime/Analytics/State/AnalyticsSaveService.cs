using System;
using SBabchuk.Runtime.Progress;
using SBabchuk.Runtime.Services.Contracts;
using Zenject;

namespace SBabchuk.Runtime.Analytics
{
    public sealed class AnalyticsSaveService : IAnalyticsSaveService, IInitializable, IDisposable
    {
        private readonly IPlayerProgressRepository _repository;
        private readonly IApplicationLifecycle _lifecycle;

        public AnalyticsSaveService(IPlayerProgressRepository repository, IApplicationLifecycle lifecycle)
        {
            _repository = repository;
            _lifecycle = lifecycle;
        }

        public bool IsLoaded => _repository.IsLoaded;
        public AnalyticsSave Data => _repository.Progress.Analytics;

        public void Initialize()
        {
            _lifecycle.Paused += Save;
            _lifecycle.Quitting += Save;
        }

        public void Dispose()
        {
            _lifecycle.Paused -= Save;
            _lifecycle.Quitting -= Save;
        }

        public void Save()
        {
            if (IsLoaded)
                _repository.Save();
        }
    }
}
