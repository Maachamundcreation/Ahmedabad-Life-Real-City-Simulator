using UnityEngine;

namespace AhmedabadLife.Player
{
    /// <summary>
    /// Procedural animation for PlayerCharacterModel — no Animator clips or
    /// external assets. Idle breathing, walk/run swing cycles, turning lean,
    /// jump/fall pose and landing squash, blended smoothly by speed. The
    /// cycle phase advances with distance travelled so feet do not slide.
    /// PlayerController feeds it via SetLocomotion every frame.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacterModel))]
    public class PlayerCharacterAnimator : MonoBehaviour
    {
        private PlayerCharacterModel _model;
        private float _speed;
        private float _displaySpeed;
        private float _turnRate;          // degrees/second, smoothed
        private bool _grounded = true;
        private bool _wasGrounded = true;
        private float _verticalVelocity;
        private float _phase;
        private float _airBlend;
        private float _landSquash;
        private Vector3 _hipsBasePosition;

        public void SetLocomotion(float speed, bool grounded, float turnRateDegrees, float verticalVelocity)
        {
            _speed = Mathf.Max(0f, speed);
            _grounded = grounded;
            _verticalVelocity = verticalVelocity;
            _turnRate = Mathf.Lerp(_turnRate, turnRateDegrees,
                LocomotionMath.DampFactor(8f, Time.deltaTime));
        }

        private void Awake()
        {
            _model = GetComponent<PlayerCharacterModel>();
            _model.EnsureBuilt();
            _hipsBasePosition = _model.Hips.localPosition;
        }

        private void LateUpdate()
        {
            if (_model == null || !_model.IsBuilt)
            {
                return;
            }

            float dt = Time.deltaTime;
            _displaySpeed = Mathf.Lerp(_displaySpeed, _speed,
                LocomotionMath.DampFactor(10f, dt));

            // Landing squash when touching down with downward speed.
            if (_grounded && !_wasGrounded && _verticalVelocity < 1f)
            {
                _landSquash = 1f;
            }

            _wasGrounded = _grounded;
            _landSquash = Mathf.MoveTowards(_landSquash, 0f, dt * 5f);
            _airBlend = Mathf.Lerp(_airBlend, _grounded ? 0f : 1f,
                LocomotionMath.DampFactor(10f, dt));

            float walkBlend = Mathf.Clamp01(_displaySpeed / 2.2f);
            float runBlend = Mathf.Clamp01((_displaySpeed - 4.4f) / 2.4f);
            float idleBlend = 1f - walkBlend;

            // Phase from distance: stride length grows when running.
            float stride = Mathf.Lerp(1.15f, 2.1f, runBlend);
            if (_grounded)
            {
                _phase += _displaySpeed * dt / stride * Mathf.PI;
            }

            float swing = Mathf.Sin(_phase);
            float swingOpposite = Mathf.Sin(_phase + Mathf.PI);
            float armAmplitude = Mathf.Lerp(14f, 38f, walkBlend) + runBlend * 22f;
            float legAmplitude = Mathf.Lerp(10f, 34f, walkBlend) + runBlend * 20f;
            float time = Time.time;

            // Hips bob + idle breathing + landing squash.
            float bob = Mathf.Abs(Mathf.Cos(_phase)) * 0.045f * walkBlend
                        + Mathf.Sin(time * 1.8f) * 0.012f * idleBlend;
            float squash = 1f - _landSquash * 0.14f;
            _model.Hips.localPosition = _hipsBasePosition + Vector3.up * (bob - _landSquash * 0.07f);
            _model.Hips.localScale = new Vector3(1f + _landSquash * 0.08f, squash, 1f + _landSquash * 0.08f);

            float turnLean = Mathf.Clamp(-_turnRate * 0.045f, -14f, 14f) * walkBlend;
            _model.Hips.localRotation = Quaternion.Euler(0f, swing * 4f * walkBlend, turnLean * 0.5f);

            // Torso: forward lean grows with speed, counter-rotation, turn lean.
            float lean = 2f + walkBlend * 5f + runBlend * 9f;
            _model.Torso.localRotation = Quaternion.Euler(
                lean, -swing * 6f * walkBlend, turnLean);
            _model.Head.localRotation = Quaternion.Euler(
                -lean * 0.55f + Mathf.Sin(time * 1.8f) * 1.5f * idleBlend,
                swing * 3f * walkBlend, -turnLean * 0.4f);

            PoseArm(_model.LeftShoulder, _model.LeftElbow, -1f,
                swingOpposite * armAmplitude, idleBlend, time, 0f);
            PoseArm(_model.RightShoulder, _model.RightElbow, 1f,
                swing * armAmplitude, idleBlend, time, 1.7f);
            PoseLeg(_model.LeftHip, _model.LeftKnee, swing * legAmplitude, walkBlend, runBlend);
            PoseLeg(_model.RightHip, _model.RightKnee, swingOpposite * legAmplitude, walkBlend, runBlend);

            if (_airBlend > 0.01f)
            {
                PoseAirborne();
            }
        }

