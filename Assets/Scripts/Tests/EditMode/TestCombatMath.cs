using NUnit.Framework;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Tests
{
    [TestFixture]
    public class TestCombatMath
    {
        [Test]
        public void CalculateFinalDamage_CriticalHit_UsesGddMultiplier()
        {
            float damage = CombatMath.CalculateFinalDamage(
                10f,
                1f,
                0f,
                CombatMath.CRITICAL_BASE_MULTIPLIER,
                true,
                0f,
                12345);

            Assert.That(damage, Is.GreaterThanOrEqualTo(18f),
                "Critical hits should produce a clearly higher result than base damage.");
        }

        [Test]
        public void CalculateFinalDamage_ResistanceCannotReduceBelowMinimumFloor()
        {
            float damage = CombatMath.CalculateFinalDamage(
                1f,
                1f,
                CombatMath.MAX_RESISTANCE,
                CombatMath.CRITICAL_BASE_MULTIPLIER,
                false,
                0f,
                9876);

            Assert.That(damage, Is.GreaterThanOrEqualTo(1f),
                "Damage floor must remain at 1 even versus high resistance.");
        }

        [Test]
        public void RollCritical_WithSeed_IsDeterministic()
        {
            bool first = CombatMath.RollCritical(0.5f, 4242);
            bool second = CombatMath.RollCritical(0.5f, 4242);

            Assert.That(first, Is.EqualTo(second),
                "Seeded critical rolls must be deterministic.");
        }
    }
}
