using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class CameraData
    {
        [Header("Zoom")] public float DefaultZoom = 1f;

        public float MinZoom = 0.36f; // closest zoom-in (offset multiplier)
        public float MaxZoom = 1.38f;
        public float ZoomStep = 0.08f;
        public float ZoomSmoothTime = 0.22f;

        [Header("Shake")] public float DefaultShakeDuration = 0.18f;

        public float DefaultShakeStrength = 0.35f;
        public float ShakeFrequency = 35f;
        public float RopeBreakShakeDuration = 0.12f;
        public float RopeBreakShakeStrength = 0.32f;

        [Header("Player Hit FX")] public float PlayerHitShakeDuration = 0.15f;

        public float PlayerHitShakeStrength = 0.25f;

        [Header("Lasso Launch FX")] public Vector3 LaunchKickOffset = new(0f, 0.32f, -0.65f);

        public float LaunchKickDuration = 0.2f;
        public float LaunchShakeDuration = 0.12f;
        public float LaunchShakeStrength = 0.18f;

        [Tooltip("FOV delta punched on lasso launch (negative = quick zoom-in). Scaled by charge.")]
        public float LaunchFovPunch = -3f;

        public float LaunchFovDuration = 0.26f;
    }
}
