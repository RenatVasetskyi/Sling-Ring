using Game.Enemy;
using NUnit.Framework;

namespace SlingRing.Tests.EditMode.Enemy
{
    /// <summary>EditMode unit tests for <see cref="SpawnVariation" />: speed and size always move in opposite directions.</summary>
    [TestFixture]
    public class SpawnVariationTests
    {
        private const float Tolerance = 1e-4f;

        [TestCase(0f, 0.75f, 1.2f)]
        [TestCase(0.5f, 1f, 1f)]
        [TestCase(1f, 1.25f, 0.8f)]
        public void FromRoll_FasterMeansSmaller(float roll, float expectedSpeed, float expectedSize)
        {
            SpawnVariation variation = SpawnVariation.FromRoll(roll, 0.25f, 0.2f);

            Assert.That(variation.Speed, Is.EqualTo(expectedSpeed).Within(Tolerance));
            Assert.That(variation.Size, Is.EqualTo(expectedSize).Within(Tolerance));
        }

        [Test]
        public void FromRoll_ZeroSpread_LeavesEveryEnemyTheSame()
        {
            SpawnVariation variation = SpawnVariation.FromRoll(0.9f, 0f, 0f);

            Assert.That(variation.Speed, Is.EqualTo(1f));
            Assert.That(variation.Size, Is.EqualTo(1f));
        }
    }
}
