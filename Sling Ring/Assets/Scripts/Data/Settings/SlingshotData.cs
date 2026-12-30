using System;
using UnityEngine;

namespace Data
{
    /// <summary>
    ///     All lasso/slingshot feel and balance: grab range and layers, spin/pull/launch physics, rope
    ///     tension accrual (break time, charge influence, warning threshold) and break feedback. Lives on
    ///     <see cref="CombatConfig" />; consumed by the slingshot and its collaborators via GameSettings.
    /// </summary>
    [Serializable]
    public class SlingshotData
    {
        public float GrabRadius = 7.5f;

        [Tooltip("Orbit radius at FULL charge (the widest the spin gets).")]
        public float HoldRadius = 1.85f;

        [Tooltip("Orbit radius at ZERO charge (a fresh grab). The spin stretches from here out to HoldRadius as it " +
                 "charges, like a rubber band.")]
        public float HoldRadiusStart = 1f;
        public float HoldHeight = 0.75f;
        public float HoldAngularSpeed = 170f;
        public float MaxHoldAngularSpeed = 720f;
        public float SpinAcceleration = 190f;
        public float HoldFollowSpeed = 26f;

        [Tooltip("While spinning, if the held enemy travels LESS than this fraction of the distance the spin should " +
                 "carry it, it counts as BLOCKED (snagged on a wall corner).")]
        [Range(0f, 1f)] public float SpinBlockedMoveFraction = 0.35f;

        [Tooltip("How long the spin can stay blocked before the rope snaps and drops the enemy.")]
        public float SpinBlockedBreakTime = 0.5f;
        public float LaunchForce = 18f;
        public float LaunchUpwardRatio = 0.12f;
        public float LaunchDownwardVelocity = 8f;
        public float LaunchDownwardMaxChargeMultiplier = 1.25f; // extra downward boost at full charge
        public float LaunchDuration = 0.9f;
        public float ChargeDuration = 4f;

        [Tooltip("Launch-force multiplier at ZERO charge (grab + instant release) — keep it small so a quick fling " +
                 "barely travels; distance then scales with spin up to MaxChargeLaunchMultiplier.")]
        [Range(0f, 1f)] public float MinChargeLaunchMultiplier = 0.2f;
        public float MaxChargeLaunchMultiplier = 1.6f;
        public float MaxChargeLineWidthMultiplier = 1.65f;
        public float ThrowDuration = 0.18f;
        public float WrapDuration = 0.32f;
        public float PullToHoldDuration = 0.28f;
        public float PullToHoldArcHeight = 0.45f;
        public float Cooldown = 0.45f;
        public float LineWidth = 0.08f;
        public float ThrowWaveAmplitude = 0.08f;
        public float WrapWaveAmplitude = 0.06f;
        public float WrapRadius = 0.7f;

        [Tooltip("Wrap-ring radius as a multiple of the enemy's torso (capsule) half-width — MUST be >1 so the ring " +
                 "encircles the body from OUTSIDE at every spawn size (large enemies otherwise get a ring inside them).")]
        public float WrapRadiusScale = 1.4f;
        public float WrapRadiusPadding = 0.015f;
        public float MinWrapRadius = 0.3f;
        public float WrapVerticalScale = 0.34f;
        public float WrapTurns = 2.4f;
        public float WrapSpinSpeed = 12f;

        [Tooltip("Points in the wrap ring's line. More = rounder ring, more vertices.")]
        [Min(3)] public int WrapRingSegments = 48;

        [Tooltip("Wrap ring width as a fraction of the rope's.")]
        public float WrapRingWidthMultiplier = 0.7f;

        [Tooltip("How much of the enemy's height the coils cover: x = least, y = most (world units).")]
        public Vector2 WrapVerticalLimits = new(0.35f, 0.68f);

        [Tooltip("The same height for an enemy whose bounds are unknown.")]
        public float WrapVerticalFallback = 0.55f;

        [Tooltip("Up-and-down wobble of the ring while spinning, as a fraction of the covered height.")]
        public float SpinRingWobble = 0.18f;

        [Tooltip("The wobble never exceeds this, however tall the enemy is (world units).")]
        public float SpinRingWobbleMax = 0.08f;

        public float RopeWaveCount = 3f;
        public float RopeWaveSpeed = 12f;
        public Color LineColor = new(0.82f, 0.55f, 0.28f, 1f);
        public Color ChargedLineColor = new(1f, 0.88f, 0.32f, 1f);

        [Header("Weight Feel")] public float WeightFactorMin = 0.35f;

        public float WeightFactorMax = 1.5f;

        [Header("Target Marker")] public float MarkerSearchRangeMultiplier = 1.5f;

        public float MarkerRadius = 0.85f;
        public float MarkerHeight = 0.05f;
        public float MarkerWidth = 0.07f;
        public float MarkerPulseSpeed = 7f;
        public float MarkerPulseAmplitude = 0.06f;
        public Color MarkerActiveColor = new(0.35f, 1f, 0.5f, 0.85f);
        public Color MarkerInactiveColor = new(0.7f, 0.7f, 0.7f, 0.35f);

        [Header("Rope Tension")] public float TensionBreakTime = 5f;

        public float TensionChargeInfluence = 0.5f;
        public float TensionWarningThreshold = 0.55f;
        public float TensionShakeAmplitude = 1.6f;
        public float TensionPulseSpeed = 26f;
        public float TensionPulseAmplitude = 0.18f;
        public float BreakDropForce = 6f;
        public float BreakUpwardRatio = 0.25f; // fraction of BreakDropForce applied upward on a rope snap
        public float BreakCooldownMultiplier = 1.6f;
        public Color TensionColor = new(1f, 0.25f, 0.15f, 1f);
        public LayerMask EnemyLayer;
        public LayerMask ObstacleLayer;

        /// <summary>
        ///     Everything a fresh spawn must keep clear of: walls plus the Default-layer pit and pickup triggers
        ///     (<see cref="ObstacleLayer" />) and live enemies.
        /// </summary>
        public LayerMask SpawnBlockerMask => ObstacleLayer | EnemyLayer;
    }
}
