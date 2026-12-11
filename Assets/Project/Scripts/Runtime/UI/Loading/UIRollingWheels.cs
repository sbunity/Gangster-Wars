using UnityEngine;

namespace SBabchuk.Runtime.UI.Loading
{
    public sealed class UIRollingWheels : MonoBehaviour
    {
        [SerializeField]
        private RectTransform _road;

        [SerializeField]
        private RectTransform[] _wheels;

        private float _previousRoadAngle;

        private void OnEnable() => _previousRoadAngle = _road.localEulerAngles.z;

        private void LateUpdate()
        {
            var roadAngle = _road.localEulerAngles.z;
            var roadDelta = Mathf.DeltaAngle(_previousRoadAngle, roadAngle);
            _previousRoadAngle = roadAngle;

            if (Mathf.Approximately(roadDelta, 0f))
                return;

            var roadCenter = _road.position;
            foreach (var wheel in _wheels)
                Roll(wheel, roadCenter, roadDelta);
        }

        private static void Roll(RectTransform wheel, Vector3 roadCenter, float roadDelta)
        {
            var radius = wheel.rect.width * 0.5f * wheel.lossyScale.x;
            if (radius <= 0f)
                return;

            var contactDistance = Vector3.Distance(wheel.position, roadCenter) - radius;
            wheel.Rotate(0f, 0f, -roadDelta * contactDistance / radius);
        }
    }
}
