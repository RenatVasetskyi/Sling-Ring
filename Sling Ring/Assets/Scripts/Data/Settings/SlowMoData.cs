using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class SlowMoData
    {
        [Range(0.05f, 1f)] public float Scale = 0.4f;
        public float Duration = 0.22f;

        [Tooltip("Launch charge (0-1) at/above which a big fling triggers slow-mo.")] [Range(0f, 1f)]
        public float LaunchChargeThreshold = 0.85f;

        [Tooltip("Minimum seconds between launch-triggered slow-mos.")]
        public float Cooldown = 1.4f;

        [Tooltip("Slow-mo scale when a wave is cleared — its last enemy dies in slow motion (lower = slower).")]
        [Range(0.05f, 1f)] public float WaveClearScale = 0.3f;

        [Tooltip("How long the wave-clear slow-mo lasts (unscaled seconds).")]
        public float WaveClearDuration = 0.55f;
    }
}
