using System;

namespace Data
{
    [Serializable]
    public class PickupData
    {
        public float RotateSpeed = 120f;
        public float BobHeight = 0.25f;
        public float BobSpeed = 3f;
        public int HealthAmount = 1;
        public string RareSpawnMessage = "Health Orb spawned!";
        public float SpawnToastDuration = 1.5f;
    }
}
