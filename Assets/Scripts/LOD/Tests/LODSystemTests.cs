using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.LODController;

namespace SciFiRogueLite.LODController.Tests
{
    [TestFixture]
    public class LODSystemTests
    {
        private GameObject testObj;
        private LODGroup lodGroup;

        [SetUp]
        public void SetUp()
        {
            testObj = new GameObject("TestLODObject");
            lodGroup = testObj.AddComponent<LODGroup>();
        }

        [TearDown]
        public void TearDown()
        {
            if (testObj != null)
            {
                Object.DestroyImmediate(testObj);
            }
        }

        [Test]
        public void LODSwitchesAtConfiguredDistance()
        {
            // Test 1: Verify LODGroup transitions occur at configured thresholds
            // Arrange
            float[] distances = new float[] { 10f, 30f };
            
            // Act
            LODController.ConfigureLODGroup(lodGroup, distances);
            var lods = lodGroup.GetLODs();
            
            // Assert
            Assert.AreEqual(2, lods.Length, "Should have 2 LOD levels");
            
            // LOD0 should be at screenRelativeTransitionHeight for 10m distance
            // LOD1 should be at screenRelativeTransitionHeight for 30m distance
            float expectedHeight0 = LODController.CalculateScreenRelativeHeight(10f);
            float expectedHeight1 = LODController.CalculateScreenRelativeHeight(30f);
            
            Assert.AreEqual(expectedHeight0, lods[0].screenRelativeTransitionHeight, 0.01f, "LOD0 transition height");
            Assert.AreEqual(expectedHeight1, lods[1].screenRelativeTransitionHeight, 0.01f, "LOD1 transition height");
        }

        [Test]
        public void SteamDeckBiasApplied()
        {
            // Test 2: Verify Steam Deck LOD distances are 20-30% closer than desktop
            // Arrange
            float[] desktopDistances = new float[] { 10f, 30f };
            
            // We need to test both cases - desktop and Steam Deck
            // First, test desktop (no bias)
            LODController.SetSteamDeckBias(false);
            LODController.ConfigureLODGroup(lodGroup, desktopDistances);
            var desktopLODs = lodGroup.GetLODs();
            
            // Then test Steam Deck (25% bias)
            LODGroup deckGroup = testObj.AddComponent<LODGroup>();
            LODController.SetSteamDeckBias(true);
            LODController.ConfigureLODGroup(deckGroup, desktopDistances);
            var deckLODs = deckGroup.GetLODs();
            
            // Assert - Steam Deck distances should be 25% closer (0.75x)
            // Screen relative transition height will be higher because objects appear larger at closer distances
            float desktopHeight0 = desktopLODs[0].screenRelativeTransitionHeight;
            float deckHeight0 = deckLODs[0].screenRelativeTransitionHeight;
            
            // On Steam Deck, 10m appears as 7.5m, so the object is closer and appears larger
            // Therefore, the screenRelativeTransitionHeight should be higher
            Assert.Greater(deckHeight0, desktopHeight0, 
                "Steam Deck LOD height should be greater (closer distance = larger on screen)");
            
            // Verify the bias is in the 20-30% range (we use 25%)
            float biasRatio = deckHeight0 / desktopHeight0;
            Assert.GreaterOrEqual(biasRatio, 1.20f, "Bias should be at least 20% (1.2x ratio)");
            Assert.LessOrEqual(biasRatio, 1.40f, "Bias should be at most 40% (1.4x ratio - accounting for non-linear relationship)");
        }

        [Test]
        public void CrossFadeEnabled()
        {
            // Test 3: Verify LODGroup.animateCrossFading is set to true
            // Arrange
            float[] distances = new float[] { 10f, 30f };
            
            // Act
            LODController.ConfigureLODGroup(lodGroup, distances);
            
        // Assert
        Assert.IsTrue(lodGroup.animateCrossFading, "Cross-fade animation should be enabled");
        Assert.AreEqual(0.3f, LODGroup.crossFadeAnimationDuration, 0.01f,
            "Cross-fade duration should be 0.3s for smooth transitions");
        }

        [Test]
        public void ConfigureLODGroupValidInput()
        {
            // Test 4: Verify ConfigureLODGroup creates valid LOD array
            // Arrange
            float[] distances = new float[] { 10f, 30f, 50f };
            
            // Create renderers for LOD levels
            GameObject lod0Obj = new GameObject("LOD0");
            GameObject lod1Obj = new GameObject("LOD1");
            GameObject lod2Obj = new GameObject("LOD2");
            lod0Obj.transform.SetParent(testObj.transform);
            lod1Obj.transform.SetParent(testObj.transform);
            lod2Obj.transform.SetParent(testObj.transform);
            
            Renderer[] renderers0 = new Renderer[] { lod0Obj.AddComponent<MeshRenderer>() };
            Renderer[] renderers1 = new Renderer[] { lod1Obj.AddComponent<MeshRenderer>() };
            Renderer[] renderers2 = new Renderer[] { lod2Obj.AddComponent<MeshRenderer>() };
            
            // Act
            var lods = LODController.CreateLODArray(distances, 
                new Renderer[][] { renderers0, renderers1, renderers2 });
            lodGroup.SetLODs(lods);
            
            // Assert
            Assert.AreEqual(3, lods.Length, "Should create 3 LOD levels");
            Assert.IsNotNull(lods[0].renderers, "LOD0 should have renderers");
            Assert.IsNotNull(lods[1].renderers, "LOD1 should have renderers");
            Assert.IsNotNull(lods[2].renderers, "LOD2 should have renderers");
            
            // Cleanup
            Object.DestroyImmediate(lod0Obj);
            Object.DestroyImmediate(lod1Obj);
            Object.DestroyImmediate(lod2Obj);
        }

        [Test]
        public void InvalidLODLevelsHandled()
        {
            // Test 5: Verify graceful handling of LODGroup with < 2 levels
            // Arrange - Test with single distance
            float[] singleDistance = new float[] { 10f };
            
            // Act & Assert - Should log warning and not crash
            Assert.DoesNotThrow(() => 
            {
                LODController.ConfigureLODGroup(lodGroup, singleDistance);
            }, "Should handle single LOD level gracefully");
            
            // Verify LODGroup is not configured with invalid LOD
            var lods = lodGroup.GetLODs();
            Assert.AreEqual(0, lods.Length, "Should not configure LODGroup with less than 2 levels");
            
            // Test with empty array
            float[] emptyDistances = new float[0];
            Assert.DoesNotThrow(() => 
            {
                LODController.ConfigureLODGroup(lodGroup, emptyDistances);
            }, "Should handle empty distance array gracefully");
        }
    }
}
