using System;
using System.Collections.Generic;
using Architecture.Services.Interfaces;
using Data;
using Game.Common;
using Game.Enemy.Behaviors;
using Game.Enemy.Interfaces;
using Game.Player;
using Game.Visuals;
using UnityEngine;
using UnityEngine.AI;
using Zenject;
using Random = UnityEngine.Random;

namespace Game.Enemy
{
    /// <summary>
    ///     The enemy as the rest of the game sees it: Unity callbacks, the public API, health and the pool cycle.
    ///     What it does each frame lives in the states (<see cref="EnemyStates" />), being thrown around in
    ///     <see cref="EnemyImpulses" />, the rigidbody in <see cref="EnemyBody" />.
    /// </summary>
    public class EnemyController : MonoBehaviour, IPausable, IEnemyHost
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private MonoBehaviour _visualBehaviour;

        [Tooltip("Overall body scale for THIS enemy prefab — scales the visual + collider together on spawn, so each creature carries its own footprint.")]
        [SerializeField] private float _bodyScale = 0.7f;

        [Tooltip("World-space height of the floating HP bar for THIS prefab (taller models need it raised so the head does not overlap it). Negative = use the shared EnemyData.HealthBarHeight.")]
        [SerializeField] private float _healthBarHeight = -1f;

        // Cached per instance, so a pooled enemy never allocates a behaviour it has already run.
        private readonly Dictionary<EnemyBehaviorId, IEnemyBehavior> _behaviors = new();
        private readonly EnemyBody _body = new();
        private readonly EnemyCollisionHandler _collisions = new();
        private readonly GroundRecoveryController _groundRecovery = new();
        private readonly ActorHealth _health = new();
        private readonly EnemyHealthBarPresenter _healthBar = new();
        private readonly HitFlash _hitFlash = new();
        private readonly EnemyImpact _impact = new();
        private readonly EnemyImpulses _impulses = new();
        private readonly EnemyMovement _movement = new();
        private readonly RingoutHandler _ringout = new();
        private readonly EnemyTimers _timers = new();

        private IAudioService _audioService;
        private IEnemyBehavior _behavior;
        private IComboService _comboService;
        private EnemyContext _context;
        private EnemyData _data;
        private bool _isDead;
        private bool _isInPool;
        private bool _isRingout;
        private IPauseService _pauseService;
        private PlayerController _playerTarget;
        private IEnemyRegistry _registry;
        private Action<EnemyController> _releaseToPool;
        private IScorePopupService _scorePopups;
        private IScoreService _scoreService;
        private GameSettings _settings;
        private EnemyStates _states;
        private Transform _target;
        private EnemyTypeData _typeData = EnemyTypeData.Default;
        private SpawnVariation _variation = SpawnVariation.None;
        private IEnemyVisual _visual;

        /// <summary>The enemy went back to the pool, about a second after <see cref="Died" />.</summary>
        public event Action<EnemyController> Destroyed;

        /// <summary>The lethal hit or ring-out itself. Use this one when the timing of the kill matters.</summary>
        public event Action<EnemyController> Died;

        public event Action<int, int> HealthChanged;

        public int Health => _health.Current;
        public int MaxHealth => _health.Max;
        public bool IsGrabbed => _context != null && _context.IsGrabbed;

        /// <summary>
        ///     Whether the lasso may target this enemy. Checking health alone is not enough: a rung-out enemy still
        ///     has some while it tumbles off the edge.
        /// </summary>
        public bool IsTargetable => !_isDead && !_isInPool && !IsGrabbed && _health.Current > 0;

        public EnemyTypeData TypeData => _typeData;
        public IEnemyVisual Visual => _visual;

        IEnemyBehavior IEnemyHost.Behavior => _behavior;
        bool IEnemyHost.IsDead => _isDead;
        PlayerController IEnemyHost.PlayerTarget => IsPlayerAlive() ? _playerTarget : null;
        Transform IEnemyHost.Target => IsPlayerAlive() ? _target : null;

        [Inject]
        public void Construct(GameSettings gameSettings, IScoreService scoreService, IAudioService audioService,
            IComboService comboService, IScorePopupService scorePopups, IEnemyRegistry enemyRegistry,
            IPauseService pauseService)
        {
            _settings = gameSettings;
            _data = gameSettings.EnemyData;
            _scoreService = scoreService;
            _audioService = audioService;
            _comboService = comboService;
            _scorePopups = scorePopups;
            _registry = enemyRegistry;
            _pauseService = pauseService;

            WireHealth();
            _movement.ConfigureAgent();
            InitializeRingout();
            CreateHealthBar();
        }

