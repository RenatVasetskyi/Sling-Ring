using Data;
using Game.Combat;
using NUnit.Framework;
using UnityEngine;

namespace SlingRing.Tests.EditMode.Combat
{
    /// <summary>
    ///     EditMode unit tests for <see cref="LassoOrbit" />: charge, spin speed, the hold point, the launch velocity
    ///     and the blocked-by-a-wall check. The numbers are round so every expected value can be worked out by hand.
    /// </summary>
    [TestFixture]
    public class LassoOrbitTests
    {
        private const float NormalWeight = 1f;
        private const float Tolerance = 1e-3f;

        private SlingshotData _data;
        private LassoOrbit _orbit;

        [SetUp]
        public void CreateOrbit()
        {
            _data = new SlingshotData
            {
                ChargeDuration = 2f,
                HoldAngularSpeed = 100f,
                MaxHoldAngularSpeed = 300f,
                SpinAcceleration = 50f,
                HoldRadiusStart = 1f,
                HoldRadius = 2f,
                HoldHeight = 0.5f,
                LaunchForce = 10f,
                MinChargeLaunchMultiplier = 0.2f,
                MaxChargeLaunchMultiplier = 1.5f,
                LaunchDownwardVelocity = 4f,
                LaunchDownwardMaxChargeMultiplier = 1.25f,
                WeightFactorMin = 0.5f,
                WeightFactorMax = 2f,
                SpinBlockedMoveFraction = 0.5f,
                SpinBlockedBreakTime = 0.2f
            };
            _orbit = new LassoOrbit();
            _orbit.Initialize(_data);
        }

        [Test]
        public void Tick_HalfTheChargeDuration_ChargesHalfway()
        {
            _orbit.Tick(NormalWeight, 1f);

            Assert.That(_orbit.Charge, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Tick_LongerThanTheChargeDuration_StopsAtFullCharge()
        {
            _orbit.Tick(NormalWeight, 10f);

            Assert.That(_orbit.Charge, Is.EqualTo(1f));
        }

        [Test]
        public void Tick_AcceleratesByTheConfiguredRate()
        {
            _orbit.Begin(Vector3.forward, NormalWeight);

            _orbit.Tick(NormalWeight, 1f);

            Assert.That(_orbit.Speed, Is.EqualTo(150f).Within(Tolerance));
        }

        [Test]
        public void Tick_NeverSpinsFasterThanTheMaximum()
        {
            _orbit.Begin(Vector3.forward, NormalWeight);

            for (int i = 0; i < 100; i++)
                _orbit.Tick(NormalWeight, 0.5f);

            Assert.That(_orbit.Speed, Is.EqualTo(300f).Within(Tolerance));
        }

        [TestCase(2f, 50f)]
        [TestCase(100f, 50f, Description = "Clamped by WeightFactorMin")]
        [TestCase(0.5f, 200f)]
        [TestCase(0f, 200f, Description = "Weightless is clamped by WeightFactorMax, not divided by zero")]
        public void Begin_HeavierEnemy_StartsSlower(float weight, float expectedSpeed)
        {
            _orbit.Begin(Vector3.forward, weight);

            Assert.That(_orbit.Speed, Is.EqualTo(expectedSpeed).Within(Tolerance));
        }

        [Test]
        public void GetHoldPosition_FreshGrab_StaysOnTheEnemysSide()
        {
            Vector3 center = new(10f, 0f, 10f);
            _orbit.Begin(Vector3.right, NormalWeight);

            Vector3 hold = _orbit.GetHoldPosition(center);

            AssertClose(hold, new Vector3(11f, 0.5f, 10f));
        }

        [Test]
        public void GetHoldPosition_FullCharge_WidensToTheFullRadius()
        {
            _orbit.Begin(Vector3.forward, NormalWeight);
            _orbit.Tick(NormalWeight, 10f);

            Vector3 hold = _orbit.GetHoldPosition(Vector3.zero);
            hold.y = 0f;

            Assert.That(hold.magnitude, Is.EqualTo(2f).Within(Tolerance));
        }

        [Test]
        public void GetLaunchVelocity_NoCharge_FliesAlongTheTangentAtMinimumForce()
        {
            _orbit.Begin(Vector3.forward, NormalWeight);

            Vector3 velocity = _orbit.GetLaunchVelocity(1f);

            // Outward is +Z, so the tangent of a clockwise spin is +X: 10 * 0.2.
            AssertClose(velocity, new Vector3(2f, -4f, 0f));
        }

        [Test]
        public void GetLaunchVelocity_FullCharge_UsesTheMaximumForce()
        {
            _orbit.Begin(Vector3.forward, NormalWeight);
            _orbit.Tick(NormalWeight, 10f);

            Vector3 velocity = _orbit.GetLaunchVelocity(2f);
            float planarSpeed = new Vector2(velocity.x, velocity.z).magnitude;

            Assert.That(planarSpeed, Is.EqualTo(30f).Within(Tolerance));
            Assert.That(velocity.y, Is.EqualTo(-5f).Within(Tolerance));
        }

        [Test]
        public void ResetCharge_AfterSpinning_DropsTheChargeToZero()
        {
            _orbit.Tick(NormalWeight, 1f);

            _orbit.ResetCharge();

            Assert.That(_orbit.Charge, Is.Zero);
        }

        [Test]
        public void IsBlocked_StuckForTheBreakTime_ReturnsTrue()
        {
            BeginSpinAt(Vector3.zero);

            Assert.That(_orbit.IsBlocked(Vector3.zero, 0.15f), Is.False);
            Assert.That(_orbit.IsBlocked(Vector3.zero, 0.15f), Is.True);
        }

        [Test]
        public void IsBlocked_EnemyBreaksFree_StartsCountingAgain()
        {
            BeginSpinAt(Vector3.zero);
            _orbit.IsBlocked(Vector3.zero, 0.15f);

            _orbit.IsBlocked(Vector3.right * 5f, 0.15f);

            Assert.That(_orbit.IsBlocked(Vector3.right * 5f, 0.15f), Is.False);
        }

        private void BeginSpinAt(Vector3 position)
        {
            _orbit.Begin(Vector3.forward, NormalWeight);
            _orbit.StartSpin(position);
        }

        private static void AssertClose(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance), $"expected {expected}, got {actual}");
        }
    }
}
