using UnityEngine;

namespace SBabchuk.Runtime.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class UIScaleToFit : MonoBehaviour
    {
        private enum FitMode
        {
            Cover,
            Contain
        }

        private static readonly Vector2 Center = new(0.5f, 0.5f);

        [SerializeField]
        private Vector2 _designSize = new(3000f, 1500f);

        [SerializeField]
        private FitMode _mode = FitMode.Cover;

        private RectTransform _rect;
        private Vector2 _appliedParentSize;
        private bool _dirty = true;

        private void OnEnable()
        {
            _dirty = true;
            Apply();
        }

        private void OnValidate() => _dirty = true;

        private void LateUpdate() => Apply();

        private void Apply()
        {
            if (_rect == null)
                _rect = (RectTransform)transform;

            if (_rect.parent is not RectTransform parent)
                return;

            var parentSize = parent.rect.size;
            if (parentSize.x <= 0f || parentSize.y <= 0f || _designSize.x <= 0f || _designSize.y <= 0f)
                return;

            if (!_dirty && parentSize == _appliedParentSize)
                return;

            _dirty = false;
            _appliedParentSize = parentSize;

            var widthScale = parentSize.x / _designSize.x;
            var heightScale = parentSize.y / _designSize.y;
            var scale = _mode == FitMode.Cover ? Mathf.Max(widthScale, heightScale) : Mathf.Min(widthScale, heightScale);

            _rect.anchorMin = Center;
            _rect.anchorMax = Center;
            _rect.anchoredPosition = Vector2.zero;
            _rect.sizeDelta = _designSize;
            _rect.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
