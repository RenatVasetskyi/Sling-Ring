using Architecture.Services.Interfaces;
using Data;
using Game.Spawning;
using UnityEngine;

namespace Game.Turrets
{
    /// <summary>
    ///     Places stationary <see cref="Turret" />s on clear spots of the arena. Cadence and cap live in
    ///     <see cref="CappedSpawnLoop" />; a turret that self-destructs frees its slot for the next one.
    /// </summary>
    public class TurretSpawner : ITurretSpawner
    {
        private readonly GameSettings _gameSettings;
        private readonly CappedSpawnLoop _loop;
        private readonly ISafeSpawnFinder _placementFinder = new SafeSpawnFinder();
        private readonly ITurretFactory _turretFactory;
        private Transform _parent;
        private Transform _player;

        public TurretSpawner(ICoroutineRunner coroutineRunner, ITurretFactory turretFactory, GameSettings gameSettings,
            IPauseService pauseService)
        {
            _turretFactory = turretFactory;
            _gameSettings = gameSettings;
            _loop = new CappedSpawnLoop(coroutineRunner, pauseService,
                () => _gameSettings.TurretData.SpawnInterval, () => _gameSettings.TurretData.MaxActive, TrySpawn);
        }

        public void Initialize(Vector3 center, Transform player, Transform parent)
        {
            _player = player;
            _parent = parent;
            _loop.Reset();
            _placementFinder.Initialize(center, player, _gameSettings.SpawnAreaData,
                _gameSettings.SlingshotData.SpawnBlockerMask);
        }

        public void StartSpawn()
        {
            _loop.Start();
        }

        public void StopSpawn()
        {
            _loop.Stop();
        }

        private bool TrySpawn()
        {
            if (!_placementFinder.TryFind(out Vector3 position))
                return false;

            Turret turret = _turretFactory.CreateTurret(position, _parent, _player);

            if (turret == null)
                return false;

            turret.Despawned += OnTurretDespawned;
            return true;
        }

        private void OnTurretDespawned(Turret turret)
        {
            turret.Despawned -= OnTurretDespawned;
            _loop.Release();
        }
    }
}
