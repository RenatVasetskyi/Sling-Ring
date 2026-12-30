using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class ComboData
    {
        [Tooltip("Seconds within which the next kill keeps the combo chain alive.")]
        public float Window = 2.5f;

        [Tooltip("Highest score multiplier the combo can reach.")]
        public int MaxMultiplier = 8;
    }
}
