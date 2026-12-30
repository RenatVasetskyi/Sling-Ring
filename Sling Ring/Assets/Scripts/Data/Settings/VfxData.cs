using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class VfxData
    {
        [Header("Floating Score Text")] public float FloatingTextLifetime = 0.9f;

        public float FloatingTextRiseSpeed = 1.6f;
        public Color FloatingTextColor = new(1f, 0.92f, 0.4f, 1f);
    }
}
