using Data;
using Game.Enemy.Behaviors;
using Game.Player;
using UnityEngine;

namespace Game.Enemy.Interfaces
{
    /// <summary>
    ///     What the enemy states need from the actor itself: who it hunts, what type it is, and the few steps of
    ///     dying that touch health, score and the pool. <see cref="EnemyController" /> implements it explicitly, so
    ///     none of this shows up on its public API.
    /// </summary>
    public interface IEnemyHost
    {
        IEnemyBehavior Behavior { get; }
        bool IsDead { get; }

        /// <summary>Null once the player is dead, so every state stops hunting a corpse.</summary>
        PlayerController PlayerTarget { get; }

        Transform Target { get; }
        EnemyTypeData TypeData { get; }

        /// <summary>Marks the enemy dead and awards the ring-out; called once, on entering the ring-out state.</summary>
        void ResolveRingout();

        void ReturnToPool();

        /// <summary>Pools the corpse as soon as the visual reports its death animation is over.</summary>
        void StartDeathReturn();

        void StartRingout();
    }
}
