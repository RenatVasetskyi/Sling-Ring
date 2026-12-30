using System;
using Architecture.Services.Interfaces;
using Data;
using Game.Combat.Interfaces;
using Game.Enemy;
using UnityEngine;
using Zenject;

namespace Game.Combat
{
    /// <summary>
    ///     The lasso itself: throw, wrap, pull in, spin, let go. It owns the order of those steps and the input that
    ///     drives them; the spin math is in <see cref="LassoOrbit" />, the breaking point in
    ///     <see cref="IRopeTension" />, target search in <see cref="IEnemyTargetFinder" /> and drawing in
    ///     <see cref="RopeRenderer" />.
    /// </summary>
    public class EnemySlingshot : MonoBehaviour, IPausable
    {
        [SerializeField] private Transform _lassoOrigin;
        private readonly IEnemyTargetFinder _finder = new EnemyTargetFinder();
        private readonly IHookTargetMarkerPresenter _marker = new HookTargetMarkerPresenter();
        private readonly LassoOrbit _orbit = new();
        private readonly RopeRenderer _rope = new();
        private readonly ISnapBurstEffect _snapBurst = new SnapBurstEffect();
        private readonly IRopeTension _tension = new RopeTension();
        private float _cooldownTimer;
        private SlingshotData _data;
        private EnemyController _grabbedEnemy;
        private IInputService _inputService;
        private bool _paused;
        private IPauseService _pauseService;
        private Vector3 _lassoEnd;
        private Vector3 _pullStartPosition;
        private float _pullTimer;
        private bool _releaseRequested;
        private LassoState _state;
        private EnemyController _targetEnemy;
        private float _throwTimer;
        private float _wrapTimer;
        public event Action<float> ChargeChanged;
        public event Action EnemyGrabbed;
        public event Action<float> EnemyLaunched;

        public event Action LassoThrown;
        public event Action RopeBroke;
        public event Action<float> TensionChanged;

        [Inject]
        public void Construct(IInputService inputService, GameSettings gameSettings, IPauseService pauseService)
        {
            _inputService = inputService;
            _pauseService = pauseService;
            _data = gameSettings.SlingshotData;
            _rope.Initialize(transform, _data, gameSettings.Prefabs.LassoRopePrefab);
            _orbit.Initialize(_data);
            _finder.Initialize(transform, _data);
            _tension.Initialize(_data);
            _tension.Changed += OnTensionChanged;
            _snapBurst.Initialize(transform, gameSettings.Prefabs.RopeSnapBurstPrefab);
            _marker.Initialize(transform, _data, gameSettings.Prefabs.HookTargetMarkerPrefab, _finder);
            _pauseService?.Register(this);
        }

        private void OnDestroy()
        {
            _pauseService?.Unregister(this);
        }

        public void Pause()
        {
            if (_paused)
                return;

            _paused = true;
            _snapBurst.PauseEffect();
        }

        public void Resume()
        {
            if (!_paused)
                return;

            _paused = false;
            _snapBurst.ResumeEffect();
        }

        private void Update()
        {
            if (_paused)
                return;

            TickCooldown();

            if (HasLostGrab())
            {
                ResetLasso();
                return;
            }

            if (_state == LassoState.Idle && _inputService.IsSlingshotPressedThisFrame)
                TryThrowLasso();

            if (_state == LassoState.Throwing || _state == LassoState.Wrapping ||
                _state == LassoState.Pulling)
            {
                if (SlingshotReleased())
                    _releaseRequested = true;
            }

            if (_state == LassoState.Throwing)
                TickThrow();

            if (_state == LassoState.Wrapping)
                TickWrap();

            if (_state == LassoState.Spinning &&
                (_releaseRequested || SlingshotReleased() ||
                 _inputService.IsOrbitBurstPressedThisFrame))
            {
                LaunchGrabbedEnemy();
            }

            _rope.Render(BuildRopeFrame());
            _marker.Tick(_state == LassoState.Idle, _cooldownTimer > 0f);
        }

        private void FixedUpdate()
        {
            if (_paused || _grabbedEnemy == null)
                return;

            if (_state == LassoState.Pulling)
            {
                TickPullToHold();
                return;
            }

            if (_state == LassoState.Spinning)
                TickSpin();
        }

