using Game.Common.StateMachine;
using Game.Enemy.Interfaces;
using Game.Enemy.States;

namespace Game.Enemy
{
    /// <summary>
    ///     Builds the enemy's states once per pooled instance and owns every transition between them. A dead enemy
    ///     ignores all transitions except the ring-out and death ones, so no state has to check for it.
    /// </summary>
    public sealed class EnemyStates
    {
        private readonly IEnemyHost _host;
        private readonly ActorStateMachine _machine = new();
        private EnemyAttackState _attack;
        private EnemyChaseState _chase;
        private EnemyDeadState _dead;
        private EnemyFlipState _flip;
        private EnemyGrabbedState _grabbed;
        private EnemyGroundRecoveryState _groundRecovery;
        private EnemyIdleState _idle;
        private EnemyKnockbackState _knockback;
        private EnemyPausedState _paused;
        private EnemyRingoutState _ringout;
        private EnemyTauntState _taunt;

        public bool IsPaused => _machine.IsPaused;

        public EnemyStates(IEnemyHost host)
        {
            _host = host;
        }

        // Separate from the constructor because the states need the context and the context needs this object.
        public void Build(EnemyContext context)
        {
            _idle = new EnemyIdleState(context);
            _chase = new EnemyChaseState(context);
            _attack = new EnemyAttackState(context);
            _taunt = new EnemyTauntState(context);
            _flip = new EnemyFlipState(context);
            _grabbed = new EnemyGrabbedState(context);
            _groundRecovery = new EnemyGroundRecoveryState(context);
            _knockback = new EnemyKnockbackState(context, _groundRecovery);
            _dead = new EnemyDeadState(context);
            _ringout = new EnemyRingoutState(context);
            _paused = new EnemyPausedState(context);
        }

        public void ToIdle()
        {
            ChangeWhileAlive(_idle);
        }

        public void ToChase()
        {
            ChangeWhileAlive(_chase);
        }

        public void ToAttack()
        {
            ChangeWhileAlive(_attack);
        }

        public void ToTaunt()
        {
            ChangeWhileAlive(_taunt);
        }

        public void ToFlip()
        {
            ChangeWhileAlive(_flip);
        }

        public void ToGrabbed()
        {
            ChangeWhileAlive(_grabbed);
        }

        public void ToKnockback()
        {
            ChangeWhileAlive(_knockback);
        }

        public void ToGroundRecovery()
        {
            ChangeWhileAlive(_groundRecovery);
        }

        public void ToDead()
        {
            _machine.ChangeState(_dead);
        }

        public void ToRingout()
        {
            _machine.ChangeState(_ringout);
        }

        public void Pause()
        {
            _machine.Pause(_paused);
        }

        public void Resume()
        {
            _machine.Resume();
        }

        public void Clear()
        {
            _machine.Clear();
        }

        public void FixedTick()
        {
            _machine.FixedTick();
        }

        private void ChangeWhileAlive(IActorState state)
        {
            if (!_host.IsDead)
                _machine.ChangeState(state);
        }
    }
}
