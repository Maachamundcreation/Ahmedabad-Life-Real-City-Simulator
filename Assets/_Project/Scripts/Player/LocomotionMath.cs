using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Pure locomotion/input math shared by the player, joystick and camera.
    /// Kept free of scene objects so EditMode tests can verify the feel
    /// numbers (analog speed, deadzone, pitch clamp, damping) directly.
    /// </summary>
    public static class LocomotionMath
    {
        /// <summary>
        /// Analog target speed from joystick magnitude (0..1). A small tilt
        /// walks slowly, full tilt walks at walkSpeed, and holding RUN with
        /// a meaningful tilt runs. Running never triggers from tilt alone —
        /// the dedicated RUN button is the one clear scheme.
        /// </summary>
        public static float AnalogTargetSpeed(float magnitude, bool runHeld,
            float slowWalkSpeed, float walkSpeed, float runSpeed)
        {
            magnitude = Mathf.Clamp01(magnitude);
            if (magnitude <= 0.01f)
            {
                return 0f;
            }

            if (runHeld && magnitude > 0.35f)
            {
                return runSpeed * Mathf.Clamp(magnitude, 0.65f, 1f);
            }

            // 0..0.55 tilt: slow walk ramping up; 0.55..1: up to full walk.
            float t = Mathf.InverseLerp(0.05f, 1f, magnitude);
            return Mathf.Lerp(slowWalkSpeed, walkSpeed, t) * Mathf.Clamp(magnitude * 1.6f, 0.35f, 1f);
        }

        /// <summary>Moves current speed toward target with separate accel/decel rates.</summary>
        public static float SmoothSpeed(float current, float target,
            float acceleration, float deceleration, float deltaTime)
        {
            float rate = target > current ? acceleration : deceleration;
            return Mathf.MoveTowards(current, target, rate * Mathf.Max(0f, deltaTime));
        }

        /// <summary>
        /// Applies a radial deadzone and rescales the remaining range to
        /// 0..1 so small thumb drift does not move the player and full
        /// tilt still reaches exactly 1.
        /// </summary>
        public static Vector2 ApplyDeadzone(Vector2 axis, float deadzone)
        {
            float magnitude = axis.magnitude;
            if (magnitude <= deadzone || magnitude <= 0.0001f)
            {
                return Vector2.zero;
            }

            float scaled = Mathf.Clamp01((magnitude - deadzone) / (1f - deadzone));
            return axis / magnitude * scaled;
        }

        public static float ClampPitch(float pitch, float minPitch, float maxPitch)
        {
            return Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        /// <summary>
        /// Frame-rate independent exponential damping factor for
        /// value = Lerp(value, target, DampFactor(rate, dt)).
        /// </summary>
        public static float DampFactor(float rate, float deltaTime)
        {
            return 1f - Mathf.Exp(-Mathf.Max(0f, rate) * Mathf.Max(0f, deltaTime));
        }

        /// <summary>Jump launch velocity for a desired jump height.</summary>
        public static float JumpVelocity(float jumpHeight, float gravity)
        {
            return Mathf.Sqrt(Mathf.Max(0f, jumpHeight) * -2f * gravity);
        }
    }
}
