using AhmedabadLife.Player;
using NUnit.Framework;
using UnityEngine;

namespace AhmedabadLife.Tests.EditMode
{
    /// <summary>Pure locomotion/input math: analog speed, deadzone, damping.</summary>
    public class ControlsMathTests
    {
        private const float Slow = 1.4f;
        private const float Walk = 4.2f;
        private const float Run = 7.2f;

        [Test]
        public void AnalogSpeed_NoTiltIsZero()
        {
            Assert.AreEqual(0f, LocomotionMath.AnalogTargetSpeed(0f, true, Slow, Walk, Run), 0.001f);
        }

        [Test]
        public void AnalogSpeed_SmallTiltWalksSlowly()
        {
            float speed = LocomotionMath.AnalogTargetSpeed(0.3f, false, Slow, Walk, Run);
            Assert.Greater(speed, 0f);
            Assert.Less(speed, Walk * 0.6f);
        }

        [Test]
        public void AnalogSpeed_FullTiltWalksNotRuns()
        {
            float speed = LocomotionMath.AnalogTargetSpeed(1f, false, Slow, Walk, Run);
            Assert.AreEqual(Walk, speed, 0.01f);
        }

        [Test]
        public void AnalogSpeed_RunNeedsButtonAndTilt()
        {
            Assert.AreEqual(Run,
                LocomotionMath.AnalogTargetSpeed(1f, true, Slow, Walk, Run), 0.01f);
            // Holding RUN with a tiny tilt must not sprint.
            float tiny = LocomotionMath.AnalogTargetSpeed(0.2f, true, Slow, Walk, Run);
            Assert.Less(tiny, Walk);
        }

        [Test]
        public void Deadzone_RemovesDriftAndRescales()
        {
            Assert.AreEqual(Vector2.zero,
                LocomotionMath.ApplyDeadzone(new Vector2(0.05f, 0f), 0.12f));
            Vector2 full = LocomotionMath.ApplyDeadzone(Vector2.up, 0.12f);
            Assert.AreEqual(1f, full.magnitude, 0.001f);
            Vector2 half = LocomotionMath.ApplyDeadzone(new Vector2(0f, 0.56f), 0.12f);
            Assert.AreEqual(0.5f, half.magnitude, 0.01f);
        }

        [Test]
        public void SmoothSpeed_AcceleratesAndDecelerates()
        {
            float up = LocomotionMath.SmoothSpeed(0f, 4f, 16f, 20f, 0.1f);
            Assert.AreEqual(1.6f, up, 0.001f);
            float down = LocomotionMath.SmoothSpeed(4f, 0f, 16f, 20f, 0.1f);
            Assert.AreEqual(2f, down, 0.001f);
            Assert.AreEqual(4f, LocomotionMath.SmoothSpeed(3.9f, 4f, 16f, 20f, 1f), 0.001f);
        }

        [Test]
        public void PitchClamp_AndJumpVelocity()
        {
            Assert.AreEqual(52f, LocomotionMath.ClampPitch(80f, -12f, 52f), 0.001f);
            Assert.AreEqual(-12f, LocomotionMath.ClampPitch(-40f, -12f, 52f), 0.001f);
            float velocity = LocomotionMath.JumpVelocity(1.05f, -20f);
            Assert.AreEqual(1.05f, velocity * velocity / 40f, 0.01f);
        }

        [Test]
        public void DampFactor_IsFrameRateIndependent()
        {
            float oneStep = LocomotionMath.DampFactor(10f, 1f / 30f);
            float half = LocomotionMath.DampFactor(10f, 1f / 60f);
            float twoSteps = 1f - (1f - half) * (1f - half);
            Assert.AreEqual(oneStep, twoSteps, 0.0001f);
        }
    }
}
