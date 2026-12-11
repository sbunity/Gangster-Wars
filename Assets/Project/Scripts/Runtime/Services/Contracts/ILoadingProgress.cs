using System;
using Cysharp.Threading.Tasks;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILoadingProgress
    {
        void Begin(TimeSpan expectedDuration);
        UniTask CompleteAsync();
    }
}
