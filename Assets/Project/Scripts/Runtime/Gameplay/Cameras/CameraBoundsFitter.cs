using SBabchuk.Runtime.Architecture;
using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;
using Zenject;

namespace SBabchuk.Runtime.Gameplay.Cameras
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraBoundsFitter : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _edgeMargin;

        private ICameraBounds _bounds;
        private SignalSubscriptions _signals;
        private Camera _camera;
        private float _maxSize;

        [Inject]
        public void Construct(ICameraBounds bounds, SignalBus signalBus)
        {
            _bounds = bounds;
            _signals = new SignalSubscriptions(signalBus)
                .Add<ScreenResolutionChangedSignal>(Fit);
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _maxSize = _camera.orthographicSize;
        }

        private void OnEnable()
        {
            _signals?.Enable();
            Fit();
        }

        private void OnDisable() => _signals?.Disable();

        private void Fit()
        {
            if (_bounds == null)
                return;

            if (!_camera.orthographic)
            {
                Debug.LogError($"{nameof(CameraBoundsFitter)} supports orthographic cameras only.", this);
                return;
            }

            var size = CalculateSize(_bounds.WorldArea, transform.position, _camera.aspect);
            if (size <= 0f)
            {
                Debug.LogWarning($"{nameof(CameraBoundsFitter)}: the camera is outside its bounds; the size is left as is.", this);
                return;
            }

            _camera.orthographicSize = size;
        }

        private float CalculateSize(Rect area, Vector2 center, float aspect)
        {
            var halfWidth = Mathf.Min(center.x - area.xMin, area.xMax - center.x) - _edgeMargin;
            var halfHeight = Mathf.Min(center.y - area.yMin, area.yMax - center.y) - _edgeMargin;
            return Mathf.Min(_maxSize, halfHeight, halfWidth / aspect);
        }
    }
}
