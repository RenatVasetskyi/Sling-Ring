using System;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class StarThresholdData
    {
        [Tooltip("Finish with at least this fraction of max health for 3 stars (0.999 = effectively untouched).")]
        public float ThreeStarHealthRatio = 0.999f;

        [Tooltip("Finish with at least this fraction of max health for 2 stars; below it is 1 star.")]
        public float TwoStarHealthRatio = 0.5f;
    }
}
