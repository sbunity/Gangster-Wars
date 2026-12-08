using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Databases.Districts.Conditions;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services.DistrictConditions
{
    public sealed class AllLevelsCompletedEvaluator : DistrictConditionEvaluator<AllLevelsCompletedCondition>
    {
        private readonly ILevelProgressionService _levelProgression;

        public AllLevelsCompletedEvaluator(ILevelProgressionService levelProgression)
        {
            _levelProgression = levelProgression;
        }

        protected override bool Evaluate(DistrictConfig district, AllLevelsCompletedCondition condition)
        {
            var hasLevels = false;

            foreach (var chapter in district.Chapters)
            {
                if (chapter?.Levels == null)
                    continue;

                foreach (var level in chapter.Levels)
                {
                    if (level == null)
                        continue;

                    if (!_levelProgression.IsCompleted(level.Id))
                        return false;

                    hasLevels = true;
                }
            }

            return hasLevels;
        }
    }
}
