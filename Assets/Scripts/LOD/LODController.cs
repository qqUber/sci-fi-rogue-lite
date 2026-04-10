using UnityEngine;
using UnityEngine.Rendering;
using SciFiRogueLite.Platform;

namespace SciFiRogueLite.LODController
{
    /// <summary>
    /// LOD (Level of Detail) system controller for Steam Deck optimization.
    /// Per RESEARCH.md: Set LOD distances 20-30% closer for Steam Deck's smaller screen.
    /// Per PLAN: Apply 25% bias (mid-range), enable cross-fade for smooth transitions.
    ///
    /// Default distance thresholds (desktop):
    /// - Enemies: Full detail 0-10m, medium 10-30m, low 30m+
    /// - Props: Full detail 0-5m, medium 5-20m, low 20m+
    /// - Environment: Full detail 0-20m, medium 20-50m, low 50m+
    /// </summary>
    public static class LODController
    {
        /// <summary>
        /// Steam Deck distance bias multiplier (0.75 = 25% closer).
        /// Per RESEARCH.md: 20-30% closer recommended, we use 25% as mid-range.
        /// </summary>
        private const float STEAM_DECK_BIAS = 0.75f;
        
        /// <summary>
        /// Cross-fade animation duration for smooth LOD transitions.
        /// </summary>
        private const float CROSS_FADE_DURATION = 0.3f;
        
        /// <summary>
        /// Whether Steam Deck bias is currently applied.
        /// For testing: can be manually set.
        /// </summary>
        private static bool steamDeckBiasEnabled = false;
        
        /// <summary>
        /// Static constructor - detect Steam Deck at initialization.
        /// </summary>
        static LODController()
        {
            steamDeckBiasEnabled = SteamDeckOptimizer.IsRunningOnSteamDeck();
        }
        
        /// <summary>
        /// Set Steam Deck bias for testing purposes.
        /// </summary>
        /// <param name="enabled">Whether to apply Steam Deck bias</param>
        public static void SetSteamDeckBias(bool enabled)
        {
            steamDeckBiasEnabled = enabled;
        }
        
        /// <summary>
        /// Configure a LODGroup with distance-based LOD levels.
        /// Per PLAN: Apply Steam Deck bias (25% closer), enable cross-fade.
        /// </summary>
        /// <param name="lodGroup">The LODGroup to configure</param>
        /// <param name="distances">Distance thresholds for each LOD level (in meters)</param>
        public static void ConfigureLODGroup(LODGroup lodGroup, float[] distances)
        {
            if (lodGroup == null)
            {
                Debug.LogWarning("[LODController] Cannot configure null LODGroup");
                return;
            }
            
            // Validate: must have at least 2 LOD levels
            if (distances == null || distances.Length < 2)
            {
                Debug.LogWarning($"[LODController] Invalid LOD configuration: need at least 2 levels, got {distances?.Length ?? 0}");
                return;
            }
            
            // Apply Steam Deck bias if enabled
            float[] adjustedDistances = ApplySteamDeckBias(distances);
            
            // Validate distances are positive
            for (int i = 0; i < adjustedDistances.Length; i++)
            {
                if (adjustedDistances[i] <= 0f)
                {
                    Debug.LogWarning($"[LODController] Invalid distance at index {i}: {adjustedDistances[i]}");
                    adjustedDistances[i] = 1f; // Clamp to minimum
                }
            }
            
            // Calculate screen-relative heights from distances
            LOD[] lods = new LOD[adjustedDistances.Length];
            for (int i = 0; i < adjustedDistances.Length; i++)
            {
                float screenRelativeHeight = CalculateScreenRelativeHeight(adjustedDistances[i]);
                lods[i] = new LOD(screenRelativeHeight, new Renderer[0]);
            }
            
            // Apply to LODGroup
            lodGroup.SetLODs(lods);
            
            // Enable cross-fade for smooth transitions (per PLAN)
            lodGroup.animateCrossFading = true;
            LODGroup.crossFadeAnimationDuration = CROSS_FADE_DURATION;
            
            Debug.Log($"[LODController] Configured {lods.Length} LOD levels with {(steamDeckBiasEnabled ? "Steam Deck" : "desktop")} distances");
        }
        
