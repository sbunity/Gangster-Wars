using SBabchuk.Runtime.Databases.Districts;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IDistrictProgressService
    {
        bool IsUnlocked(DistrictId district);
        bool IsCompleted(DistrictId district);
    }
}
