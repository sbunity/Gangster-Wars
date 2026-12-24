using System;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IApplicationLifecycle
    {
        event Action Paused;
        event Action Resumed;
        event Action Quitting;
    }
}
