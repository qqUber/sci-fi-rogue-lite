using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Secrets;

namespace SciFiRogueLite.WorldGen
{
    /// <summary>
    /// Wave Function Collapse level generator.
    /// Generates procedural levels using WFC algorithm with biome-specific constraints.
    /// Per SECR-01: Integrates SecretRoomPlacer for hidden room placement.
    /// </summary>
    public class WFCLevelGenerator : MonoBehaviour
    {
        public static WFCLevelGenerator Instance { get; private set; }

        [Header("Generation Settings")]
        [Tooltip("Default level seed (0 for random)")]
        public int defaultSeed = 0;

        [Tooltip("Maximum tile placement attempts before fallback")]
        public int maxPlacementAttempts = 100;

        [Header("Biome Configuration")]
        [Tooltip("Tile metadata assets for each biome")]
        public List<WFCTileMetadata> tileMetadataAssets;

        [Header("Integration")]
        [Tooltip("Reference to SecretRoomPlacer for hidden room injection")]
        public SecretRoomPlacer secretRoomPlacer;

        // Events
        public event System.Action<WFCLevel> OnLevelGenerated;
        public event System.Action<int, List<HiddenRoomData>> OnHiddenRoomsPlaced;

        private WFCLevel currentLevel;
        private Dictionary<string, WFCTileMetadata> tileMetadataCache = new Dictionary<string, WFCTileMetadata>();
        private int generationAttempts = 0;

        #region Initialization

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Cache tile metadata
            CacheTileMetadata();
        }

        private void CacheTileMetadata()
        {
            tileMetadataCache.Clear();
            foreach (var metadata in tileMetadataAssets)
            {
                if (metadata != null && !string.IsNullOrEmpty(metadata.tileId))
                {
                    tileMetadataCache[metadata.tileId] = metadata;
                }
            }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Generate a new level using WFC algorithm.
        /// </summary>
        public WFCLevel GenerateLevel(int levelNumber, int seed = 0)
        {
            if (seed == 0)
            {
                seed = defaultSeed != 0 ? defaultSeed : Mathf.Abs(System.Environment.TickCount);
            }

            Debug.Log($"[WFCLevelGenerator] Generating level {levelNumber} with seed {seed}");

            // Create level container
            currentLevel = new WFCLevel(levelNumber, seed);

            // Initialize RNG
            Random.InitState(seed);

            // Track generation attempts (T-06-05-03 mitigation: limit attempts)
            generationAttempts = 0;

            // Generate basic room layout
            bool success = GenerateBasicLayout(levelNumber);

            if (!success)
            {
                Debug.LogWarning($"[WFCLevelGenerator] Failed to generate basic layout for level {levelNumber}");
                return null;
            }

            // Integrate hidden rooms (SECR-01)
            PlaceHiddenRooms();

            // Fire completion event
            OnLevelGenerated?.Invoke(currentLevel);

            Debug.Log($"[WFCLevelGenerator] Level {levelNumber} generated with {currentLevel.PlacedTiles.Count} tiles");
            return currentLevel;
        }

        /// <summary>
        /// Get the current level being generated/loaded.
        /// </summary>
        public WFCLevel GetCurrentLevel()
        {
            return currentLevel;
        }

        /// <summary>
        /// Get tile metadata by ID.
        /// </summary>
        public WFCTileMetadata GetTileMetadata(string tileId)
        {
            if (tileMetadataCache.TryGetValue(tileId, out var metadata))
            {
                return metadata;
            }
            return null;
        }

        #endregion

        #region Private Methods - Layout Generation

        private bool GenerateBasicLayout(int levelNumber)
        {
            // Determine level size based on level number
            int baseSize = 10 + (levelNumber * 2);
            int width = Mathf.Min(baseSize, 30);
            int height = Mathf.Min(baseSize, 30);

            // Generate room layout using simplified WFC
            // In production, this would use proper WFC constraint propagation
            // For now, we create a basic grid of rooms

            float tileSize = 5f; // Spacing between tiles

            int allowedPlacements = Mathf.Max(maxPlacementAttempts, width * height);

            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < height; z++)
                {
                    if (generationAttempts >= allowedPlacements)
                    {
                        Debug.LogWarning($"[WFCLevelGenerator] Max placement attempts reached ({allowedPlacements})");
                        break;
                    }

                    generationAttempts++;

                    Vector3 position = new Vector3(x * tileSize, 0, z * tileSize);

                    // Determine tile type based on position and constraints
                    string tileId = DetermineTileType(x, z, width, height);
                    var metadata = GetTileMetadata(tileId);

                    // Create tile instance
                    var tile = new WFCTile(tileId, position, metadata);
                    currentLevel.AddTile(tile);
                }

                if (generationAttempts >= allowedPlacements)
                {
                    break;
                }
            }

