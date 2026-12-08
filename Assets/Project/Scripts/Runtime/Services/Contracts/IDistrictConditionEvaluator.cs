using System;
using SBabchuk.Runtime.Databases.Districts;
using SBabchuk.Runtime.Databases.Districts.Conditions;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IDistrictConditionEvaluator
    {
        Type ConditionType { get; }
        bool IsMet(DistrictConfig district, DistrictCompletionCondition condition);
    }
}
