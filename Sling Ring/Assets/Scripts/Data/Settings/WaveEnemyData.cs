using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class WaveEnemyData
    {
        public EnemyTypeId Type = EnemyTypeId.Standard;
        [Min(1)] public int Count = 3;
    }
}
