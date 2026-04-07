using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Secrets;

namespace SciFiRogueLite.WorldGen
{
    /// <summary>
    /// Places hidden rooms in WFC-generated levels.
    /// Per SECR-01: 1-2 hidden rooms per level with 80% spawn rate.
    /// Analyzes room layouts for candidate locations (dead-ends, isolated corners).
    /// </summary>
    public class SecretRoomPlacer : MonoBehaviour
    {
        public static SecretRoomPlacer Instance { get; private set; }

        [Header("Spawn Settings")]
        [Tooltip("Probability of spawning hidden rooms (0.0-1.0)")]
        [Range(0f, 1f)]
        public float spawnRate = 0.8f;

        [Tooltip("Minimum number of hidden rooms per level")]
        public int minHiddenRooms = 1;

        [Tooltip("Maximum number of hidden rooms per level")]
        public int maxHiddenRooms = 2;

        [Header("Entrance Types")]
        [Tooltip("Prefab for false wall entrance")]
        public GameObject falseWallPrefab;

        [Tooltip("Prefab for destructible barrier entrance")]
        public GameObject destructibleBarrierPrefab;

        [Tooltip("Prefab for invisible trigger entrance")]
        public GameObject invisibleTriggerPrefab;

        [Header("Validation")]
        [Tooltip("Maximum placement attempts per room to prevent infinite loops")]
        public int maxPlacementAttempts = 10;

        public event System.Action<int, List<HiddenRoomData>> OnHiddenRoomsPlaced;

        private List<HiddenRoomData> placedHiddenRooms = new List<HiddenRoomData>();
        private int hiddenRoomCounter = 0;

        #region Initialization

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        #endregion

        #region Public API

        /// <summary>
        /// Find candidate locations for hidden rooms in a completed level layout.
        /// Analyzes the room graph for dead-end corridors and isolated corners.
        /// </summary>
        public List<Vector3> FindCandidateLocations(WFCLevel level)
        {
            var candidates = new List<Vector3>();

            if (level == null || level.PlacedTiles.Count == 0)
            {
                Debug.LogWarning("[SecretRoomPlacer] Invalid level data");
                return candidates;
            }

            // Group tiles by environment type for analysis
            var deadEnds = level.GetTilesWithTag("dead_end");
            var corners = FindIsolatedCorners(level);
            var corridors = level.GetTilesWithTag("corridor");

            // Dead-ends are best candidates (high isolation)
            foreach (var tile in deadEnds)
            {
                candidates.Add(tile.WorldPosition);
            }

            // Isolated corners are good secondary candidates
            foreach (var pos in corners)
            {
                if (!candidates.Contains(pos))
                {
                    candidates.Add(pos);
                }
            }

            // Long corridors with few connections are acceptable
            foreach (var tile in corridors)
            {
                if (IsIsolatedCorridor(tile, level))
                {
                    var pos = tile.WorldPosition;
                    if (!candidates.Contains(pos))
                    {
                        candidates.Add(pos);
                    }
                }
            }

            Debug.Log($"[SecretRoomPlacer] Found {candidates.Count} candidate locations for hidden rooms");
            return candidates;
        }

        /// <summary>
        /// Place hidden rooms in the level based on candidate locations.
        /// Returns the number of rooms placed.
        /// </summary>
        public int PlaceHiddenRooms(WFCLevel level, List<Vector3> candidateLocations)
        {
            if (level == null)
            {
                Debug.LogWarning("[SecretRoomPlacer] Cannot place rooms - null level");
                return 0;
            }

            placedHiddenRooms.Clear();

            // Determine if we should spawn hidden rooms this level
            if (Random.value > spawnRate)
            {
                Debug.Log("[SecretRoomPlacer] No hidden rooms this level (spawn rate check)");
                OnHiddenRoomsPlaced?.Invoke(0, placedHiddenRooms);
                return 0;
            }

            // Determine number of rooms to place (1-2)
            int targetRooms = Random.Range(minHiddenRooms, maxHiddenRooms + 1);
            int roomsPlaced = 0;
            int attempts = 0;

            foreach (var location in candidateLocations)
            {
                if (roomsPlaced >= targetRooms || attempts >= maxPlacementAttempts)
                {
                    break;
                }

                // Validate position is within level bounds
                if (!IsValidPlacementPosition(location, level))
                {
                    attempts++;
                    continue;
                }

                // Create hidden room data
                var hiddenRoom = CreateHiddenRoom(location, level.LevelNumber);
                if (hiddenRoom != null)
                {
                    placedHiddenRooms.Add(hiddenRoom);
                    roomsPlaced++;
                    Debug.Log($"[SecretRoomPlacer] Placed hidden room {hiddenRoom.secretId} at {location}");
                }

                attempts++;
            }

            // Register hidden rooms with SecretTracker
            RegisterWithSecretTracker();

            // Fire event for debugging
            OnHiddenRoomsPlaced?.Invoke(roomsPlaced, placedHiddenRooms);

            Debug.Log($"[SecretRoomPlacer] Placed {roomsPlaced} hidden rooms with {attempts} attempts");
            return roomsPlaced;
        }

        /// <summary>
        /// Get all placed hidden rooms for the current level.
        /// </summary>
        public List<HiddenRoomData> GetPlacedHiddenRooms()
        {
            return new List<HiddenRoomData>(placedHiddenRooms);
        }

        #endregion

        #region Private Methods

