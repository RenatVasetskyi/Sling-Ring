using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class SpawnData
    {
        public float EnemySpawnDelay = 2.2f;
        public float PickupSpawnDelay = 15f;
        public int MaxEnemies = 8;
        public int MaxPickups = 1;
        public float WavePollInterval = 0.25f;

        [Tooltip(
            "Enemies won't spawn at points closer than this (horizontal) to the player, so they never pop up right on top of you.")]
        public float MinPlayerSpawnDistance = 5f;
    }
}
