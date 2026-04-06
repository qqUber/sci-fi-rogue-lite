using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Combat.Tests
{
    [TestFixture]
    public class CameraShakeTests
    {
        private GameObject cameraObj;
        private CameraShake cameraShake;

        [SetUp]
        public void SetUp()
        {
            cameraObj = new GameObject("TestCamera");
            cameraObj.AddComponent<Camera>();
            cameraShake = cameraObj.AddComponent<CameraShake>();
        }

        [TearDown]
        public void TearDown()
        {
            if (cameraObj != null)
            {
                Object.DestroyImmediate(cameraObj);
            }
        }

        [Test]
        public void Shake_WithValidParams_ProducesShake()
        {
            // Test 1: Shake(0.15f, 0.15f) produces shake that decays over 0.15s
            cameraShake.Shake(0.15f, 0.15f);
            
            Assert.IsTrue(cameraShake.IsShaking, "Camera should be shaking after Shake() call");
        }

        [Test]
        public void Shake_MultipleShakes_StackUpToIntensityCap()
        {
            // Test 2: Multiple simultaneous shakes stack up to intensity cap (0.5f)
            cameraShake.Shake(0.3f, 0.2f);
            cameraShake.Shake(0.3f, 0.2f);
            
            Assert.IsTrue(cameraShake.IsShaking, "Camera should be shaking with stacked shakes");
            Assert.LessOrEqual(cameraShake.CurrentIntensity, 0.5f, "Intensity should be capped at 0.5f");
        }

        [Test]
        public void Shake_ClampsIntensityToMax()
        {
            // Test: Excessive intensity is clamped
            cameraShake.Shake(1.0f, 0.2f);
            
            Assert.LessOrEqual(cameraShake.CurrentIntensity, 0.5f, "Intensity should be clamped to max 0.5f");
        }

        [Test]
        public void Shake_DecaysOverDuration()
        {
            // Test: Shake intensity decays over time
            cameraShake.Shake(0.15f, 0.15f);
            float initialIntensity = cameraShake.CurrentIntensity;
            
            // Simulate time passing
            for (int i = 0; i < 10; i++)
            {
                cameraShake.ManualUpdate(0.02f);
            }
            
            Assert.Less(cameraShake.CurrentIntensity, initialIntensity, "Intensity should decay over time");
        }

        [Test]
        public void StopShake_StopsImmediately()
        {
            cameraShake.Shake(0.3f, 0.5f);
            Assert.IsTrue(cameraShake.IsShaking);
            
            cameraShake.StopShake();
            
            Assert.IsFalse(cameraShake.IsShaking, "Shake should stop immediately after StopShake()");
            Assert.AreEqual(0f, cameraShake.CurrentIntensity, "Intensity should be zero after stop");
        }

        [Test]
        public void Shake_UsesPerlinNoiseForDirection()
        {
            // Test 4: Shake uses perlin noise for smooth direction
            cameraShake.Shake(0.3f, 0.5f);
            
            Vector2 offset1 = cameraShake.GetShakeOffset();
            cameraShake.ManualUpdate(0.01f);
            Vector2 offset2 = cameraShake.GetShakeOffset();
            
            // Perlin noise should produce smooth transitions
            Assert.AreNotEqual(offset1, offset2, "Shake offset should change over time");
        }
    }
}
