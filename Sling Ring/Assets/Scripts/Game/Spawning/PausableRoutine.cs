using System.Collections;
using Architecture.Services.Interfaces;
using UnityEngine;

namespace Game.Spawning
{
    /// <summary>
    ///     One restartable coroutine for a plain-C# system, tied to the mechanical pause: it registers with the
    ///     <see cref="IPauseService" /> only while it runs, and every <see cref="Wait" /> holds its remaining time
    ///     under a pause instead of restarting the interval.
    /// </summary>
    public sealed class PausableRoutine : IPausable
    {
        private readonly ICoroutineRunner _coroutineRunner;
        private readonly IPauseService _pauseService;
        private Coroutine _coroutine;
        private bool _paused;

        public bool IsRunning { get; private set; }

        public PausableRoutine(ICoroutineRunner coroutineRunner, IPauseService pauseService)
        {
            _coroutineRunner = coroutineRunner;
            _pauseService = pauseService;
        }

        public void Start(IEnumerator routine)
        {
            if (IsRunning)
                return;

            IsRunning = true;
            _coroutine = _coroutineRunner.StartCoroutine(Run(routine));
            _pauseService.Register(this);
        }

        public void Stop()
        {
            _pauseService.Unregister(this);
            _paused = false;

            if (!IsRunning)
                return;

            IsRunning = false;
            _coroutineRunner.StopCoroutine(_coroutine);
            _coroutine = null;
        }

        public void Pause()
        {
            _paused = true;
        }

        public void Resume()
        {
            _paused = false;
        }

        public IEnumerator Wait(float seconds)
        {
            float remaining = seconds;

            while (remaining > 0f)
            {
                if (!_paused)
                    remaining -= Time.deltaTime;

                yield return null;
            }
        }

        private IEnumerator Run(IEnumerator routine)
        {
            while (routine.MoveNext())
                yield return routine.Current;

            IsRunning = false;
        }
    }
}
