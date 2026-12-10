using UnityEngine;

namespace SBabchuk.Runtime.Services.Contracts
{
    public interface ICameraBounds
    {
        Rect WorldArea { get; }
    }
}