        private void PoseArm(Transform shoulder, Transform elbow, float side,
            float swingDegrees, float idleBlend, float time, float timeOffset)
        {
            float idleSway = Mathf.Sin(time * 1.8f + timeOffset) * 3f * idleBlend;
            // Arms hang slightly away from the body (Z), swing on X.
            shoulder.localRotation = Quaternion.Euler(
                swingDegrees + idleSway, 0f, side * 7f);
            float bend = -18f - Mathf.Max(0f, swingDegrees) * 0.7f;
            elbow.localRotation = Quaternion.Euler(bend, 0f, 0f);
        }

        private void PoseLeg(Transform hip, Transform knee,
            float swingDegrees, float walkBlend, float runBlend)
        {
            hip.localRotation = Quaternion.Euler(swingDegrees, 0f, 0f);
            // Knee bends most while the leg swings forward through the air.
            float kneeBend = walkBlend * (12f + Mathf.Max(0f, -swingDegrees) * (0.9f + runBlend * 0.9f));
            knee.localRotation = Quaternion.Euler(kneeBend, 0f, 0f);
        }

        private void PoseAirborne()
        {
            // Arms out/up, legs tucked — blended over the ground pose.
            float t = _airBlend;
            _model.LeftShoulder.localRotation = Quaternion.Slerp(
                _model.LeftShoulder.localRotation, Quaternion.Euler(-35f, 0f, -55f), t);
            _model.RightShoulder.localRotation = Quaternion.Slerp(
                _model.RightShoulder.localRotation, Quaternion.Euler(-35f, 0f, 55f), t);
            _model.LeftElbow.localRotation = Quaternion.Slerp(
                _model.LeftElbow.localRotation, Quaternion.Euler(-35f, 0f, 0f), t);
            _model.RightElbow.localRotation = Quaternion.Slerp(
                _model.RightElbow.localRotation, Quaternion.Euler(-35f, 0f, 0f), t);
            _model.LeftHip.localRotation = Quaternion.Slerp(
                _model.LeftHip.localRotation, Quaternion.Euler(-28f, 0f, 0f), t);
            _model.RightHip.localRotation = Quaternion.Slerp(
                _model.RightHip.localRotation, Quaternion.Euler(14f, 0f, 0f), t);
            _model.LeftKnee.localRotation = Quaternion.Slerp(
                _model.LeftKnee.localRotation, Quaternion.Euler(55f, 0f, 0f), t);
            _model.RightKnee.localRotation = Quaternion.Slerp(
                _model.RightKnee.localRotation, Quaternion.Euler(30f, 0f, 0f), t);
            _model.Torso.localRotation = Quaternion.Slerp(
                _model.Torso.localRotation, Quaternion.Euler(6f, 0f, 0f), t);
        }
    }
}
