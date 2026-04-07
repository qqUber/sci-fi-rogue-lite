using NUnit.Framework;
using UnityEngine;
using System.Collections;

namespace SciFiRogueLite.Performance.Tests
{
    /// <summary>
    /// Tests for DynamicResolutionScaler - validates PERF-001 requirements:
    /// - D-01: Linear scaling 100% → 50% (0.5-1.0 range)
    /// - D-02: Scale down when FPS < 55, scale up when FPS > 58
    /// - D-03: 2 second stable delay before scaling up
    /// </summary>
    [TestFixture]
    public class DynamicResolutionTests
    {
        private GameObject testObject;
        private MockPerformanceMonitor mockMonitor;
        private DynamicResolutionScaler scaler;

        [SetUp]
        public void SetUp()
        {
            testObject = new GameObject("TestDynamicResolution");
            mockMonitor = testObject.AddComponent<MockPerformanceMonitor>();
            scaler = testObject.AddComponent<DynamicResolutionScaler>();
            
            // Inject mock monitor
            scaler.SetPerformanceMonitor(mockMonitor);
        }

        [TearDown]
        public void TearDown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
            // Reset render scale to default
            QualitySettings.renderScale = 1.0f;
        }

        /// <summary>
        /// Test 1: ScaleDownWhenFPSBelow55
        /// Simulate FPS below 55, verify render scale decreases by 5% steps
        /// Validates D-02 threshold and D-01 linear scaling
        /// </summary>
        [Test]
        public void ScaleDownWhenFPSBelow55()
        {
            // Arrange
            mockMonitor.SetFPS(50f); // Below 55 threshold
            float initialScale = QualitySettings.renderScale;
            
            // Simulate multiple frames to allow scale down
            for (int i = 0; i < 120; i++) // ~2 seconds at 60fps
            {
                scaler.Tick();
            }
            
            // Assert - scale should have decreased by at least 5%
            Assert.Less(QualitySettings.renderScale, initialScale, 
                "Render scale should decrease when FPS < 55");
            Assert.GreaterOrEqual(QualitySettings.renderScale, 0.5f, 
                "Render scale should not drop below 0.5 (D-01)");
        }

        /// <summary>
        /// Test 2: ScaleUpAfter2SecondsStable
        /// Simulate FPS above 58 for 2+ seconds, verify scale increases
        /// Validates D-03 recovery delay
        /// </summary>
        [Test]
        public void ScaleUpAfter2SecondsStable()
        {
            // Arrange - start at reduced scale
            QualitySettings.renderScale = 0.7f;
            mockMonitor.SetFPS(60f); // Above 58 threshold
            
            // Act - simulate less than 2 seconds (should NOT scale up yet)
            for (int i = 0; i < 60; i++) // ~1 second at 60fps
            {
                scaler.Tick();
            }
            
            float scaleAfter1Second = QualitySettings.renderScale;
            
            // Continue for another 2 seconds (total 3 seconds stable)
            for (int i = 0; i < 180; i++) // ~3 more seconds
            {
                scaler.Tick();
            }
            
            // Assert - scale should increase after 2 seconds stable
            Assert.Greater(QualitySettings.renderScale, 0.7f, 
                "Render scale should increase after 2+ seconds of FPS > 58");
            Assert.AreEqual(0.7f, scaleAfter1Second, 0.01f, 
                "Render scale should NOT increase before 2 seconds (D-03)");
        }

        /// <summary>
        /// Test 3: MinScaleRespected
        /// Verify scale never drops below 0.5 (50%)
        /// Validates D-01 minimum range
        /// </summary>
        [Test]
        public void MinScaleRespected()
        {
            // Arrange - simulate very low FPS
            mockMonitor.SetFPS(10f); // Way below threshold
            QualitySettings.renderScale = 1.0f;
            
            // Act - simulate extended period of low FPS
            for (int i = 0; i < 600; i++) // ~10 seconds
            {
                scaler.Tick();
            }
            
            // Assert - should clamp at 0.5 minimum
            Assert.GreaterOrEqual(QualitySettings.renderScale, 0.5f, 
                "Render scale should never drop below 0.5 (D-01 min range)");
        }

        /// <summary>
        /// Test 4: MaxScaleRespected
        /// Verify scale never exceeds 1.0 (100%)
        /// Validates D-01 maximum range
        /// </summary>
        [Test]
        public void MaxScaleRespected()
        {
            // Arrange - simulate very high FPS
            mockMonitor.SetFPS(120f); // Way above threshold
            QualitySettings.renderScale = 0.95f;
            
            // Act - simulate extended period of high FPS
            for (int i = 0; i < 600; i++) // ~10 seconds
            {
                scaler.Tick();
            }
            
            // Assert - should clamp at 1.0 maximum
            Assert.LessOrEqual(QualitySettings.renderScale, 1.0f, 
                "Render scale should never exceed 1.0 (D-01 max range)");
        }

        /// <summary>
        /// Test 5: NoOscillation
        /// Verify hysteresis prevents rapid scale changes
        /// Validates D-02/D-03 anti-jitter mechanisms
        /// </summary>
        [Test]
        public void NoOscillation()
        {
            // Arrange
            mockMonitor.SetFPS(56f); // Between thresholds (55-58)
            QualitySettings.renderScale = 0.8f;
            int scaleChanges = 0;
            float lastScale = QualitySettings.renderScale;
            
            // Act - simulate oscillating FPS around threshold
            for (int i = 0; i < 300; i++) // ~5 seconds
            {
                // Alternate FPS between 54 and 59 (crossing thresholds)
                mockMonitor.SetFPS(i % 10 < 5 ? 54f : 59f);
                scaler.Tick();
                
                if (Mathf.Abs(QualitySettings.renderScale - lastScale) > 0.01f)
                {
                    scaleChanges++;
                    lastScale = QualitySettings.renderScale;
                }
            }
            
            // Assert - should not oscillate rapidly
            Assert.Less(scaleChanges, 10, 
                "Scale should not change more than 10 times in 5 seconds (hysteresis)");
        }
    }

    /// <summary>
    /// Mock implementation of PerformanceMonitor for testing
    /// Allows setting arbitrary FPS values without actual frame timing
    /// </summary>
    public class MockPerformanceMonitor : MonoBehaviour
    {
        private float _currentFPS = 60f;

        public void SetFPS(float fps)
        {
            _currentFPS = fps;
        }

        public float GetCurrentFPS()
        {
            return _currentFPS;
        }
    }
}