        // The grabbed enemy can be freed by something other than the lasso — the ultimate's launch, a pit, or a
        // death all clear its IsGrabbed flag. When that happens the rope must let go at once instead of dangling
        // from the departing enemy.
        private bool HasLostGrab()
        {
            return _grabbedEnemy != null
                   && (_state == LassoState.Wrapping || _state == LassoState.Pulling || _state == LassoState.Spinning)
                   && !_grabbedEnemy.IsGrabbed;
        }

        /// <summary>Externally drop the held enemy + reset the lasso — e.g. the player died while holding one, so
        /// the rope must let go instead of spinning the enemy on a dead player.</summary>
        public void ForceRelease()
        {
            if (_grabbedEnemy != null)
                _grabbedEnemy.Launch(Vector3.zero, _data.LaunchDuration);

            ResetLasso();
        }

        private void OnTensionChanged(float value)
        {
            TensionChanged?.Invoke(value);
        }

        private RopeRenderer.RopeFrame BuildRopeFrame()
        {
            bool ringVisible = (_state == LassoState.Wrapping || _state == LassoState.Pulling ||
                                _state == LassoState.Spinning) && _grabbedEnemy != null;

            return new RopeRenderer.RopeFrame(
                ropeVisible: _state != LassoState.Idle,
                throwing: _state == LassoState.Throwing,
                ringVisible: ringVisible,
                wrapping: _state == LassoState.Wrapping,
                lassoEnd: _lassoEnd,
                throwTimer: _throwTimer,
                ropeOrigin: GetLassoOrigin(),
                enemyRopeCenter: _grabbedEnemy != null ? GetEnemyRopeCenter(_grabbedEnemy) : Vector3.zero,
                grabbedEnemy: _grabbedEnemy,
                wrapTimer: _wrapTimer,
                chargeProgress: _orbit.Charge,
                tensionWarning: _tension.Warning);
        }

        private void TickSpin()
        {
            EnemyTypeData type = _grabbedEnemy.TypeData;
            _orbit.Tick(type.Weight, Time.fixedDeltaTime);
            ChargeChanged?.Invoke(_orbit.Charge);
            _tension.Tick(type.Weight, type.TensionRateMultiplier, _orbit.Charge, Time.fixedDeltaTime);

            if (_tension.IsBroken)
            {
                BreakRope();
                return;
            }

            _grabbedEnemy.MoveGrabbed(_orbit.GetHoldPosition(transform.position), _data.HoldFollowSpeed);

            if (_orbit.IsBlocked(_grabbedEnemy.transform.position, Time.fixedDeltaTime))
                BreakRope();
        }

        private void TryThrowLasso()
        {
            if (_cooldownTimer > 0f)
                return;

            EnemyController enemy = _finder.FindNearest(_data.GrabRadius);

            if (enemy == null)
                return;

            _targetEnemy = enemy;
            _lassoEnd = GetEnemyRopeCenter(enemy);
            _throwTimer = 0f;
            _wrapTimer = 0f;
            _pullTimer = 0f;
            _orbit.ResetCharge();
            _releaseRequested = false;
            _state = LassoState.Throwing;
            LassoThrown?.Invoke();
        }

        private void TickThrow()
        {
            if (_targetEnemy == null)
            {
                ResetLasso();
                return;
            }

            _throwTimer += Time.deltaTime;
            _lassoEnd = GetEnemyRopeCenter(_targetEnemy);

            if (_throwTimer < _data.ThrowDuration)
                return;

            StartWrappingEnemy(_targetEnemy);
        }

        private void StartWrappingEnemy(EnemyController enemy)
        {
            _grabbedEnemy = enemy;
            _targetEnemy = null;
            _grabbedEnemy.Grab();
            _orbit.Begin(GetPlanarDirectionTo(enemy.transform.position), enemy.TypeData.Weight);
            _wrapTimer = 0f;
            _state = LassoState.Wrapping;
        }

