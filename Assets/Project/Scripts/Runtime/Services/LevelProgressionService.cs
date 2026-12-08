using System.Collections.Generic;
using SBabchuk.Runtime.Databases.Levels;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services
{
    public sealed class LevelProgressionService : ILevelProgressionService
    {
        private const int NoChapter = -1;

        private readonly IAssetProvider _assetProvider;
        private readonly IPlayerProgressService _progressService;

        public LevelProgressionService(IAssetProvider assetProvider, IPlayerProgressService progressService)
        {
            _assetProvider = assetProvider;
            _progressService = progressService;
        }

        public bool IsUnlocked(int levelId)
        {
            var levelDatabase = _assetProvider.LevelDatabase;
            if (levelDatabase.GetLevel(levelId) == null)
                return false;

            return !levelDatabase.TryGetPreviousLevelId(levelId, out var previousLevelId) || IsCompleted(previousLevelId);
        }

        public bool IsCompleted(int levelId)
            => _progressService.GetLevelShortInfo(levelId)?.IsCompleted == mySwitch.On;

        public int GetFrontierChapterIndex(IReadOnlyList<ChapterDatabase> chapters)
        {
            var frontierChapter = NoChapter;
            var lastUnlockedChapter = NoChapter;

            for (var i = 0; i < chapters.Count; i++)
            {
                var levels = chapters[i]?.Levels;
                if (levels == null)
                    continue;

                foreach (var level in levels)
                {
                    if (level == null || !IsUnlocked(level.Id))
                        continue;

                    lastUnlockedChapter = i;
                    if (!IsCompleted(level.Id))
                        frontierChapter = i;
                }
            }

            if (frontierChapter != NoChapter)
                return frontierChapter;

            return lastUnlockedChapter != NoChapter ? lastUnlockedChapter : 0;
        }
    }
}
