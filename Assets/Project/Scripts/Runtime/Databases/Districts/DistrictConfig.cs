using System.Collections.Generic;
using SBabchuk.Runtime.Databases.Districts.Conditions;
using SBabchuk.Runtime.Databases.Levels;
using SBabchuk.Runtime.UI.LevelSelect;
using UnityEngine;

namespace SBabchuk.Runtime.Databases.Districts
{
    [CreateAssetMenu(menuName = "Databases/Create DistrictConfig", fileName = "DistrictConfig")]
    public sealed class DistrictConfig : ScriptableObject
    {
        [SerializeField] private DistrictId _id;
        [SerializeField] private List<ChapterDatabase> _chapters = new();
        [SerializeField] private ResourceReference<LevelChapterCarouselController> _chapterScrollView = new();
        [SerializeField] private DistrictUnlockMode _unlockMode = DistrictUnlockMode.PreviousDistrictCompleted;
        [SerializeReference] private List<DistrictCompletionCondition> _completionConditions = new() { new AllLevelsCompletedCondition() };
        [SerializeField] private DistrictArt _unlockedArt = new();
        [SerializeField] private DistrictArt _lockedArt = new();

        public DistrictId Id => _id;
        public IReadOnlyList<ChapterDatabase> Chapters => _chapters;
        public ResourceReference<LevelChapterCarouselController> ChapterScrollView => _chapterScrollView;
        public DistrictUnlockMode UnlockMode => _unlockMode;
        public IReadOnlyList<DistrictCompletionCondition> CompletionConditions => _completionConditions;
        public DistrictArt UnlockedArt => _unlockedArt;
        public DistrictArt LockedArt => _lockedArt;
        public bool IsPlayable => _chapters.Count > 0 && !_chapterScrollView.IsEmpty;
    }
}
