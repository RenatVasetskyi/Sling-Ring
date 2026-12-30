using System;
using Architecture.Services.Interfaces;
using Data;
using Game.Pickups;
using Game.Pickups.Interfaces;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Spawning
{
    /// <summary>
    ///     Drops health orbs on clear spots of the arena and announces each one for the HUD toast. Cadence and cap
    ///     live in <see cref="CappedSpawnLoop" />.
    /// </summary>
    public class PickupSpawner : IPickupSpawner
    {
        private readonly GameSettings _gameSettings;
        private readonly CappedSpawnLoop _loop;
        private readonly IPickupFactory _pickupFactory;
        private readonly ISafeSpawnFinder _placementFinder = new SafeSpawnFinder();
        private float _spawnHeightOffset;
        private Transform _spawnParent;

        public event Action<string, float> PickupSpawned;

        public PickupSpawner(ICoroutineRunner coroutineRunner, IPickupFactory pickupFactory, GameSettings gameSettings,
            IPauseService pauseService)
        {
            _pickupFactory = pickupFactory;
            _gameSettings = gameSettings;
            _loop = new CappedSpawnLoop(coroutineRunner, pauseService,
                () => _gameSettings.SpawnData.PickupSpawnDelay, () => _gameSettings.SpawnData.MaxPickups, TrySpawn);
        }

        public void Initialize(Vector3 center, Transform player, Transform spawnParent, float spawnHeightOffset)
        {
            _spawnParent = spawnParent;
            _spawnHeightOffset = spawnHeightOffset;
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

            Vector3 spawnPosition = position + Vector3.up * _spawnHeightOffset;
            Quaternion rotation = Quaternion.Euler(0f, Random.value * 360f, 0f);
            HealthOrbPickup pickup = _pickupFactory.CreateHealthOrb(spawnPosition, rotation, _spawnParent);

            if (pickup == null)
                return false;

            pickup.Collected += OnPickupCollected;
            PickupSpawned?.Invoke(_gameSettings.PickupData.RareSpawnMessage,
                _gameSettings.PickupData.SpawnToastDuration);
            return true;
        }

        private void OnPickupCollected(HealthOrbPickup pickup)
        {
            pickup.Collected -= OnPickupCollected;
            _loop.Release();
        }
    }
}