        private void TickWrap()
        {
            if (_grabbedEnemy == null)
            {
                ResetLasso();
                return;
            }

            _wrapTimer += Time.deltaTime;
            _grabbedEnemy.MoveGrabbed(_grabbedEnemy.transform.position, _data.HoldFollowSpeed);

            if (_wrapTimer < _data.WrapDuration)
                return;

            CompleteWrap();
        }

        private void CompleteWrap()
        {
            _pullStartPosition = _grabbedEnemy.transform.position;
            _pullTimer = 0f;
            _state = LassoState.Pulling;
        }

        private void TickPullToHold()
        {
            _pullTimer += Time.fixedDeltaTime;

            float progress = Mathf.Clamp01(_pullTimer / Mathf.Max(_data.PullToHoldDuration, 0.01f));
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
            Vector3 targetPosition = Vector3.Lerp(_pullStartPosition,
                _orbit.GetHoldPosition(transform.position), easedProgress);
            targetPosition += Vector3.up * (Mathf.Sin(easedProgress * Mathf.PI) * _data.PullToHoldArcHeight);

            _grabbedEnemy.MoveGrabbed(targetPosition, _data.HoldFollowSpeed);

            if (progress >= 1f)
                StartSpin();
        }

        private void StartSpin()
        {
            _orbit.StartSpin(_grabbedEnemy.transform.position);
            _state = LassoState.Spinning;
            _releaseRequested = _releaseRequested || SlingshotReleased();
            EnemyGrabbed?.Invoke();
        }

        private void LaunchGrabbedEnemy()
        {
            float charge = _orbit.Charge;
            _grabbedEnemy.Launch(_orbit.GetLaunchVelocity(_grabbedEnemy.TypeData.LaunchVelocityMultiplier),
                _data.LaunchDuration);
            ResetLasso();
            _cooldownTimer = _data.Cooldown;
            EnemyLaunched?.Invoke(charge);
        }

        private Vector3 GetLassoOrigin()
        {
            if (_lassoOrigin != null)
                return _lassoOrigin.position;

            return transform.position + Vector3.up * _data.HoldHeight;
        }

        private Vector3 GetEnemyRopeCenter(EnemyController enemy)
        {
            if (enemy == null)
                return Vector3.zero;

            if (!enemy.TryGetRopeBounds(out Bounds bounds))
                return enemy.transform.position;

            return bounds.center;
        }

        private Vector3 GetPlanarDirectionTo(Vector3 position)
        {
            Vector3 direction = position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.001f)
                return transform.forward;

            return direction.normalized;
        }

        private void ResetLasso()
        {
            _targetEnemy = null;
            _grabbedEnemy = null;
            _state = LassoState.Idle;
            _orbit.ResetCharge();
            ChargeChanged?.Invoke(0f);
            _tension.Reset();
            _releaseRequested = false;
            _rope.Hide();
        }

        private void BreakRope()
        {
            EnemyController enemy = _grabbedEnemy;
            Vector3 breakPoint = enemy != null
                ? Vector3.Lerp(GetLassoOrigin(), GetEnemyRopeCenter(enemy), 0.5f)
                : GetLassoOrigin();

            if (enemy != null)
            {
                Vector3 dropDirection = GetPlanarDirectionTo(enemy.transform.position);
                enemy.Knockback(dropDirection * _data.BreakDropForce +
                                Vector3.up * (_data.BreakDropForce * _data.BreakUpwardRatio));
            }

            ResetLasso();
            _cooldownTimer = _data.Cooldown * _data.BreakCooldownMultiplier;
            _snapBurst.Play(breakPoint);
            RopeBroke?.Invoke();
        }

        // Level-based (not the release edge) on purpose: an edge fired while paused is swallowed (input is muted),
        // so an edge-only check would leave the enemy stuck in hand after resume. This catches the release on the
        // first live frame and stays false during the pause.
        private bool SlingshotReleased()
        {
            return _inputService.IsEnabled && !_inputService.IsSlingshotHeld;
        }

        private void TickCooldown()
        {
            if (_cooldownTimer > 0f)
                _cooldownTimer -= Time.deltaTime;
        }

        private enum LassoState
        {
            Idle,
            Throwing,
            Wrapping,
            Pulling,
            Spinning
        }
    }
}
