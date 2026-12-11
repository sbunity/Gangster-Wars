using Cysharp.Threading.Tasks;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ILoadingScreen
    {
        bool IsVisible { get; }
        ILoadingProgress Progress { get; }
        void ShowInstantly();
        UniTask ShowAsync();
        UniTask HideAsync();
    }
}
