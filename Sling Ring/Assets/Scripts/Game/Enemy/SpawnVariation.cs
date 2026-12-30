using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    ///     Speed and size rolled together for one spawn. Both come from the same roll in opposite directions, so the
    ///     fast enemies are always the small ones and the player can read speed from the silhouette.
    /// </summary>
    public readonly struct SpawnVariation
    {
        public static readonly SpawnVariation None = new(1f, 1f);

        public readonly float Size;
        public readonly float Speed;

        private SpawnVariation(float speed, float size)
        {
            Speed = speed;
            Size = size;
        }

        public static SpawnVariation FromRoll(float roll, float speedSpread, float sizeSpread)
        {
            return new SpawnVariation(
                Mathf.Lerp(1f - speedSpread, 1f + speedSpread, roll),
                Mathf.Lerp(1f + sizeSpread, 1f - sizeSpread, roll));
        }
    }
}
