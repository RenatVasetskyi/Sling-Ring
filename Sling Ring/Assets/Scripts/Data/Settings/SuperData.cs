using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class SuperData
    {
        [Header("Charge")] [Tooltip("Kills needed to fill the super meter.")]
        public int KillsToCharge = 10;

        [Header("Ultimate — Shockwave")] [Tooltip("Radius around the player that the ultimate flings enemies within.")]
        public float Radius = 12f;

        [Tooltip("Outward launch speed applied to caught enemies.")]
        public float LaunchSpeed = 22f;

        [Tooltip("Upward launch ratio (arc height) on top of the outward speed.")]
        public float UpwardRatio = 0.4f;

        [Tooltip("How long caught enemies stay airborne / launched.")]
        public float LaunchDuration = 1f;

        [Header("Ultimate — Juice")] public float ShakeDuration = 0.4f;

        public float ShakeStrength = 0.7f;
        [Range(0.05f, 1f)] public float SlowMoScale = 0.35f;
        public float SlowMoDuration = 0.4f;
    }
}
