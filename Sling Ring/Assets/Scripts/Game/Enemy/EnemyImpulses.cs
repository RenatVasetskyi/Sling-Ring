using Data;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    ///     Everything that takes the enemy off its feet: grab, knockback, launch. Each one arms its timers and flags,
    ///     switches state, and only then writes the velocity, because entering the state is what wakes the body.
    /// </summary>
    public sealed class EnemyImpulses
    {
        private EnemyBody _body;
        private EnemyCollisionHandler _collisions;
        private EnemyContext _context;
        private EnemyData _data;
        private EnemyImpact _impact;
        private EnemyStates _states;
        private EnemyTimers _timers;

        public void Initialize(EnemyContext context, EnemyStates states, EnemyBody body)
        {
            _context = context;
            _states = states;
            _body = body;
            _data = context.Data;
            _impact = context.Impact;
            _collisions = context.Collisions;
            _timers = context.Timers;
        }

        public void Grab()
        {
            if (_context.IsDead)
                return;

            LeaveProjectileMode();
            _timers.Knockback.Clear();
            _states.ToGrabbed();
            _body.Halt();
        }

        public void Knockback(Vector3 force)
        {
            LeaveProjectileMode();
            _timers.GroundContact.Clear();
            _timers.Knockback.Set(_data.KnockbackDuration);
            _states.ToKnockback();
            _body.Push(force);
        }

        public void Launch(Vector3 velocity, float duration)
        {
            if (_context.IsDead)
                return;

            _context.IsImpactProjectile = true;
            _impact.ResetSweepOrigin();
            _impact.Clear();
            _collisions.ResetGroundBounce();
            _timers.GroundBounceCooldown.Clear();
            _timers.GroundContact.Clear();
            _timers.PhysicsRecoveryElapsed = 0f;
            _timers.Knockback.Set(duration);
            _states.ToKnockback();
            _body.Launch(velocity);
        }

        public void MoveGrabbed(Vector3 targetPosition, float followSpeed)
        {
            if (!_context.IsDead && _context.IsGrabbed)
                _body.Follow(targetPosition, followSpeed);
        }

        private void LeaveProjectileMode()
        {
            _context.IsImpactProjectile = false;
            _impact.ResetSweepOrigin();
            _timers.PhysicsRecoveryElapsed = 0f;
        }
    }
}
