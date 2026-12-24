using System;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IGameScreenService
    {
        event Action<GameScreen> Changed;

        GameScreen Current { get; }
    }
}