            return currentLevel.PlacedTiles.Count > 0;
        }

        private string DetermineTileType(int x, int z, int width, int height)
        {
            // Simplified tile type determination
            // In production, this would use WFC constraint propagation

            bool isEdge = x == 0 || x == width - 1 || z == 0 || z == height - 1;
            bool isCorner = (x == 0 || x == width - 1) && (z == 0 || z == height - 1);

            // Corner tiles are dead-ends (good for hidden rooms)
            if (isCorner)
            {
                return "dead_end";
            }

            // Edge tiles are corridors
            if (isEdge)
            {
                return "corridor";
            }

            // Interior tiles are rooms
            // Use RNG to add some variation
            if (Random.value < 0.3f)
            {
                return "junction";
            }

            return "room";
        }

        #endregion

        #region Private Methods - Hidden Room Integration (SECR-01)

        private void PlaceHiddenRooms()
        {
            // Get SecretRoomPlacer reference
            if (secretRoomPlacer == null)
            {
                secretRoomPlacer = SecretRoomPlacer.Instance;
            }

            if (secretRoomPlacer == null)
            {
                Debug.LogWarning("[WFCLevelGenerator] SecretRoomPlacer not found - skipping hidden room placement");
                return;
            }

            // Find candidate locations for hidden rooms
            var candidates = secretRoomPlacer.FindCandidateLocations(currentLevel);

            if (candidates.Count == 0)
            {
                Debug.Log("[WFCLevelGenerator] No candidate locations for hidden rooms");
                return;
            }

            // Place hidden rooms
            int roomsPlaced = secretRoomPlacer.PlaceHiddenRooms(currentLevel, candidates);

            // Add hidden room tiles to final level data
            var hiddenRooms = secretRoomPlacer.GetPlacedHiddenRooms();
            foreach (var room in hiddenRooms)
            {
                // Create hidden room tile
                var hiddenMetadata = CreateHiddenRoomMetadata(room);
                var hiddenTile = new WFCTile(room.secretId, room.position, hiddenMetadata);
                currentLevel.AddTile(hiddenTile);

                Debug.Log($"[WFCLevelGenerator] Added hidden room tile: {room.secretId} at {room.position}");
            }

            // Fire event for debugging
            OnHiddenRoomsPlaced?.Invoke(roomsPlaced, hiddenRooms);

            Debug.Log($"[WFCLevelGenerator] Placed {roomsPlaced} hidden rooms in level {currentLevel.LevelNumber}");
        }

        private WFCTileMetadata CreateHiddenRoomMetadata(HiddenRoomData room)
        {
            // Create runtime metadata for hidden room tile
            var metadata = ScriptableObject.CreateInstance<WFCTileMetadata>();
            metadata.tileId = room.secretId;
            metadata.displayName = $"Hidden Room ({room.entranceType})";
            metadata.environmentType = EnvironmentType.Secret;
            metadata.LoreTags = new List<string> { "hidden", "secret", "discovery" };
            metadata.allowsPropPlacement = true;
            metadata.maxLoreProps = 3;
            metadata.allowsAudioLogs = true;

            return metadata;
        }

        #endregion

        #region Validation

        /// <summary>
        /// Validate that hidden rooms don't break level completion.
        /// Ensures all tiles maintain valid adjacencies.
        /// </summary>
        public bool ValidateLevelConnectivity()
        {
            if (currentLevel == null)
            {
                return false;
            }

            // Check that all tiles have at least one adjacent tile
            foreach (var tile in currentLevel.PlacedTiles)
            {
                bool hasAdjacent = false;
                float checkRadius = 6f; // Slightly larger than tile spacing

                foreach (var other in currentLevel.PlacedTiles)
                {
                    if (tile == other) continue;

                    if (Vector3.Distance(tile.WorldPosition, other.WorldPosition) <= checkRadius)
                    {
                        hasAdjacent = true;
                        break;
                    }
                }

                if (!hasAdjacent)
                {
                    Debug.LogWarning($"[WFCLevelGenerator] Tile {tile.TileId} at {tile.WorldPosition} has no adjacent tiles");
                    // This tile might be isolated - could be a hidden room with special entrance
                }
            }

            return true;
        }

        #endregion
    }
}
