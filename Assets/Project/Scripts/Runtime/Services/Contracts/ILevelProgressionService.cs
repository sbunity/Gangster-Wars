using System.Collections.Generic;
using SBabchuk.Runtime.Databases.Levels;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILevelProgressionService
    {
        bool IsUnlocked(int levelId);
        bool IsCompleted(int levelId);
        int GetFrontierChapterIndex(IReadOnlyList<ChapterDatabase> chapters);
    }
}
