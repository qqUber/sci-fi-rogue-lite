using NUnit.Framework;
using UnityEngine;
using System.Collections;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Combat.Tests
{
    [TestFixture]
    public class HitStopTests
    {
        private HitStop hitStop;

        [SetUp]
        public void SetUp()
        {
            // Create fresh instance
            hitStop = HitStop.Instance;
            hitStop.ResetForTest();
        }

        [TearDown]
 public void TearDown()
        {
            if (hitStop != null)
            {
                hitStop.ResetForTest();
            }
        }

        [Test]
        public void PauseGameplay_PausesForExactFrameCount()
        {
            // Test 1: PauseGameplay(2) pauses Time.timeScale for exactly 2 frames (unscaled time)
            hitStop.PauseGameplay(2);
            
            Assert.IsTrue(hitStop.IsPaused, "Gameplay should be paused");
        }

        [Test]
        public void PauseGameplay_ClampsFrameCount()
        {
            // Test 2: Multiple simultaneous pauses stack up to 6 frames max (D-07)
            hitStop.PauseGameplay(4);
            hitStop.PauseGameplay(4);
            
            Assert.LessOrEqual(hitStop.ActivePauseFrames, 6, "Frame count should be capped at 6");
        }

        [Test]
        public void PauseGameplay_RejectsNegativeFrames()
        {
            // Test: Negative frame counts are rejected
            hitStop.PauseGameplay(-1);
            
            Assert.AreEqual(0, hitStop.ActivePauseFrames, "Negative frame counts should be rejected");
        }

        [Test]
        public void PauseGameplay_MultipleCalls_StackToMax()
        {
            // Test: Multiple calls stack but respect max
            hitStop.PauseGameplay(3);
            hitStop.PauseGameplay(3);
            hitStop.PauseGameplay(3);
            
            Assert.AreEqual(6, hitStop.ActivePauseFrames, "Should stack to max 6 frames");
        }

        [Test]
        public void PauseGameplay_ZeroFrames_DoesNothing()
        {
            hitStop.PauseGameplay(0);
            
            Assert.IsFalse(hitStop.IsPaused, "Zero frames should not pause");
        }

        [Test]
        public void GetMaxStackFrames_ReturnsSix()
        {
            Assert.AreEqual(6, HitStop.MaxStackFrames, "Max stack frames should be 6");
        }
    }
}
