using Architecture.Services.Interfaces;
using Data;
using Game.Arena;
using Game.Arena.Interfaces;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    ///     Opens transient <see cref="Pit" /> hazards at a random size and lifetime. Placement lives in
    ///     <see cref="IPitPlacementFinder" />, cadence and cap in <see cref="CappedSpawnLoop" />.
    /// </summary>
    public class PitSpawner : IPitSpawner
    {
        private readonly GameSettings _gameSettings;
        private readonly CappedSpawnLoop _loop;
        private readonly IPitFactory _pitFactory;
        private readonly IPitPlacementFinder _placementFinder = new PitPlacementFinder();
        private Transform _parent;

        public PitSpawner(ICoroutineRunner coroutineRunner, IPitFactory pitFactory, GameSettings gameSettings,
            IPauseService pauseService)
        {
            _pitFactory = pitFactory;
            _gameSettings = gameSettings;
            _loop = new CappedSpawnLoop(coroutineRunner, pauseService,
                () => _gameSettings.PitData.SpawnInterval, () => _gameSettings.PitData.MaxActive, TrySpawn);
        }

        public void Initialize(Vector3 center, Transform player, Transform parent)
        {
            _parent = parent;
            _loop.Reset();
            _placementFinder.Initialize(center, player, _gameSettings.PitData,
                _gameSettings.SlingshotData.EnemyLayer);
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
            PitData data = _gameSettings.PitData;
            float scale = Random.Range(data.MinScale, data.MaxScale);
            float lifetime = Random.Range(data.MinLifetime, data.MaxLifetime);

            if (!_placementFinder.TryFind(scale, out Vector3 position))
                return false;

            Pit pit = _pitFactory.Create(position, scale, lifetime, _parent);

            if (pit == null)
                return false;

            pit.Despawned += OnPitDespawned;
            return true;
        }

        private void OnPitDespawned(Pit pit)
        {
            pit.Despawned -= OnPitDespawned;
            _loop.Release();
        }
    }
}
