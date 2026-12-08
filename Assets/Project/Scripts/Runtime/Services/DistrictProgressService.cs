using System;
using System.Collections.Generic;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Databases.Districts.Conditions;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services
{
    public sealed class DistrictProgressService : IDistrictProgressService
    {
        private readonly DistrictDatabase _districts;
        private readonly Dictionary<Type, IDistrictConditionEvaluator> _evaluators = new();

        public DistrictProgressService(DistrictDatabase districts, List<IDistrictConditionEvaluator> evaluators)
        {
            _districts = districts;
            foreach (var evaluator in evaluators)
                _evaluators.Add(evaluator.ConditionType, evaluator);
        }

        public bool IsUnlocked(DistrictId id)
        {
            var district = _districts.GetDistrict(id);
            return district != null && IsUnlocked(district);
        }

        public bool IsCompleted(DistrictId id)
        {
            var district = _districts.GetDistrict(id);
            return district != null && IsCompleted(district);
        }

        private bool IsUnlocked(DistrictConfig district)
            => district.UnlockMode switch
            {
                DistrictUnlockMode.AlwaysUnlocked => true,
                DistrictUnlockMode.PreviousDistrictCompleted => IsPreviousDistrictCompleted(district),
                _ => false,
            };

        private bool IsPreviousDistrictCompleted(DistrictConfig district)
            => !_districts.TryGetPreviousDistrict(district, out var previous) || IsCompleted(previous);

        private bool IsCompleted(DistrictConfig district)
        {
            var hasConditions = false;

            foreach (var condition in district.CompletionConditions)
            {
                if (condition == null)
                    continue;

                if (!GetEvaluator(condition).IsMet(district, condition))
                    return false;

                hasConditions = true;
            }

            return hasConditions;
        }

        private IDistrictConditionEvaluator GetEvaluator(DistrictCompletionCondition condition)
        {
            if (_evaluators.TryGetValue(condition.GetType(), out var evaluator))
                return evaluator;

            throw new InvalidOperationException($"No {nameof(IDistrictConditionEvaluator)} is bound for {condition.GetType().Name}; bind one in DistrictsInstaller.");
        }
    }
}
