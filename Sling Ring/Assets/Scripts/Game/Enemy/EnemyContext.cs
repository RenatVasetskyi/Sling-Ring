using Data;
using Game.Common;
using Game.Enemy.Behaviors;
using Game.Enemy.Interfaces;
using Game.Player;
using Game.Visuals;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    ///     What an enemy state may touch: the collaborators it drives, the flags states share with each other, and
    ///     the transitions. Health, scoring and the public API stay on <see cref="EnemyController" />, reachable only
    ///     through the narrow <see cref="IEnemyHost" />.
    /// </summary>
    public sealed class EnemyContext
    {
        // ~1000 units from origin — far past any legit arena spot. Catches an enemy flung to infinity (hard
        // launch / physics blow-up) so it rings out instead of drifting forever and spamming Renderer warnings.
        private const float MaxArenaSqrDistance = 1_000_000f;

        private readonly HitFlash _hitFlash;
        private readonly IEnemyHost _host;
        private readonly float _ringoutHeight;
        private readonly EnemyStates _states;

        public bool IsGrabbed;
        public bool IsImpactProjectile;
        public bool NeedsGroundRecovery;

        // Set by FallIntoPit: when it has a value the ringout sinks the enemy straight down into this maw
        // (centering + descending at PitSinkSpeed) instead of tumbling off an arena edge. Null = edge ringout.
        public Vector3? PitSinkCenter;
        public float PitSinkSpeed;
        public IEnemyBehavior Behavior => _host.Behavior;
        public EnemyCollisionHandler Collisions { get; }
        public EnemyData Data { get; }
        public GroundRecoveryController GroundRecovery { get; }
        public EnemyImpact Impact { get; }
        public bool IsDead => _host.IsDead;
        public EnemyMovement Movement { get; }
        public PlayerController PlayerTarget => _host.PlayerTarget;
        public RingoutHandler Ringout { get; }

        public Rigidbody Rigidbody { get; }

        public Transform Target => _host.Target;
        public EnemyTimers Timers { get; }
        public Transform Transform { get; }
        public EnemyTypeData TypeData => _host.TypeData;
        public IEnemyVisual Visual { get; }

        public EnemyContext(
            IEnemyHost host,
            EnemyStates states,
            Rigidbody rigidbody,
            Transform transform,
            EnemyData data,
            EnemyMovement movement,
            IEnemyVisual visual,
            EnemyTimers timers,
            GroundRecoveryController groundRecovery,
            EnemyImpact impact,
            EnemyCollisionHandler collisions,
            RingoutHandler ringout,
            HitFlash hitFlash,
            float ringoutHeight)
        {
            _host = host;
            _states = states;
            Rigidbody = rigidbody;
            Transform = transform;
            Data = data;
            Movement = movement;
            Visual = visual;
            Timers = timers;
            GroundRecovery = groundRecovery;
            Impact = impact;
            Collisions = collisions;
            Ringout = ringout;
            _hitFlash = hitFlash;
            _ringoutHeight = ringoutHeight;
        }

        public void TickCommon()
        {
            _hitFlash.Tick(Time.deltaTime);
        }

        /// <summary>Physics tick: ring out if flung off the arena, then advance the shared timers.</summary>
        public void FixedTickCommon()
        {
            HandleOutOfBounds();
            Timers.TickFixed(Time.fixedDeltaTime);
        }

        // Flung below the ring-out floor or hurled to infinity → ring out (a NaN/Inf blow-up drops straight to the
        // pool, since it can't be rung out sanely).
        private void HandleOutOfBounds()
        {
            Vector3 position = Transform.position;

            if (!ActorPhysicsUtility.IsFinite(position))
            {
                _host.ReturnToPool();
                return;
            }

            bool belowFloor = position.y < _ringoutHeight;
            bool tooFarOut = new Vector2(position.x, position.z).sqrMagnitude > MaxArenaSqrDistance;

            if (belowFloor || tooFarOut)
                _host.StartRingout();
        }

        public void ApplyExtraGravity()
        {
            ActorPhysicsUtility.ApplyExtraGravity(Rigidbody, Data.ExtraGravity);
        }

        public void ChangeToIdleState()
        {
            _states.ToIdle();
        }

        public void ChangeToAttackState()
        {
            _states.ToAttack();
        }

        public void ChangeToChaseState()
        {
            _states.ToChase();
        }

        public void ChangeToGroundRecoveryState()
        {
            _states.ToGroundRecovery();
        }

        public void ChangeToTauntState()
        {
            _states.ToTaunt();
        }

        public void ChangeToFlipState()
        {
            _states.ToFlip();
        }

        public void ResolveRingout()
        {
            _host.ResolveRingout();
        }

        public void ReturnToPool()
        {
            _host.ReturnToPool();
        }

        public void StartDeathReturn()
        {
            _host.StartDeathReturn();
        }

        /// <summary>Reset the small shared flags to their spawned defaults (states + the controller's pool reset share this).</summary>
        public void ClearFlags()
        {
            IsGrabbed = false;
            IsImpactProjectile = false;
            NeedsGroundRecovery = false;
            PitSinkCenter = null;
        }

        public void SweepImpactDamage()
        {
            Collisions.SweepImpactDamage();
        }

        /// <summary>
        ///     Gate + hand off agent control: keep the agent if it is already driving; otherwise refuse while
        ///     the enemy has no target, is dead, grabbed, pending ground recovery, or under knockback, then try
        ///     to place it on the mesh.
        /// </summary>
        public bool TryEnableAgentControl()
        {
            if (Movement.UsesAgent)
                return true;

            if (Target == null || IsDead || IsGrabbed ||
                NeedsGroundRecovery || Timers.Knockback.Remaining > 0f)
            {
                return false;
            }

            return Movement.TryEnableAgent();
        }

        /// <summary>Drive toward the current target: NavMeshAgent when it can be placed on the mesh, physics fallback otherwise.</summary>
        public void DriveToTarget()
        {
            if (TryEnableAgentControl())
            {
                Movement.MoveToTarget(Target);
            }
            else
            {
                ApplyExtraGravity();
                Movement.MoveDirectlyToTarget(Target);
            }
        }

        /// <summary>The player is alive, in range, and the attack is off cooldown — the chase/flip may commit to a swing.</summary>
        public bool CanAttack()
        {
            return PlayerTarget != null && Timers.AttackCooldown.Remaining <= 0f && IsInAttackRange();
        }

        private bool IsInAttackRange()
        {
            if (PlayerTarget == null)
                return false;

            Vector3 offset = PlayerTarget.transform.position - Transform.position;
            offset.y = 0f;
            return offset.sqrMagnitude <= Data.AttackRange * Data.AttackRange;
        }
    }
}
