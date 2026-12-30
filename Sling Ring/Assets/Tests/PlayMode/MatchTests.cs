using System;
using System.Collections;
using System.Collections.Generic;
using Architecture.Services.Interfaces;
using Game.Enemy;
using Game.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Zenject;
using Object = UnityEngine.Object;

namespace SlingRing.Tests.PlayMode
{
    /// <summary>
    ///     PlayMode tests on a real match: the actual Game scene, both DI containers, physics and NavMesh. Only the
    ///     thumb on the lasso button is faked. Any exception or error log during a match fails the test on its own.
    /// </summary>
    [TestFixture]
    public class MatchTests
    {
        private const float Timeout = 20f;

        private FakeThumb _thumb;
        private PlayerController _player;

        [UnitySetUp]
        public IEnumerator StartMatch()
        {
            // The first launch always goes Boot -> menu, so a match loaded before that would be thrown away by it.
            if (!ProjectContext.HasInstance)
            {
                yield return SceneManager.LoadSceneAsync("Boot");
                yield return WaitFor(() => SceneManager.GetActiveScene().name == "MainMenu", "the main menu");
            }

            yield return SceneManager.LoadSceneAsync("Game");
            yield return WaitFor(() => Object.FindFirstObjectByType<PlayerController>() != null, "the player");
            _player = Object.FindFirstObjectByType<PlayerController>();
            _thumb = new FakeThumb();
            Resolve<IInputService>().SetTouchInput(_thumb);
        }

        [UnityTearDown]
        public IEnumerator LeaveMatch()
        {
            Resolve<IPauseService>().Unpause();
            Scene empty = SceneManager.CreateScene("After " + Guid.NewGuid());
            Scene match = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(match);
        }

        [UnityTest]
        public IEnumerator Lasso_HoldAndRelease_GrabsSpinsAndLaunchesAnEnemy()
        {
            bool grabbed = false;
            float launchCharge = -1f;
            _player.Slingshot.EnemyGrabbed += () => grabbed = true;
            _player.Slingshot.EnemyLaunched += charge => launchCharge = charge;

            yield return WaitFor(() => EnemyInReach(4f) != null, "an enemy in reach");
            _thumb.Press();
            yield return WaitFor(() => grabbed, "the enemy to be pulled in");
            EnemyController held = FindHeldEnemy();
            Assert.That(held, Is.Not.Null);

            yield return new WaitForSeconds(0.5f);
            _thumb.Release();
            yield return WaitFor(() => launchCharge > 0f, "the launch");
            yield return new WaitForFixedUpdate();

            Assert.That(held.IsGrabbed, Is.False);
            Assert.That(held.GetComponent<Rigidbody>().linearVelocity.magnitude, Is.GreaterThan(1f));
        }

        [UnityTest]
        public IEnumerator Kill_AfterTheDeathAnimation_ReturnsTheEnemyToThePool()
        {
            yield return WaitFor(() => AnyEnemy() != null, "the first enemy");
            EnemyController enemy = AnyEnemy();
            List<string> events = new();
            enemy.Died += _ => events.Add("died");
            enemy.Destroyed += _ => events.Add("destroyed");

            enemy.Kill();
            Assert.That(enemy.IsTargetable, Is.False);
            yield return WaitFor(() => !enemy.gameObject.activeSelf, "the corpse to be pooled");

            Assert.That(events, Is.EqualTo(new[] { "died", "destroyed" }));
        }

        [UnityTest]
        public IEnumerator Ringout_IntoAPit_ReturnsTheEnemyToThePool()
        {
            yield return WaitFor(() => AnyEnemy() != null, "the first enemy");
            EnemyController enemy = AnyEnemy();

            enemy.FallIntoPit(enemy.transform.position, 4f);

            Assert.That(enemy.IsTargetable, Is.False);
            yield return WaitFor(() => !enemy.gameObject.activeSelf, "the rung-out enemy to be pooled");
        }

        [UnityTest]
        public IEnumerator Knockback_WhenItWearsOff_TheEnemyHuntsAgain()
        {
            yield return WaitFor(() => AnyEnemy() != null, "the first enemy");
            EnemyController enemy = AnyEnemy();
            Vector3 away = (enemy.transform.position - _player.transform.position).normalized;

            enemy.Knockback(Vector3.up * 3f + away);
            yield return new WaitForSeconds(1.5f);
            float before = DistanceToPlayer(enemy);
            yield return new WaitForSeconds(1f);

            Assert.That(DistanceToPlayer(enemy), Is.LessThan(before));
        }

        [UnityTest]
        public IEnumerator Pause_FreezesTheEnemyInPlace_AndResumeLetsItGo()
        {
            yield return WaitFor(() => AnyEnemy() != null, "the first enemy");
            EnemyController enemy = AnyEnemy();
            yield return new WaitForSeconds(0.5f);
            IPauseService pauseService = Resolve<IPauseService>();

            pauseService.Pause();
            Vector3 frozenAt = enemy.transform.position;
            yield return new WaitForSeconds(0.5f);
            float driftWhilePaused = Vector3.Distance(enemy.transform.position, frozenAt);
            pauseService.Unpause();
            yield return new WaitForSeconds(0.5f);

            Assert.That(Time.timeScale, Is.EqualTo(1f), "the pause must not touch timeScale");
            Assert.That(driftWhilePaused, Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(enemy.transform.position, frozenAt), Is.GreaterThan(0.1f));
        }

        private static T Resolve<T>()
        {
            return ProjectContext.Instance.Container.Resolve<T>();
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float deadline = Time.realtimeSinceStartup + Timeout;

            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), $"Timed out waiting for {what}.");
                yield return null;
            }
        }

        private static EnemyController AnyEnemy()
        {
            return FindEnemy(enemy => enemy.IsTargetable);
        }

        private static EnemyController FindHeldEnemy()
        {
            return FindEnemy(enemy => enemy.IsGrabbed);
        }

        private EnemyController EnemyInReach(float radius)
        {
            return FindEnemy(enemy => enemy.IsTargetable && DistanceToPlayer(enemy) < radius);
        }

        private static EnemyController FindEnemy(Predicate<EnemyController> match)
        {
            return Array.Find(Object.FindObjectsByType<EnemyController>(FindObjectsSortMode.None), match);
        }

        private float DistanceToPlayer(EnemyController enemy)
        {
            return Vector3.Distance(enemy.transform.position, _player.transform.position);
        }

        private sealed class FakeThumb : ITouchInput
        {
            private int _pressedFrame = -1;
            private int _releasedFrame = -1;

            public bool DashPressedThisFrame => false;
            public bool LassoHeld { get; private set; }
            public bool LassoPressedThisFrame => Time.frameCount == _pressedFrame;
            public bool LassoReleasedThisFrame => Time.frameCount == _releasedFrame;
            public Vector2 Move => Vector2.zero;
            public bool UltimatePressedThisFrame => false;

            public void Press()
            {
                LassoHeld = true;
                _pressedFrame = Time.frameCount + 1;
            }

            public void Release()
            {
                LassoHeld = false;
                _releasedFrame = Time.frameCount + 1;
            }
        }
    }
}
