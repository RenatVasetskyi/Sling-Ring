using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class PitData
    {
        [Header("Spawn")] [Tooltip("Seconds between pit spawn attempts.")]
        public float SpawnInterval = 5f;

        [Tooltip("Max pits open at once.")] public int MaxActive = 3;

        [Tooltip("Inner/outer ring (from arena center) where pits can appear.")]
        public float MinRadius = 4f;

        public float MaxRadius = 18f;

        [Tooltip("Pits never spawn closer than this (horizontal) to the player.")]
        public float MinPlayerDistance = 3.5f;

        [Tooltip(
            "Extra clearance (beyond the pit's own radius) kept from the player and every enemy, so a pit never opens right on top of someone.")]
        public float SpawnClearance = 1.5f;

        [Tooltip("The pit prefab's base trigger-collider radius (scaled by spawn scale) — the clearance placement keeps around it. Match the pit prefab's CapsuleCollider.")]
        public float TriggerRadius = 2.5f;

        [Tooltip("Height (Y) pits sit at, just above the floor.")]
        public float SpawnHeight = 0.05f;

        [Header("Size / Lifetime")] [Tooltip("Random uniform scale each pit spawns at (bigger = wider catch zone).")]
        public float MinScale = 0.7f;

        public float MaxScale = 1.8f;

        [Tooltip("Seconds an unused pit stays open before it closes on its own.")]
        public float MinLifetime = 6f;

        public float MaxLifetime = 11f;

        [Header("Suck-In")]
        [Tooltip("Speed the swallowed enemy is drawn to the pit center and sinks straight down into the maw.")]
        public float SuckDown = 4f;
    }
}