        public void Initialize(Transform target, EnemyTypeData typeData = null)
        {
            _typeData = typeData ?? EnemyTypeData.Default;
            _behavior = ResolveBehavior(_typeData.Behavior);
            ResetForSpawn();
            _target = target;
            _playerTarget = target.GetComponentInParent<PlayerController>();
            _movement.ConfigureAgent();
            _visual?.ApplyTypeStyle(_typeData);
            EnterSpawnState();
        }

        private void Awake()
        {
            // Baked disabled on the prefab and kept so until a state places it on the NavMesh: an enemy pooled at the
            // origin, off the mesh, would otherwise warp on enable.
            _agent.enabled = false;
            _body.Initialize(transform, _rigidbody, ActorPhysicsUtility.NormalizeCapsuleRoot(transform));

            InitializeCollaborators();
            InitializeVisual();
            InitializeHitFlash();
            BuildStates();
        }

        private void Update()
        {
            if (!_states.IsPaused)
                _context.TickCommon();
        }

        private void FixedUpdate()
        {
            if (_states.IsPaused)
                return;

            // Runs before the state tick because it can ring the enemy out, and the state it leaves must not act
            // in the same step.
            if (!_isDead && !_isInPool)
                _context.FixedTickCommon();

            _states.FixedTick();
        }

        private void OnCollisionEnter(Collision collision)
        {
            _collisions.OnCollisionEnter(collision, _context.IsImpactProjectile, _isDead);
        }

        private void OnCollisionStay(Collision collision)
        {
            _collisions.OnCollisionStay(collision);
        }

        // Scene teardown and the non-pooled Destroy path both skip PrepareForPool, so the shared registries are
        // cleaned here as well.
        private void OnDestroy()
        {
            _registry?.Unregister(_rigidbody);
            _pauseService?.Unregister(this);
            StopDeathReturn();

            if (!_isInPool)
                Destroyed?.Invoke(this);
        }

        public void Pause()
        {
            _states.Pause();
        }

        public void Resume()
        {
            _states.Resume();
        }

        public void Grab()
        {
            _impulses.Grab();
        }

        public void MoveGrabbed(Vector3 targetPosition, float followSpeed)
        {
            _impulses.MoveGrabbed(targetPosition, followSpeed);
        }

        public void Launch(Vector3 velocity, float duration)
        {
            _impulses.Launch(velocity, duration);
        }

        public void Knockback(Vector3 force)
        {
            _impulses.Knockback(force);
        }

        /// <summary>Rings the enemy out by sinking it into the pit instead of tumbling it off the edge.</summary>
        public void FallIntoPit(Vector3 pitCenter, float sinkSpeed)
        {
            _context.PitSinkCenter = pitCenter;
            _context.PitSinkSpeed = sinkSpeed;
            StartRingout();
        }

        /// <summary>Returns true if this hit killed the enemy.</summary>
        public bool TakeDamage(int damage)
        {
            if (_isDead)
                return false;

            _visual?.PlayHit();
            _audioService?.PlaySfx(GameSfx.Impact);
            _health.TakeDamage(damage);

            if (_isDead)
                return true;

            _hitFlash.Play();
            return false;
        }

        public bool Kill()
        {
            if (_isDead)
                return false;

            _health.Kill();
            return true;
        }

        public bool TryGetRopeBounds(out Bounds bounds)
        {
            if (_visual != null && _visual.TryGetRopeBounds(out bounds))
                return true;

            return _body.TryGetBounds(out bounds);
        }

        public void SetPoolReturnAction(Action<EnemyController> releaseToPool)
        {
            _releaseToPool = releaseToPool;
        }

        public void PrepareForPool()
        {
            _registry.Unregister(_rigidbody);
            _pauseService.Unregister(this);
            _hitFlash.Restore();
            StopDeathReturn();
            _states.Clear();
            _movement.DisableAgent();
            _target = null;
            _playerTarget = null;
            _context.ClearFlags();
            _isRingout = false;
            _timers.Knockback.Clear();
            _impact.Clear();
            transform.localScale = Vector3.one * _bodyScale;
            _body.Park();
        }

        private void WireHealth()
        {
            _health.Changed += OnHealthChanged;
            _health.Died += OnHealthDepleted;
            _health.Initialize(_data.MaxHealth);
        }

        private void InitializeRingout()
        {
            _ringout.Initialize(transform, _data, _settings.Prefabs.RingoutBurstPrefab,
                _scoreService, _comboService, _scorePopups, _audioService, () => _typeData,
                _settings.Feel.RingoutSfxPitchPerMultiplier);
        }

        private void CreateHealthBar()
        {
            float barHeight = _healthBarHeight >= 0f ? _healthBarHeight : _data.HealthBarHeight;
            _healthBar.Create(transform, _settings.Prefabs.WorldHealthBarPrefab, _health.Max, barHeight);
        }

