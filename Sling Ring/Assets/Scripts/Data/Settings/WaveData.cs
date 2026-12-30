using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class WaveData
    {
        [Min(0f)] public float DelayBeforeWave = 2.5f;
        [Min(0.05f)] public float SpawnInterval = 1f;
        public WaveEnemyData[] Enemies;
    }
}
