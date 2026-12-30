using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class EnemyData
    {
        [Header("Movement")] public float MoveSpeed = 3.5f;
        public float RotationSpeed = 8f;
        public float KnockbackDuration = 0.45f;
        public float ExtraGravity = 45f;

        [Header("NavMesh Agent")] public float AgentRadius = 0.35f;
        public float AgentHeight = 1.8f;
        public float AgentAcceleration = 24f;
        public float AgentAngularSpeed = 720f;
        public float AgentStoppingDistance = 1.25f;
        public float NavMeshSampleDistance = 2f;
        public float DestinationUpdateInterval = 0.15f;

        [Header("Health / Score")] public int MaxHealth = 3;
        public float HealthBarHeight = 2.15f;
        public int ScoreReward = 1;

        [Header("Attack")] public float AttackRange = 1.35f;
        public float AttackCooldown = 0.9f;

        [Tooltip("Delay from the attack telegraph starting to the damage landing — set to the mid-point of the lunge.")]
        public float AttackHitDelay = 0.15f;

        [Tooltip("Stationary recovery window after the strike lands before the enemy resumes chasing (the tail of the attack state).")]
        public float AttackRecovery = 0.4f;

        [Header("Contact / Impact")] public int ContactDamage = 1;
        public float ImpactDamageMinSpeed = 3.5f;
        public float ImpactDamageRadius = 1.6f;
        public float ImpactDamageForwardOffset = 0.75f;
        public float ImpactKnockbackForce = 8.5f;
        public float ImpactKnockbackUpwardRatio = 0.12f;
        public int ImpactDamage = 1;
        public int WallImpactDamage = 1;
        public float ImpactDamageCooldown = 0.08f;
        [Header("Ground Bounce")] public int GroundBounceCount = 1;
        public float GroundBounceUpwardVelocity = 5.8f;
        public float GroundBounceHorizontalDamping = 0.58f;

        [Tooltip("Min upward-facing contact-normal Y for a collision to count as a ground bounce (1 = flat floor, lower = accepts slopes).")]
        public float GroundBounceNormalThreshold = 0.65f;
        public float GroundBounceCooldown = 0.18f;
        public float GroundBounceMinVerticalSpeed = 1.8f;
        public float GroundBounceKeepAliveDuration = 0.45f;

        [Header("Ground Recovery")] public float GroundRecoveryProbeDistance = 4f;
        public float GroundRecoveryMaxVerticalOffset = 1.35f;
        public float GroundRecoveryMaxUpwardSpeed = 0.1f;
        public float GroundRecoveryForceAfter = 1.1f;

        [Header("Ringout")] public float RingoutDuration = 1.1f;
        public float RingoutTextHeight = 1.2f;
        public float RingoutShrinkScale = 0.15f;

        [Tooltip("Ragdoll tumble spin (deg/s, ±) applied to X/Z when an enemy is flung off the edge.")]
        public float RingoutTumbleSpin = 10f;

        [Tooltip("Ragdoll tumble yaw (deg/s, ±) applied to Y when an enemy is flung off the edge.")]
        public float RingoutTumbleYaw = 4f;
        [Header("Misc Timing")] public float GroundContactMemory = 0.12f;
        public float HeldDamageGrace = 0.35f;

        [Header("Run Flourish")]
        [Tooltip("Min seconds between run-flourish attempts (e.g. the karate somersault). Re-rolled on each chase entry.")]
        public float FlourishMinInterval = 3f;

        [Tooltip("Max seconds between run-flourish attempts.")]
        public float FlourishMaxInterval = 6f;

        [Tooltip("The enemy only flourishes (somersaults) while farther than this from the target — never shows off inside striking range.")]
        public float FlourishMinPlayerDistance = 4.5f;

        [Header("Per-Spawn Variation")]
        [Tooltip("Per-spawn speed spread: each enemy rolls a random move speed in [1-this, 1+this] for variety. 0 = every enemy the same speed.")]
        [Range(0f, 0.6f)] public float SpeedVariation = 0.25f;

        [Tooltip("Per-spawn size spread, INVERSELY tied to the speed roll — the fast ones come out smaller, the slow ones bigger. 0 = uniform size.")]
        [Range(0f, 0.5f)] public float SizeVariation = 0.2f;
    }
}
