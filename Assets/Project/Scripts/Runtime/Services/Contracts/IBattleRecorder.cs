using SBabchuk.Runtime.Progress;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IBattleRecorder
    {
        BattleSave Current { get; }

        bool TryTakeInterrupted(out BattleSave battle);
    }
}