        private void InitializeCollaborators()
        {
            _movement.Initialize(transform, _rigidbody, _agent, _data, GetMoveSpeed, _settings.Grounding);
            _impact.Initialize(this, transform, _rigidbody, _data, () => _typeData, _registry);
            _groundRecovery.Initialize(transform, _rigidbody, _data, _timers, _settings.Grounding);
            _collisions.Initialize(this, transform, _rigidbody, _data, _impact, _timers, _groundRecovery);
        }

        private void InitializeVisual()
        {
            _visual = _visualBehaviour as IEnemyVisual;

            if (_visual == null)
            {
                Debug.LogError("Enemy visual (IEnemyVisual) is not assigned on the enemy prefab.", this);
                return;
            }

            _visual.Initialize(_rigidbody);
        }

        // After the visual, which may still be setting its renderers up.
        private void InitializeHitFlash()
        {
            _hitFlash.Initialize(GetComponentsInChildren<Renderer>(),
                _settings.Feel.HitFlashMaterial, _settings.Feel.HitFlashDuration);
        }

        private void BuildStates()
        {
            _states = new EnemyStates(this);
            _context = new EnemyContext(this, _states, _rigidbody, transform, _data, _movement, _visual, _timers,
                _groundRecovery, _impact, _collisions, _ringout, _hitFlash, _settings.Feel.RingoutHeight);
            _states.Build(_context);
            _impulses.Initialize(_context, _states, _body);
        }

        private IEnemyBehavior ResolveBehavior(EnemyBehaviorId id)
        {
            if (!_behaviors.TryGetValue(id, out IEnemyBehavior behavior))
            {
                behavior = EnemyBehaviorFactory.Create(id);
                behavior.Initialize(_context);
                _behaviors[id] = behavior;
            }

            return behavior;
        }

        // Undoes everything the previous life left on this pooled instance.
        private void ResetForSpawn()
        {
            StopDeathReturn();
            _isInPool = false;
            _isDead = false;
            _isRingout = false;
            _context.ClearFlags();
            _variation = SpawnVariation.FromRoll(Random.value, _data.SpeedVariation, _data.SizeVariation);

            _registry.Register(_rigidbody, this);
            _pauseService.Register(this);

            _hitFlash.Restore();
            _states.Clear();
            _movement.DisableAgent();
            _ringout.ResetForSpawn();
            _timers.ResetAll();
            _collisions.ResetForSpawn();
            _impact.Clear();

            transform.localScale = Vector3.one * _bodyScale * _variation.Size;
            _healthBar.Show();
            _health.Initialize(GetTypeAdjustedMaxHealth());
            _visual?.ResetState();
            _body.ResetForSpawn();
        }

        private void EnterSpawnState()
        {
            if (_visual != null && _visual.HasSpawnTaunt)
                _states.ToTaunt();
            else
                _states.ToChase();
        }

        private void OnHealthChanged(int current, int max)
        {
            HealthChanged?.Invoke(current, max);
            _healthBar.SetHealth(current, max);
        }

        private void OnHealthDepleted()
        {
            if (_isDead)
                return;

            _isDead = true;
            _healthBar.Hide();
            _ringout.AwardKill(out _);
            Died?.Invoke(this);
            _states.ToDead();
        }

        private void StartRingout()
        {
            if (_isRingout || _isDead || _isInPool)
                return;

            _isRingout = true;
            _body.DisableCollider();
            _states.ToRingout();
        }

        void IEnemyHost.StartRingout()
        {
            StartRingout();
        }

        void IEnemyHost.ResolveRingout()
        {
            _isDead = true;
            _healthBar.Hide();
            _ringout.ResolveRingout();
            Died?.Invoke(this);
        }

        void IEnemyHost.StartDeathReturn()
        {
            if (_visual == null)
            {
                ReturnToPool();
                return;
            }

            StopDeathReturn(); // never subscribe twice
            _visual.DeathCompleted += OnDeathCompleted;
        }

        private void StopDeathReturn()
        {
            if (_visual != null)
                _visual.DeathCompleted -= OnDeathCompleted;
        }

        private void OnDeathCompleted()
        {
            StopDeathReturn();
            ReturnToPool();
        }

        void IEnemyHost.ReturnToPool()
        {
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (_isInPool)
                return;

            _isInPool = true;
            Destroyed?.Invoke(this);

            if (_releaseToPool != null)
                _releaseToPool(this);
            else
                Destroy(gameObject);
        }

        private bool IsPlayerAlive()
        {
            return _playerTarget != null && !_playerTarget.IsDead;
        }

        private int GetTypeAdjustedMaxHealth()
        {
            return Mathf.Max(1, Mathf.RoundToInt(_data.MaxHealth * _typeData.HealthMultiplier));
        }

        private float GetMoveSpeed()
        {
            return _data.MoveSpeed * _typeData.MoveSpeedMultiplier * _variation.Speed;
        }
    }
}
