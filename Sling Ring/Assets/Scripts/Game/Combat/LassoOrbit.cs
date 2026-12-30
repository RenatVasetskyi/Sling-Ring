using Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    ///     The numbers behind a spun enemy: how charged the throw is, how fast and how far out the enemy orbits, and
    ///     which way it flies when released. Pure state and math — it is handed the elapsed time and positions and
    ///     never touches the scene, so the feel of the lasso can be unit-tested.
    /// </summary>
    public sealed class LassoOrbit
    {
        private const float MinDuration = 0.01f;
        private const float MinWeight = 0.1f;

        private float _angle;
        private float _blockedTimer;
        private float _chargeTimer;
        private SlingshotData _data;
        private Vector3 _lastBodyPosition;

        /// <summary>0 on a fresh grab, 1 when fully wound up.</summary>
        public float Charge => Mathf.Clamp01(_chargeTimer / Mathf.Max(_data.ChargeDuration, MinDuration));

        /// <summary>Degrees per second.</summary>
        public float Speed { get; private set; }

        public void Initialize(SlingshotData data)
        {
            _data = data;
        }

        /// <summary>Starts from where the enemy already stands, so the grab never teleports it around the player.</summary>
        public void Begin(Vector3 directionToBody, float weight)
        {
            _angle = Vector3.SignedAngle(Vector3.forward, directionToBody, Vector3.up);
            Speed = _data.HoldAngularSpeed * GetWeightFactor(weight);
        }

        public void StartSpin(Vector3 bodyPosition)
        {
            _chargeTimer = 0f;
            _blockedTimer = 0f;
            _lastBodyPosition = bodyPosition;
        }

        public void ResetCharge()
        {
            _chargeTimer = 0f;
        }

        public void Tick(float weight, float deltaTime)
        {
            _chargeTimer = Mathf.Min(_chargeTimer + deltaTime, _data.ChargeDuration);

            float weightFactor = GetWeightFactor(weight);
            float targetSpeed = Mathf.Lerp(_data.HoldAngularSpeed, _data.MaxHoldAngularSpeed, EasedCharge()) *
                                weightFactor;
            Speed = Mathf.MoveTowards(Speed, targetSpeed, _data.SpinAcceleration * weightFactor * deltaTime);
            _angle += Speed * deltaTime;
        }

        // The orbit widens with charge, like a rubber band winding up.
        public Vector3 GetHoldPosition(Vector3 center)
        {
            float radius = Mathf.Lerp(_data.HoldRadiusStart, _data.HoldRadius, Charge);
            return center + Vector3.up * _data.HoldHeight + GetOutwardDirection() * radius;
        }

        /// <summary>Along the tangent of the orbit, pressed down so the thrown enemy skims the arena floor.</summary>
        public Vector3 GetLaunchVelocity(float forceMultiplier)
        {
            float charge = EasedCharge();
            float force = _data.LaunchForce * forceMultiplier *
                          Mathf.Lerp(_data.MinChargeLaunchMultiplier, _data.MaxChargeLaunchMultiplier, charge);
            Vector3 velocity = Vector3.Cross(Vector3.up, GetOutwardDirection()) * force;
            velocity.y = -_data.LaunchDownwardVelocity *
                         Mathf.Lerp(1f, _data.LaunchDownwardMaxChargeMultiplier, charge);
            return velocity;
        }

        /// <summary>
        ///     True once the enemy has been stuck on geometry for long enough to snap the rope. It compares the
        ///     distance travelled with the distance the spin should have covered; comparing positions fails, because
        ///     the hold point keeps sweeping past a stuck body.
        /// </summary>
        public bool IsBlocked(Vector3 bodyPosition, float deltaTime)
        {
            float moved = Vector3.Distance(bodyPosition, _lastBodyPosition);
            float expected = Mathf.Abs(Speed) * Mathf.Deg2Rad * _data.HoldRadius * deltaTime;
            _lastBodyPosition = bodyPosition;

            if (moved < expected * _data.SpinBlockedMoveFraction)
                _blockedTimer += deltaTime;
            else
                _blockedTimer = 0f;

            return _blockedTimer >= _data.SpinBlockedBreakTime;
        }

        private float EasedCharge()
        {
            return Mathf.SmoothStep(0f, 1f, Charge);
        }

        private Vector3 GetOutwardDirection()
        {
            return Quaternion.Euler(0f, _angle, 0f) * Vector3.forward;
        }

        private float GetWeightFactor(float weight)
        {
            return Mathf.Clamp(1f / Mathf.Max(MinWeight, weight), _data.WeightFactorMin, _data.WeightFactorMax);
        }
    }
}
