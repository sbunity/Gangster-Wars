using SBabchuk.Runtime.Services.Contracts;
using UnityEngine;

namespace SBabchuk.Runtime.Gameplay.Cameras
{
    [DisallowMultipleComponent]
    public sealed class CameraBounds : MonoBehaviour, ICameraBounds
    {
        [SerializeField] private Rect _localArea = new(-1f, -1f, 2f, 2f);

        public Rect WorldArea
        {
            get
            {
                var min = transform.TransformPoint(_localArea.min);
                var max = transform.TransformPoint(_localArea.max);
                return Rect.MinMaxRect(
                    Mathf.Min(min.x, max.x),
                    Mathf.Min(min.y, max.y),
                    Mathf.Max(min.x, max.x),
                    Mathf.Max(min.y, max.y));
            }
        }

        private void Reset()
        {
            if (TryFindLargestSpriteArea(out var area))
                _localArea = area;
        }

        private bool TryFindLargestSpriteArea(out Rect area)
        {
            area = default;
            var largest = 0f;

            foreach (var spriteRenderer in GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (spriteRenderer.sprite == null)
                    continue;

                var candidate = ToLocalArea(spriteRenderer);
                var size = candidate.width * candidate.height;
                if (size <= largest)
                    continue;

                largest = size;
                area = candidate;
            }

            return largest > 0f;
        }

        private Rect ToLocalArea(SpriteRenderer spriteRenderer)
        {
            var bounds = spriteRenderer.sprite.bounds;
            var toLocal = transform.worldToLocalMatrix * spriteRenderer.transform.localToWorldMatrix;
            var min = toLocal.MultiplyPoint3x4(bounds.min);
            var max = toLocal.MultiplyPoint3x4(bounds.max);

            return Rect.MinMaxRect(
                Mathf.Min(min.x, max.x),
                Mathf.Min(min.y, max.y),
                Mathf.Max(min.x, max.x),
                Mathf.Max(min.y, max.y));
        }

        private void OnDrawGizmosSelected()
        {
            var area = WorldArea;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(new Vector3(area.center.x, area.center.y, transform.position.z), area.size);
        }
    }
}
