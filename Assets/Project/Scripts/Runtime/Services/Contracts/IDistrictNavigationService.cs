using Cysharp.Threading.Tasks;
using SBabchuk.Runtime.Databases.Districts;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface IDistrictNavigationService
    {
        DistrictId SelectedDistrict { get; }
        UniTask OpenAsync(DistrictId district);
    }
}
