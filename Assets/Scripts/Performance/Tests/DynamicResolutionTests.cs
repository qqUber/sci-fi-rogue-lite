using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Performance;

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
            
            // Reset render scale to default
            ScalableBufferManager.ResizeBuffers(1.0f, 1.0f);
            
            // Enable simulated time mode for testing
            scaler.EnableSimulatedTime();
            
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
            ScalableBufferManager.ResizeBuffers(1.0f, 1.0f);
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
            float initialScale = scaler.GetCurrentScale();
            
            // Act - simulate time passage
            SimulateTime(3f); // 3 seconds should cause multiple scale downs
            
            // Assert - scale should have decreased
            Assert.Less(scaler.GetCurrentScale(), initialScale, 
                "Render scale should decrease when FPS < 55");
            Assert.GreaterOrEqual(scaler.GetCurrentScale(), 0.5f, 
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
            SetCurrentScale(0.7f);
            mockMonitor.SetFPS(60f); // Above 58 threshold
            
            // Act - simulate less than 2 seconds (should NOT scale up yet)
            SimulateTime(1f);
            
            float scaleAfter1Second = scaler.GetCurrentScale();
            
            // Continue for another 2+ seconds (total 3+ seconds stable)
            SimulateTime(2.5f);
            
            // Assert - scale should increase after 2 seconds stable
            Assert.AreEqual(0.7f, scaleAfter1Second, 0.05f, 
                "Render scale should NOT increase before 2 seconds (D-03)");
            Assert.Greater(scaler.GetCurrentScale(), 0.7f, 
                "Render scale should increase after 2+ seconds of FPS > 58");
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
            scaler.SetScaleRange(0.5f, 1.0f);
            
            // Act - simulate extended period of low FPS
            SimulateTime(15f); // 15 seconds
            
            // Assert - should clamp at 0.5 minimum
            Assert.GreaterOrEqual(scaler.GetCurrentScale(), 0.5f, 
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
            // Arrange - simulate very high FPS at near-max scale
            mockMonitor.SetFPS(120f); // Way above threshold
            SetCurrentScale(0.95f);
            
            // Act - simulate extended period of high FPS
            SimulateTime(10f); // 10 seconds
            
            // Assert - should clamp at 1.0 maximum
            Assert.LessOrEqual(scaler.GetCurrentScale(), 1.0f, 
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
            SetCurrentScale(0.8f);
            int scaleChanges = 0;
            float lastScale = scaler.GetCurrentScale();
            
            // Act - simulate oscillating FPS around threshold
            for (int i = 0; i < 150; i++) // ~5 seconds at 30fps tick rate
            {
                // Alternate FPS between 54 and 59 (crossing thresholds)
                mockMonitor.SetFPS(i % 2 == 0 ? 54f : 59f);
                
                // Simulate deltaTime
                SimulateTime(0.033f); // ~30fps
                
                float currentScaleValue = scaler.GetCurrentScale();
                if (Mathf.Abs(currentScaleValue - lastScale) > 0.01f)
                {
                    scaleChanges++;
                    lastScale = currentScaleValue;
                }
            }
            
            // Assert - should not oscillate rapidly
            Assert.Less(scaleChanges, 15, 
                "Scale should not change frequently in oscillating conditions (hysteresis)");
        }
        
        #region Helper Methods
        
        /// <summary>
        /// Helper: Simulate time passage
        /// </summary>
        private void SimulateTime(float seconds)
        {
            float remaining = seconds;
            while (remaining > 0f)
            {
                float dt = Mathf.Min(0.016f, remaining); // ~60fps tick
                scaler.AdvanceSimulatedTime(dt);
                scaler.Tick(dt);
                remaining -= dt;
            }
        }
        
        /// <summary>
        /// Helper: Set current scale via reflection (for testing)
        /// </summary>
        private void SetCurrentScale(float scale)
        {
            var scaleField = typeof(DynamicResolutionScaler).GetField("currentScale", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (scaleField != null)
            {
                scaleField.SetValue(scaler, scale);
                ScalableBufferManager.ResizeBuffers(scale, scale);
            }
        }
        
        #endregion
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
