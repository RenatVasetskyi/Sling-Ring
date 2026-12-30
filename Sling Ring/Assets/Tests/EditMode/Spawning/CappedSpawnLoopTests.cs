using System.Collections;
using Architecture.Services.Interfaces;
using Game.Spawning;
using NSubstitute;
using NUnit.Framework;

namespace SlingRing.Tests.EditMode.Spawning
{
    /// <summary>
    ///     EditMode unit tests for <see cref="CappedSpawnLoop" />, the cadence behind pits, pickups and turrets. Each
    ///     step of the captured coroutine is one spawn interval.
    /// </summary>
    [TestFixture]
    public class CappedSpawnLoopTests
    {
        private int _attempts;
        private int _cap;
        private CappedSpawnLoop _loop;
        private bool _spawnSucceeds;
        private IEnumerator _started;

        [SetUp]
        public void StartLoop()
        {
            _attempts = 0;
            _cap = 2;
            _spawnSucceeds = true;
            ICoroutineRunner coroutineRunner = Substitute.For<ICoroutineRunner>();
            coroutineRunner.StartCoroutine(Arg.Do<IEnumerator>(routine => _started = routine));
            _loop = new CappedSpawnLoop(coroutineRunner, Substitute.For<IPauseService>(), () => 0f, () => _cap,
                TrySpawn);
            _loop.Start();
            _started.MoveNext(); // the loop waits for its first interval before it spawns anything
        }

        [Test]
        public void FirstInterval_NothingSpawnsBeforeItEnds()
        {
            Assert.That(_attempts, Is.Zero);
        }

        [Test]
        public void ManyIntervals_StopAtTheCap()
        {
            PassIntervals(5);

            Assert.That(_loop.Active, Is.EqualTo(2));
            Assert.That(_attempts, Is.EqualTo(2));
        }

        [Test]
        public void Release_AtTheCap_LetsTheNextOneIn()
        {
            PassIntervals(2);

            _loop.Release();
            PassIntervals(1);

            Assert.That(_loop.Active, Is.EqualTo(2));
            Assert.That(_attempts, Is.EqualTo(3));
        }

        [Test]
        public void FailedSpawn_DoesNotTakeASlot()
        {
            _spawnSucceeds = false;

            PassIntervals(3);

            Assert.That(_loop.Active, Is.Zero);
            Assert.That(_attempts, Is.EqualTo(3));
        }

        [Test]
        public void CapRaisedWhileRunning_TakesEffectOnTheNextInterval()
        {
            PassIntervals(2);

            _cap = 3;
            PassIntervals(1);

            Assert.That(_loop.Active, Is.EqualTo(3));
        }

        [Test]
        public void Release_WithNothingActive_NeverGoesNegative()
        {
            _loop.Release();

            Assert.That(_loop.Active, Is.Zero);
        }

        private void PassIntervals(int count)
        {
            for (int i = 0; i < count; i++)
                _started.MoveNext();
        }

        private bool TrySpawn()
        {
            _attempts++;
            return _spawnSucceeds;
        }
    }
}
