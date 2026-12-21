using UnityEngine;
using UnityEngine.InputSystem;

namespace Geidai.Common.Config.MarchExpo
{
    /// <summary>
    /// Player Settings が Input System 専用のため、旧 UnityEngine.Input は使わない。
    /// </summary>
    public static class MarchExpoInputActivity
    {
        public static bool HadUserInputThisFrame()
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                var touch = touchscreen.primaryTouch;
                if (touch.press.wasPressedThisFrame || touch.press.isPressed)
                    return true;
                if (touch.delta.ReadValue().sqrMagnitude > 0.01f)
                    return true;
            }

            var mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
                    return true;
                if (mouse.delta.ReadValue().sqrMagnitude > 0.01f)
                    return true;
            }

            var keyboard = Keyboard.current;
            return keyboard != null && keyboard.anyKey.wasPressedThisFrame;
        }
    }
}