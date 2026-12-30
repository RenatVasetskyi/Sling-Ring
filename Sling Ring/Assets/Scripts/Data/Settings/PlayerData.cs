using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class PlayerData
    {
        [Header("Movement")] public float MoveSpeed = 6f;
        public float RotationSpeed = 720f;
        public float ExtraGravity = 35f;

        [Header("Health / Hit")] public int MaxHealth = 3;
        public float HitInvulnerability = 0.65f;
        public float HitKnockbackForce = 5f;
        public float HitKnockbackDuration = 0.18f;

        [Header("Dash / Dodge")] [Tooltip("Burst speed during a dash (vs MoveSpeed for normal movement).")]
        public float DashSpeed = 24f;

        [Tooltip("How long the dash burst lasts.")]
        public float DashDuration = 0.18f;

        [Tooltip("Seconds before the player can dash again.")]
        public float DashCooldown = 0.9f;

        [Tooltip("Invulnerability window granted by a dash (dodge i-frames).")]
        public float DashInvulnerability = 0.3f;
    }
}
