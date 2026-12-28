
using System;
using AhmedabadLife.Core;
using UnityEngine;

namespace AhmedabadLife.Input
{
    /// <summary>
    /// One place that gameplay reads input from. On-screen controls
    /// (VirtualJoystick, TouchLookArea, MobileButton) write into it;
    /// keyboard/mouse act as an Editor fallback so the game is testable
    /// on PC. Requires Active Input Handling = Both (legacy Input API).
    /// Gameplay code should never read UnityEngine.Input directly.
    /// </summary>
    public class MobileInputManager : SingletonMonoBehaviour<MobileInputManager>
    {
        /// <summary>Movement axis, x = strafe, y = forward, magnitude 0..1.</summary>
        public Vector2 MoveAxis { get; private set; }

        public bool RunHeld { get; private set; }

        public event Action JumpPressed;
        public event Action InteractPressed;

        private Vector2 _joystickAxis;
        private Vector2 _lookDelta;
        private bool _runButtonHeld;

        public void SetJoystickAxis(Vector2 axis)
        {
            _joystickAxis = Vector2.ClampMagnitude(axis, 1f);
        }

        public void AddLookDelta(Vector2 delta)
        {
            _lookDelta += delta;
        }

        /// <summary>Returns the look movement since the last call and clears it.</summary>
        public Vector2 ConsumeLookDelta()
        {
            Vector2 result = _lookDelta;
            _lookDelta = Vector2.zero;
            return result;
        }

        public void PressJump()
        {
            JumpPressed?.Invoke();
        }

        public void PressInteract()
        {
            InteractPressed?.Invoke();
        }

        public void SetRunHeld(bool held)
        {
            _runButtonHeld = held;
        }

        private void Update()
        {
            Vector2 keyboardAxis = new Vector2(
                UnityEngine.Input.GetAxisRaw("Horizontal"),
                UnityEngine.Input.GetAxisRaw("Vertical"));

            MoveAxis = _joystickAxis.sqrMagnitude > 0.001f
                ? _joystickAxis
                : Vector2.ClampMagnitude(keyboardAxis, 1f);

            RunHeld = _runButtonHeld
                      || UnityEngine.Input.GetKey(KeyCode.LeftShift)
                      || UnityEngine.Input.GetKey(KeyCode.RightShift);

            if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
            {
                PressJump();
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.E) || UnityEngine.Input.GetKeyDown(KeyCode.F))
            {
                PressInteract();
            }

            // Editor fallback: hold the right mouse button and move to look around.
            if (UnityEngine.Input.GetMouseButton(1))
            {
                AddLookDelta(new Vector2(
                    UnityEngine.Input.GetAxis("Mouse X"),
                    UnityEngine.Input.GetAxis("Mouse Y")) * 8f);
            }
        }
    }
}
