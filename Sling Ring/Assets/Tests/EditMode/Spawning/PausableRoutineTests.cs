using System.Collections;
using Architecture.Services.Interfaces;
using Game.Spawning;
using NSubstitute;
using NUnit.Framework;

namespace SlingRing.Tests.EditMode.Spawning
{
    /// <summary>
    ///     EditMode unit tests for <see cref="PausableRoutine" />. The coroutine runner is faked, so the tests step
    ///     the routine by hand instead of waiting for frames.
    /// </summary>
    [TestFixture]
    public class PausableRoutineTests
    {
        private ICoroutineRunner _coroutineRunner;
        private IPauseService _pauseService;
        private PausableRoutine _routine;
        private IEnumerator _started;

        [SetUp]
        public void CreateRoutine()
        {
            _started = null;
            _coroutineRunner = Substitute.For<ICoroutineRunner>();
            _coroutineRunner.StartCoroutine(Arg.Do<IEnumerator>(routine => _started = routine));
            _pauseService = Substitute.For<IPauseService>();
            _routine = new PausableRoutine(_coroutineRunner, _pauseService);
            _coroutineRunner.ClearReceivedCalls();
        }

        [Test]
        public void Start_RegistersWithThePauseService()
        {
            _routine.Start(TwoSteps());

            Assert.That(_routine.IsRunning, Is.True);
            _pauseService.Received(1).Register(_routine);
        }

        [Test]
        public void Start_WhileRunning_IsIgnored()
        {
            _routine.Start(TwoSteps());

            _routine.Start(TwoSteps());

            _coroutineRunner.Received(1).StartCoroutine(Arg.Any<IEnumerator>());
        }

        [Test]
        public void Start_AfterTheRoutineFinished_RunsAgain()
        {
            _routine.Start(TwoSteps());
            RunToTheEnd();

            Assert.That(_routine.IsRunning, Is.False);

            _routine.Start(TwoSteps());

            _coroutineRunner.Received(2).StartCoroutine(Arg.Any<IEnumerator>());
        }

        [Test]
        public void Stop_WhileRunning_StopsTheCoroutineAndLeavesThePauseService()
        {
            _routine.Start(TwoSteps());

            _routine.Stop();

            Assert.That(_routine.IsRunning, Is.False);
            _coroutineRunner.ReceivedWithAnyArgs(1).StopCoroutine(default);
            _pauseService.Received(1).Unregister(_routine);
        }

        [Test]
        public void Stop_NeverStarted_DoesNotTouchTheRunner()
        {
            _routine.Stop();

            _coroutineRunner.DidNotReceiveWithAnyArgs().StopCoroutine(default);
        }

        [Test]
        public void Wait_WhilePaused_NeverRunsOut()
        {
            IEnumerator wait = _routine.Wait(1e-6f);
            _routine.Pause();

            for (int i = 0; i < 1000; i++)
                Assert.That(wait.MoveNext(), Is.True);
        }

        [Test]
        public void Wait_ZeroSeconds_EndsAtOnce()
        {
            Assert.That(_routine.Wait(0f).MoveNext(), Is.False);
        }

        private void RunToTheEnd()
        {
            while (_started.MoveNext())
            {
            }
        }

        private static IEnumerator TwoSteps()
        {
            yield return null;
            yield return null;
        }
    }
}
