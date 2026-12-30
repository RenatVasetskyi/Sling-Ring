using System;
using System.Collections;
using Architecture.Services.Interfaces;

namespace Game.Spawning
{
    /// <summary>
    ///     The cadence shared by pits, pickups and turrets: wait an interval, then spawn one if fewer than the cap
    ///     are alive. The owner supplies what to spawn and calls <see cref="Release" /> when one is gone. Interval
    ///     and cap are read on every pass, so tuning the config in play mode takes effect on the next spawn.
    /// </summary>
    public sealed class CappedSpawnLoop
    {
        private readonly Func<int> _getCap;
        private readonly Func<float> _getInterval;
        private readonly PausableRoutine _routine;
        private readonly Func<bool> _trySpawn;

        public int Active { get; private set; }

        public CappedSpawnLoop(ICoroutineRunner coroutineRunner, IPauseService pauseService, Func<float> getInterval,
            Func<int> getCap, Func<bool> trySpawn)
        {
            _routine = new PausableRoutine(coroutineRunner, pauseService);
            _getInterval = getInterval;
            _getCap = getCap;
            _trySpawn = trySpawn;
        }

        public void Start()
        {
            _routine.Start(Loop());
        }

        public void Stop()
        {
            _routine.Stop();
        }

        public void Reset()
        {
            Active = 0;
        }

        public void Release()
        {
            Active = Math.Max(0, Active - 1);
        }

        private IEnumerator Loop()
        {
            while (true)
            {
                yield return _routine.Wait(_getInterval());

                if (Active < _getCap() && _trySpawn())
                    Active++;
            }
        }
    }
}
