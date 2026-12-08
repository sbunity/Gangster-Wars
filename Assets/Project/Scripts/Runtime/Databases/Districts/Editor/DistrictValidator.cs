using System.Collections.Generic;
using System.Linq;
using SBabchuk.Runtime.Databases.Levels;
using SBabchuk.Runtime.UI.LevelSelect;
using UnityEditor;
using UnityEngine;

namespace SBabchuk.Runtime.Databases.Districts
{
    public static class DistrictValidator
    {
        public static List<string> ValidateDatabase(DistrictDatabase database)
        {
            var problems = new List<string>();
            var districtChapters = new List<ChapterDatabase>();
            var districtIds = new HashSet<DistrictId>();
            var isFirst = true;

            foreach (var district in database.Districts)
            {
                if (district == null)
                {
                    problems.Add("The district list has an empty entry.");
                    continue;
                }

                if (!districtIds.Add(district.Id))
                    problems.Add($"District id {district.Id} is used by more than one district.");

                if (isFirst && district.UnlockMode == DistrictUnlockMode.PreviousDistrictCompleted)
                    problems.Add($"{district.name} is first in the list, so it has no previous district and is always unlocked.");

                isFirst = false;
                problems.AddRange(ValidateDistrict(district));
                districtChapters.AddRange(district.Chapters.Where(chapter => chapter != null));
            }

            foreach (var duplicate in districtChapters.GroupBy(chapter => chapter).Where(group => group.Count() > 1))
                problems.Add($"{duplicate.Key.name} is in more than one district.");

            var levelDatabase = LoadLevelDatabase();
            if (levelDatabase != null)
                ValidateAgainstLevelDatabase(districtChapters, levelDatabase, problems);

            return problems;
        }

        public static List<string> ValidateDistrict(DistrictConfig district)
        {
            var problems = new List<string>();
            ValidateChapters(district, problems);
            ValidateCompletionConditions(district, problems);
            ValidateArt(district, problems);
            return problems;
        }

        private static void ValidateChapters(DistrictConfig district, List<string> problems)
        {
            if (district.Chapters.Count == 0)
            {
                if (district.UnlockMode != DistrictUnlockMode.AlwaysLocked)
                    problems.Add($"{district.name} can unlock but has no chapters, so tapping it does nothing.");

                return;
            }

            if (district.ChapterScrollView.IsEmpty)
            {
                problems.Add($"{district.name} has chapters but no chapter scroll view prefab in a Resources folder.");
                return;
            }

            var prefab = Resources.Load<GameObject>(district.ChapterScrollView.Path);
            var scrollView = prefab != null ? prefab.GetComponent<LevelChapterCarouselController>() : null;
            if (scrollView == null)
            {
                problems.Add($"{district.name}: no chapter scroll view loads from Resources path '{district.ChapterScrollView.Path}'.");
                return;
            }

            if (scrollView.ChapterCount != district.Chapters.Count)
                problems.Add($"{district.name} has {district.Chapters.Count} chapters, its chapter scroll view has {scrollView.ChapterCount} chapter panels.");
        }

        private static void ValidateCompletionConditions(DistrictConfig district, List<string> problems)
        {
            if (district.CompletionConditions.Any(condition => condition == null))
                problems.Add($"{district.name} has an empty completion condition entry; it is ignored.");

            if (district.CompletionConditions.All(condition => condition == null))
                problems.Add($"{district.name} has no completion conditions, so it can never be completed.");
        }

        private static void ValidateArt(DistrictConfig district, List<string> problems)
        {
            if (district.UnlockMode != DistrictUnlockMode.AlwaysLocked && !district.UnlockedArt.IsComplete)
                problems.Add($"{district.name} is missing unlocked art sprites.");

            if (district.UnlockMode != DistrictUnlockMode.AlwaysUnlocked && !district.LockedArt.IsComplete)
                problems.Add($"{district.name} is missing locked art sprites.");
        }

        private static void ValidateAgainstLevelDatabase(List<ChapterDatabase> districtChapters, LevelDatabase levelDatabase, List<string> problems)
        {
            var levelChapters = levelDatabase.Chapters.Where(chapter => chapter != null).ToList();

            foreach (var chapter in levelChapters.Except(districtChapters))
                problems.Add($"{chapter.name} is in the LevelDatabase but in no district, so it cannot be opened.");

            foreach (var chapter in districtChapters.Except(levelChapters))
                problems.Add($"{chapter.name} is in a district but not in the LevelDatabase.");

            var orderInDistricts = districtChapters.Distinct().Where(levelChapters.Contains).ToList();
            var orderInLevels = levelChapters.Where(orderInDistricts.Contains).ToList();
            if (!orderInDistricts.SequenceEqual(orderInLevels))
                problems.Add("The district chapters do not follow the chapter order of the LevelDatabase, which sets the level unlock chain.");
        }

        private static LevelDatabase LoadLevelDatabase()
        {
            var guid = AssetDatabase.FindAssets("t:" + nameof(LevelDatabase)).FirstOrDefault();
            return guid != null ? AssetDatabase.LoadAssetAtPath<LevelDatabase>(AssetDatabase.GUIDToAssetPath(guid)) : null;
        }
    }
}
