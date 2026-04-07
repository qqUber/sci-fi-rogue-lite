using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.VFX;

namespace SciFiRogueLite.VFX.Tests
{
    /// <summary>
    /// Tests for particle budget system.
    /// Per D-06: 40-50 max particles per biome (45 midpoint).
    /// Per D-07: Pool sharing across biomes (single global budget).
    /// </summary>
    [TestFixture]
    public class ParticleBudgetTests
    {
        private ParticleBudgetManager budgetManager;
        private GameObject managerObj;

        [SetUp]
        public void SetUp()
        {
            managerObj = new GameObject("ParticleBudgetManager");
            budgetManager = managerObj.AddComponent<ParticleBudgetManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (managerObj != null)
            {
                Object.DestroyImmediate(managerObj);
            }
            // Reset static instance
            ParticleBudgetManager.Instance = null;
        }

        /// <summary>
        /// Test 1: CanSpawn rejects when budget exhausted (D-06: 45 max).
        /// </summary>
        [Test]
        public void CanSpawn_RejectsAtBudgetLimit()
        {
            // Simulate hitting budget limit
            budgetManager.ForceSetCount(45);

            // Low priority should be rejected at budget limit
            bool canSpawn = budgetManager.CanSpawn(VFXPriority.Low);

            Assert.IsFalse(canSpawn, "Should reject spawn when at budget limit (45)");
        }

        /// <summary>
        /// Test 2: Critical priority always bypasses budget (explosions, boss effects).
        /// </summary>
        [Test]
        public void CriticalPriority_BypassesBudget()
        {
            // Simulate hitting budget limit
            budgetManager.ForceSetCount(45);

            // Critical priority should always pass
            bool canSpawn = budgetManager.CanSpawn(VFXPriority.Critical);

            Assert.IsTrue(canSpawn, "Critical priority should bypass budget limits");
        }

        /// <summary>
        /// Test 3: High priority effects use reserved budget slots.
        /// Per D-06: Top 10 slots reserved for critical effects.
        /// </summary>
        [Test]
        public void PriorityReservation_HighEffectsAllowed()
        {
            // Fill up to 35 (leaving 10 reserved for critical)
            budgetManager.ForceSetCount(35);

            // High priority should be allowed (uses reserved budget)
            bool canSpawnHigh = budgetManager.CanSpawn(VFXPriority.High);
            Assert.IsTrue(canSpawnHigh, "High priority should be allowed with reserved budget");

            // Fill up to 42 (exceeding high priority budget)
            budgetManager.ForceSetCount(42);

            // High priority should now be rejected
            bool canSpawnHighFull = budgetManager.CanSpawn(VFXPriority.High);
            Assert.IsFalse(canSpawnHighFull, "High priority should be rejected when reserved budget exhausted");
        }

        /// <summary>
        /// Test 4: Register increases count, Unregister decreases count.
        /// </summary>
        [Test]
        public void RegisterUnregister_UpdatesCount()
        {
            // Create a mock particle system
            var psObj = new GameObject("TestPS");
            var ps = psObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.maxParticles = 10;

            int initialCount = budgetManager.GetActiveParticleCount();

            // Register should increase count
            budgetManager.RegisterParticleEffect(ps);
            Assert.AreEqual(initialCount + 10, budgetManager.GetActiveParticleCount(),
                "Register should increase particle count");

            // Unregister should decrease count
            budgetManager.UnregisterParticleEffect(ps);
            Assert.AreEqual(initialCount, budgetManager.GetActiveParticleCount(),
                "Unregister should decrease particle count");

            // Cleanup
            Object.DestroyImmediate(psObj);
        }

        /// <summary>
        /// Test 5: Multiple register/unregister cycles maintain accurate count.
        /// </summary>
        [Test]
        public void BudgetTracking_AccurateCount()
        {
            var ps1Obj = new GameObject("TestPS1");
            var ps1 = ps1Obj.AddComponent<ParticleSystem>();
            var main1 = ps1.main;
            main1.maxParticles = 10;

            var ps2Obj = new GameObject("TestPS2");
            var ps2 = ps2Obj.AddComponent<ParticleSystem>();
            var main2 = ps2.main;
            main2.maxParticles = 20;

            // Register both
            budgetManager.RegisterParticleEffect(ps1);
            budgetManager.RegisterParticleEffect(ps2);
            Assert.AreEqual(30, budgetManager.GetActiveParticleCount(),
                "Should track 30 particles after registering both");

            // Unregister first
            budgetManager.UnregisterParticleEffect(ps1);
            Assert.AreEqual(20, budgetManager.GetActiveParticleCount(),
                "Should track 20 particles after unregistering first");

            // Register first again
            budgetManager.RegisterParticleEffect(ps1);
            Assert.AreEqual(30, budgetManager.GetActiveParticleCount(),
                "Should track 30 particles after re-registering first");

            // Unregister both
            budgetManager.UnregisterParticleEffect(ps1);
            budgetManager.UnregisterParticleEffect(ps2);
            Assert.AreEqual(0, budgetManager.GetActiveParticleCount(),
                "Should track 0 particles after unregistering both");

            // Cleanup
            Object.DestroyImmediate(ps1Obj);
            Object.DestroyImmediate(ps2Obj);
        }
    }
}