        /// <summary>
        /// Create a LOD array from distances and renderers.
        /// Used when renderers are known at configuration time.
        /// </summary>
        /// <param name="distances">Distance thresholds</param>
        /// <param name="renderersPerLevel">Renderers for each LOD level</param>
        /// <returns>Array of LOD structs</returns>
        public static UnityEngine.LOD[] CreateLODArray(float[] distances, Renderer[][] renderersPerLevel)
        {
            if (distances == null || renderersPerLevel == null)
            {
                Debug.LogWarning("[LODController] Cannot create LOD array from null inputs");
                return new LOD[0];
            }
            
            if (distances.Length != renderersPerLevel.Length)
            {
                Debug.LogWarning($"[LODController] Mismatch: {distances.Length} distances, {renderersPerLevel.Length} renderer arrays");
                return new LOD[0];
            }
            
            // Apply Steam Deck bias
            float[] adjustedDistances = ApplySteamDeckBias(distances);
            
            // Validate distances are positive
            for (int i = 0; i < adjustedDistances.Length; i++)
            {
                if (adjustedDistances[i] <= 0f)
                {
                    Debug.LogWarning($"[LODController] Invalid distance at index {i}: {adjustedDistances[i]}");
                    adjustedDistances[i] = 1f;
                }
            }
            
            // Clamp cross-fade duration to reasonable range (threat model T-03-03-03)
            float fadeDuration = Mathf.Clamp(CROSS_FADE_DURATION, 0.1f, 1.0f);
            
            LOD[] lods = new LOD[adjustedDistances.Length];
            for (int i = 0; i < adjustedDistances.Length; i++)
            {
                float screenRelativeHeight = CalculateScreenRelativeHeight(adjustedDistances[i]);
                lods[i] = new LOD(screenRelativeHeight, renderersPerLevel[i]);
            }
            
            return lods;
        }
        
        /// <summary>
        /// Calculate screen-relative height from world distance.
        /// Unity uses screen-relative height for LOD transitions.
        /// Formula: height = (objectHeight / 2) / (distance * tan(fov/2))
        /// Simplified: we use a standard object height and camera FOV.
        /// </summary>
        /// <param name="distance">World distance in meters</param>
        /// <returns>Screen-relative height (0-1)</returns>
        public static float CalculateScreenRelativeHeight(float distance)
        {
            // Clamp distance to prevent division by zero or negative values (threat model T-03-03-01)
            float clampedDistance = Mathf.Max(0.1f, distance);
            
            // Standard assumptions:
            // - Object height: 2 meters (typical character/prop)
            // - Camera FOV: 60 degrees (default)
            const float OBJECT_HEIGHT = 2f;
            const float DEFAULT_FOV = 60f;
            
            // Calculate screen-relative height
            // At distance D, a 2m object covers (2 / D) / (2 * tan(30°)) of the screen height
            float tanHalfFOV = Mathf.Tan(DEFAULT_FOV * 0.5f * Mathf.Deg2Rad);
            float screenRelativeHeight = (OBJECT_HEIGHT * 0.5f) / (clampedDistance * tanHalfFOV);
            
            // Clamp to valid range [0, 1]
            return Mathf.Clamp01(screenRelativeHeight);
        }
        
        /// <summary>
        /// Apply Steam Deck bias to distances (make them closer).
        /// </summary>
        /// <param name="distances">Original distances</param>
        /// <returns>Adjusted distances</returns>
        private static float[] ApplySteamDeckBias(float[] distances)
        {
            float[] adjusted = new float[distances.Length];
            
            for (int i = 0; i < distances.Length; i++)
            {
                adjusted[i] = steamDeckBiasEnabled ? distances[i] * STEAM_DECK_BIAS : distances[i];
            }
            
            return adjusted;
        }
        
        /// <summary>
        /// Get whether Steam Deck bias is currently applied.
        /// </summary>
        public static bool IsSteamDeckBiasEnabled => steamDeckBiasEnabled;
        
        /// <summary>
        /// Get the Steam Deck bias multiplier (for testing).
        /// </summary>
        public static float SteamDeckBiasMultiplier => STEAM_DECK_BIAS;
    }
}
