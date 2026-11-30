using System;
using UnityEngine;

namespace SBabchuk.Runtime.UI
{
    public sealed class WorldTapDetector
    {
        private const int NoFinger = -1;

        private readonly GameObject _target;
        private readonly Action _tapped;
        private int _pressedFinger = NoFinger;

        public WorldTapDetector(GameObject target, Action tapped)
        {
            _target = target;
            _tapped = tapped;
        }

        public void Enable()
        {
            EasyTouch.On_TouchStart += OnTouchStart;
            EasyTouch.On_TouchUp += OnTouchUp;
            EasyTouch.On_UIElementTouchUp += OnUIElementTouchUp;
        }

        public void Disable()
        {
            EasyTouch.On_TouchStart -= OnTouchStart;
            EasyTouch.On_TouchUp -= OnTouchUp;
            EasyTouch.On_UIElementTouchUp -= OnUIElementTouchUp;
            _pressedFinger = NoFinger;
        }

        private void OnTouchStart(Gesture gesture)
        {
            if (gesture.pickedObject == _target)
                _pressedFinger = gesture.fingerIndex;
        }

        private void OnTouchUp(Gesture gesture)
        {
            if (Release(gesture) && gesture.pickedObject == _target)
                _tapped();
        }

        private void OnUIElementTouchUp(Gesture gesture) => Release(gesture);

        private bool Release(Gesture gesture)
        {
            if (gesture.fingerIndex != _pressedFinger)
                return false;

            _pressedFinger = NoFinger;
            return true;
        }
    }
}
