using System;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Databases.Districts.Conditions;
using SBabchuk.Runtime.Services.Contracts;

namespace SBabchuk.Runtime.Services.DistrictConditions
{
    public abstract class DistrictConditionEvaluator<TCondition> : IDistrictConditionEvaluator
        where TCondition : DistrictCompletionCondition
    {
        public Type ConditionType => typeof(TCondition);

        public bool IsMet(DistrictConfig district, DistrictCompletionCondition condition)
            => Evaluate(district, (TCondition)condition);

        protected abstract bool Evaluate(DistrictConfig district, TCondition condition);
    }
}