        private List<Vector3> FindIsolatedCorners(WFCLevel level)
        {
            var corners = new List<Vector3>();

            foreach (var tile in level.PlacedTiles)
            {
                if (tile.Metadata == null)
                {
                    continue;
                }

                // Check if this tile is in a corner position
                int adjacentCount = CountAdjacentTiles(tile, level);
                if (adjacentCount <= 2 && tile.Metadata.environmentType == EnvironmentType.Room)
                {
                    corners.Add(tile.WorldPosition);
                }
            }

            return corners;
        }

        private bool IsIsolatedCorridor(WFCTile tile, WFCLevel level)
        {
            if (tile.Metadata == null || tile.Metadata.environmentType != EnvironmentType.Corridor)
            {
                return false;
            }

            // Corridors with 2 or fewer connections are more isolated
            int connections = CountAdjacentTiles(tile, level);
            return connections <= 2;
        }

        private int CountAdjacentTiles(WFCTile tile, WFCLevel level)
        {
            int count = 0;
            float checkDistance = 5f; // Tile spacing

            // Check 4 cardinal directions
            Vector3[] directions = {
                Vector3.forward * checkDistance,
                Vector3.back * checkDistance,
                Vector3.left * checkDistance,
                Vector3.right * checkDistance
            };

            foreach (var dir in directions)
            {
                Vector3 checkPos = tile.WorldPosition + dir;
                foreach (var otherTile in level.PlacedTiles)
                {
                    if (Vector3.Distance(otherTile.WorldPosition, checkPos) < 1f)
                    {
                        count++;
                        break;
                    }
                }
            }

            return count;
        }

        private bool IsValidPlacementPosition(Vector3 position, WFCLevel level)
        {
            // Check position is not too close to existing hidden rooms
            foreach (var room in placedHiddenRooms)
            {
                if (Vector3.Distance(room.position, position) < 15f)
                {
                    return false; // Too close to another hidden room
                }
            }

            // Check position is within reasonable level bounds
            float levelRadius = 100f; // Default level size
            if (position.magnitude > levelRadius)
            {
                return false;
            }

            return true;
        }

        private HiddenRoomData CreateHiddenRoom(Vector3 position, int levelNumber)
        {
            hiddenRoomCounter++;
            string secretId = $"HIDDEN_ROOM_L{levelNumber}_{hiddenRoomCounter}";

            // Determine entrance type
            HiddenEntranceType entranceType = DetermineEntranceType();

            var hiddenRoom = new HiddenRoomData
            {
                secretId = secretId,
                position = position,
                levelNumber = levelNumber,
                entranceType = entranceType,
                isDiscovered = false,
                revealCondition = HiddenRevealCondition.Proximity
            };

            // Create entrance prefab instance
            CreateEntrancePrefab(hiddenRoom);

            return hiddenRoom;
        }

        private HiddenEntranceType DetermineEntranceType()
        {
            // Weighted selection: false walls most common, destructible second, invisible trigger rare
            float roll = Random.value;

            if (roll < 0.5f)
            {
                return HiddenEntranceType.FalseWall;
            }
            else if (roll < 0.85f)
            {
                return HiddenEntranceType.DestructibleBarrier;
            }
            else
            {
                return HiddenEntranceType.InvisibleTrigger;
            }
        }

        private void CreateEntrancePrefab(HiddenRoomData room)
        {
            GameObject prefabToUse = null;

            switch (room.entranceType)
            {
                case HiddenEntranceType.FalseWall:
                    prefabToUse = falseWallPrefab;
                    break;
                case HiddenEntranceType.DestructibleBarrier:
                    prefabToUse = destructibleBarrierPrefab;
                    break;
                case HiddenEntranceType.InvisibleTrigger:
                    prefabToUse = invisibleTriggerPrefab;
                    break;
            }

            if (prefabToUse == null)
            {
                Debug.LogWarning($"[SecretRoomPlacer] No prefab for entrance type {room.entranceType}");
                return;
            }

            // Instantiate entrance at room position
            // In production, this would be pooled or managed by a separate system
            // For now, we create the prefab reference for later instantiation
            room.entrancePrefab = prefabToUse;
        }

        private void RegisterWithSecretTracker()
        {
            if (SecretTracker.Instance == null)
            {
                Debug.LogWarning("[SecretRoomPlacer] SecretTracker not found - cannot register hidden rooms");
                return;
            }

            foreach (var room in placedHiddenRooms)
            {
                SecretTracker.Instance.RegisterHiddenRoom(room.secretId, room.position);
            }
        }

        #endregion
    }

    #region Data Types

    /// <summary>
    /// Data for a placed hidden room.
    /// </summary>
    [System.Serializable]
    public class HiddenRoomData
    {
        public string secretId;
        public Vector3 position;
        public int levelNumber;
        public HiddenEntranceType entranceType;
        public HiddenRevealCondition revealCondition;
        public bool isDiscovered;
        public GameObject entrancePrefab;

        /// <summary>
        /// Room size for spatial checks.
        /// </summary>
        public Vector3 roomSize = new Vector3(10f, 5f, 10f);
    }

    /// <summary>
    /// Types of hidden room entrances.
    /// </summary>
    public enum HiddenEntranceType
    {
        FalseWall,          // Appears as solid wall until approached
        DestructibleBarrier, // Requires destruction to enter
        InvisibleTrigger    // No visual indication, proximity-based
    }

    /// <summary>
    /// Conditions for revealing a hidden room.
    /// </summary>
    public enum HiddenRevealCondition
    {
        Proximity,      // Player gets close enough
        Interaction,    // Player interacts with entrance
        PuzzleSolve,    // Player solves a puzzle
        ItemUse         // Player uses specific item
    }

    #endregion
}
