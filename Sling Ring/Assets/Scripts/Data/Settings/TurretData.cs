using System;
using UnityEngine;

namespace Data
{
    /// <summary>
    ///     Config for the stationary turrets that spawn on the map and shoot the player (not enemies).
    ///     Consumed by <see cref="Game.Turrets.TurretSpawner" /> / <see cref="Game.Turrets.Turret" />.
    /// </summary>
    [Serializable]
    public class TurretData
    {
        [Header("Spawn")] [Tooltip("Seconds between turret spawn attempts.")]
        public float SpawnInterval = 10f;

        [Tooltip("Max turrets alive at once.")] public int MaxActive = 1;

        [Tooltip("Seconds a turret lives before it self-destructs (with a collapse animation).")]
        public float Lifetime = 7f;

        [Header("Fire")] [Tooltip("Seconds between shots.")]
        public float FireInterval = 1.5f;

        [Tooltip("How fast the head swivels to track the player (lerp speed).")]
        public float AimSpeed = 4f;

        [Tooltip("Height above the target's feet the turret aims at (0.6 = torso, not feet).")]
        public float AimHeightOffset = 0.6f;

        [Header("Bullet")] public float BulletSpeed = 11f;
        public int BulletDamage = 1;

        [Tooltip("Seconds a bullet lives before it despawns if it hits nothing.")]
        public float BulletLifetime = 4f;

        [Header("Destruct")] [Tooltip("Angle the barrel droops just before the turret collapses (degrees).")]
        public float DestructDroopAngle = -45f;

        [Tooltip("Seconds the barrel takes to droop.")]
        public float DestructDroopDuration = 0.18f;

        [Tooltip("Seconds the turret takes to crumble down + sink.")]
        public float DestructCollapseDuration = 0.4f;

        [Tooltip("How far the turret sinks into the ground as it collapses.")]
        public float DestructSinkDepth = 0.35f;
    }
}
