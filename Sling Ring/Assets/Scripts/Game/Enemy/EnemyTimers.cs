using Game.Common;

namespace Game.Enemy
{
    /// <summary>
    ///     Every per-enemy timer. Each countdown is a <see cref="Cooldown" /> (raw seconds behind
    ///     <c>.Remaining</c>); the two up-counters — physics-recovery elapsed and ringout elapsed — stay plain
    ///     floats. <see cref="TickFixed" /> decrements the shared cooldowns that tick in every non-dead state. It
    ///     does NOT touch <see cref="Knockback" /> or <see cref="HeldDamage" /> — those tick inside their owning states
    ///     (EnemyKnockbackState / EnemyGrabbedState, where the knockback-expiry side effect also lives) — nor the
    ///     up-counters (the recovery/ringout states advance those).
    /// </summary>
    public sealed class EnemyTimers
    {
        public Cooldown AttackCooldown;
        public Cooldown GroundBounceCooldown;
        public Cooldown GroundContact;
        public Cooldown HeldDamage;

        public Cooldown ImpactDamageCooldown;

        public Cooldown Knockback;

        public float PhysicsRecoveryElapsed;
        public float RingoutElapsed;

        public void ResetAll()
        {
            Knockback.Clear();
            HeldDamage.Clear();
            AttackCooldown.Clear();
            ImpactDamageCooldown.Clear();
            GroundBounceCooldown.Clear();
            GroundContact.Clear();
            PhysicsRecoveryElapsed = 0f;
            RingoutElapsed = 0f;
        }

        public void TickFixed(float deltaTime)
        {
            AttackCooldown.Tick(deltaTime);
            ImpactDamageCooldown.Tick(deltaTime);
            GroundBounceCooldown.Tick(deltaTime);
            GroundContact.Tick(deltaTime);
        }
    }
}