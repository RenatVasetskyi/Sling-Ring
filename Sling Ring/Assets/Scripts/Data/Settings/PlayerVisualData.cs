using System;
using UnityEngine;

namespace Data
{
    /// <summary>
    ///     The player model's locomotion-blend knobs, read by <c>CowboyVisual</c> to drive its Animator Speed
    ///     parameter. (The enemy model — <c>SkeletonEnemyVisual</c> — samples raw movement instead and needs no
    ///     equivalent data, so there is deliberately no <c>EnemyVisualData</c>.)
    /// </summary>
    [Serializable]
    public class PlayerVisualData
    {
        [Tooltip("Planar speed below which the model stays in Idle (dead-zone before the run blend starts).")]
        public float MoveThreshold = 0.25f;

        [Tooltip("Planar speed that maps to the full run-blend — the model's Speed anim param saturates here.")]
        public float MoveAnimationMaxSpeed = 4.5f;
    }
}
