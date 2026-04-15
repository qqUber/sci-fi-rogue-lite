using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Simple dungeon generator - creates rooms connected by corridors.
    /// No external dependencies - works immediately.
    /// </summary>
    public class SimpleDungeonGenerator : MonoBehaviour
    {
        public static SimpleDungeonGenerator Instance { get; private set; }

        [Header("Generation Settings")]
        [Tooltip("Number of rooms to generate")]
        public int roomCount = 8;

        [Tooltip("Minimum room size")]
        public int minRoomSize = 4;

        [Tooltip("Maximum room size")]
        public int maxRoomSize = 8;

        [Tooltip("Corridor width")]
        public int corridorWidth = 2;

        [Tooltip("Tile size in world units")]
        public float tileSize = 1f;

    [Header("Visual Settings")]
    [Tooltip("Floor color")]
    public Color floorColor = new Color(0.25f, 0.25f, 0.35f); // More visible grey-blue

    [Tooltip("Wall color")]
    public Color wallColor = new Color(0.1f, 0.1f, 0.15f); // Darker walls for contrast

    [Tooltip("Corridor color")]
    public Color corridorColor = new Color(0.2f, 0.2f, 0.28f); // Slightly different for corridors

        [Header("Spawn Points")]
        public Vector2Int playerSpawnRoom = Vector2Int.zero;
        public Vector2Int enemySpawnRoom = new Vector2Int(1, 0);

        // Generated dungeon data
        private HashSet<Vector2Int> floorTiles = new HashSet<Vector2Int>();
        private HashSet<Vector2Int> wallTiles = new HashSet<Vector2Int>();
        private List<RectInt> rooms = new List<RectInt>();
        private List<Corridor> corridors = new List<Corridor>();

        // Parent for generated objects
        private Transform dungeonParent;

        // Events
        public event System.Action OnDungeonGenerated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Generate the dungeon.
        /// </summary>
        /// <param name="seed">Random seed (0 for random)</param>
        public void Generate(int seed = 0)
        {
            if (seed == 0)
            {
                seed = System.DateTime.Now.Millisecond;
            }

            Random.InitState(seed);
            ClearDungeon();
            GenerateRooms();
            ConnectRoomsWithCorridors();
            GenerateWalls();
            VisualizeDungeon();
            OnDungeonGenerated?.Invoke();

            Debug.Log($"[SimpleDungeonGenerator] Generated dungeon with {rooms.Count} rooms, seed={seed}");
        }

        private void ClearDungeon()
        {
            floorTiles.Clear();
            wallTiles.Clear();
            rooms.Clear();
            corridors.Clear();

            // Destroy previous dungeon parent
            if (dungeonParent != null)
            {
                if (Application.isPlaying)
                    Destroy(dungeonParent.gameObject);
                else
                    DestroyImmediate(dungeonParent.gameObject);
            }

            dungeonParent = new GameObject("Dungeon").transform;
        }

        private void GenerateRooms()
        {
            // Grid-based room placement
            int gridSize = 20;
            int[,] grid = new int[gridSize, gridSize];

            int attempts = 0;
            int roomsCreated = 0;

            while (roomsCreated < roomCount && attempts < roomCount * 10)
            {
                attempts++;

                // Random room size
                int width = Random.Range(minRoomSize, maxRoomSize + 1);
                int height = Random.Range(minRoomSize, maxRoomSize + 1);

                // Random position in grid
                int x = Random.Range(1, gridSize - width - 1);
                int y = Random.Range(1, gridSize - height - 1);

                // Check if position is free
                bool canPlace = true;
                for (int dx = -1; dx <= width; dx++)
                {
                    for (int dy = -1; dy <= height; dy++)
                    {
                        if (x + dx < 0 || x + dx >= gridSize || y + dy < 0 || y + dy >= gridSize)
                        {
                            canPlace = false;
                            break;
                        }
                        if (grid[x + dx, y + dy] != 0)
                        {
                            canPlace = false;
                            break;
                        }
                    }
                    if (!canPlace) break;
                }

                if (canPlace)
                {
                    // Mark grid
                    for (int dx = 0; dx < width; dx++)
                    {
                        for (int dy = 0; dy < height; dy++)
                        {
                            grid[x + dx, y + dy] = 1;
                            floorTiles.Add(new Vector2Int(x + dx, y + dy));
                        }
                    }

                    rooms.Add(new RectInt(x, y, width, height));
                    roomsCreated++;
                }
            }
        }

        private void ConnectRoomsWithCorridors()
        {
            if (rooms.Count < 2) return;

            // Connect each room to the next
            for (int i = 0; i < rooms.Count - 1; i++)
            {
                ConnectRooms(rooms[i], rooms[i + 1]);
            }

            // Connect last room to first (circular)
            if (rooms.Count > 2)
            {
                ConnectRooms(rooms[rooms.Count - 1], rooms[0]);
            }
        }

        private void ConnectRooms(RectInt roomA, RectInt roomB)
        {
            // Get center points
            Vector2Int centerA = new Vector2Int(
                roomA.x + roomA.width / 2,
                roomA.y + roomA.height / 2
            );
            Vector2Int centerB = new Vector2Int(
                roomB.x + roomB.width / 2,
                roomB.y + roomB.height / 2
            );

            // L-shaped corridor
            Vector2Int current = centerA;

            // Horizontal first
            while (current.x != centerB.x)
            {
                for (int w = 0; w < corridorWidth; w++)
                {
                    Vector2Int tile = new Vector2Int(current.x, current.y + w);
                    floorTiles.Add(tile);
                }
                current.x += current.x < centerB.x ? 1 : -1;
            }

            // Then vertical
            while (current.y != centerB.y)
            {
                for (int w = 0; w < corridorWidth; w++)
                {
                    Vector2Int tile = new Vector2Int(current.x + w, current.y);
                    floorTiles.Add(tile);
                }
                current.y += current.y < centerB.y ? 1 : -1;
            }

            corridors.Add(new Corridor { start = centerA, end = centerB });
        }

        private void GenerateWalls()
        {
            foreach (Vector2Int floor in floorTiles)
            {
                // Check all 4 neighbors
                CheckAndAddWall(floor + Vector2Int.up);
                CheckAndAddWall(floor + Vector2Int.down);
                CheckAndAddWall(floor + Vector2Int.left);
                CheckAndAddWall(floor + Vector2Int.right);
            }
        }

        private void CheckAndAddWall(Vector2Int pos)
        {
            if (!floorTiles.Contains(pos) && !wallTiles.Contains(pos))
            {
                wallTiles.Add(pos);
            }
        }

        private void VisualizeDungeon()
        {
            // Create floor parent
            Transform floorParent = new GameObject("Floors").transform;
            floorParent.SetParent(dungeonParent);

            // Create wall parent
            Transform wallParent = new GameObject("Walls").transform;
            wallParent.SetParent(dungeonParent);

            // Create tiles
            GameObject floorPrefab = CreateFloorTile();
            GameObject wallPrefab = CreateWallTile();

            // Spawn floor tiles
            foreach (Vector2Int pos in floorTiles)
            {
                Vector3 worldPos = new Vector3(pos.x * tileSize, pos.y * tileSize, 0);
                GameObject tile = Instantiate(floorPrefab, worldPos, Quaternion.identity, floorParent);
                tile.name = $"Floor_{pos.x}_{pos.y}";
            }

            // Spawn wall tiles
            foreach (Vector2Int pos in wallTiles)
            {
                Vector3 worldPos = new Vector3(pos.x * tileSize, pos.y * tileSize, 0);
                GameObject tile = Instantiate(wallPrefab, worldPos, Quaternion.identity, wallParent);
                tile.name = $"Wall_{pos.x}_{pos.y}";
            }

            // Cleanup prefabs (they were just templates)
            Destroy(floorPrefab);
            Destroy(wallPrefab);

            // Add collider to walls
            AddColliderToWalls(wallParent);
        }

        private GameObject CreateFloorTile()
        {
            GameObject tile = new GameObject("FloorTemplate");
            SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
            sr.sprite = CreateTileSprite(floorColor);
            sr.sortingOrder = 0;
            sr.color = floorColor;
            return tile;
        }

        private GameObject CreateWallTile()
        {
            GameObject tile = new GameObject("WallTemplate");
            SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
            sr.sprite = CreateTileSprite(wallColor);
            sr.sortingOrder = 1;
            sr.color = wallColor;

            // Add collider for walls
            BoxCollider2D col = tile.AddComponent<BoxCollider2D>();
            col.size = new Vector2(tileSize, tileSize);

            return tile;
        }

        private void AddColliderToWalls(Transform wallParent)
        {
            // Composite collider would be better, but for simplicity we use individual colliders
            // Already added in CreateWallTile
        }

        private Sprite CreateTileSprite(Color color)
        {
            int size = 32;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            tex.SetPixels(pixels);
            tex.Apply();

            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        /// <summary>
        /// Get a random spawn position in a room.
        /// </summary>
        public Vector2 GetRandomFloorPosition()
        {
            if (floorTiles.Count == 0)
            {
                Debug.LogWarning("[SimpleDungeonGenerator] No floor tiles! Generate dungeon first.");
                return Vector2.zero;
            }

            // Pick random room
            if (rooms.Count > 0)
            {
                RectInt room = rooms[Random.Range(0, rooms.Count)];
                float x = (room.x + Random.Range(1, room.width - 1)) * tileSize;
                float y = (room.y + Random.Range(1, room.height - 1)) * tileSize;
                return new Vector2(x, y);
            }

            // Fallback: random floor tile
            var enumerator = floorTiles.GetEnumerator();
            enumerator.MoveNext();
            return new Vector2(enumerator.Current.x * tileSize, enumerator.Current.y * tileSize);
        }

        /// <summary>
        /// Get player spawn position (first room center).
        /// </summary>
        public Vector2 GetPlayerSpawnPosition()
        {
            if (rooms.Count == 0)
            {
                Debug.LogWarning("[SimpleDungeonGenerator] No rooms! Generate dungeon first.");
                return Vector2.zero;
            }

            RectInt firstRoom = rooms[0];
            float x = (firstRoom.x + firstRoom.width / 2f) * tileSize;
            float y = (firstRoom.y + firstRoom.height / 2f) * tileSize;
            return new Vector2(x, y);
        }

        /// <summary>
        /// Get enemy spawn position (different room than player).
        /// </summary>
        public Vector2 GetEnemySpawnPosition()
        {
            if (rooms.Count <= 1)
            {
                return GetRandomFloorPosition();
            }

            // Pick room different from player spawn (index 0)
            int roomIndex = Random.Range(1, rooms.Count);
            RectInt room = rooms[roomIndex];
            float x = (room.x + Random.Range(1, room.width - 1)) * tileSize;
            float y = (room.y + Random.Range(1, room.height - 1)) * tileSize;
            return new Vector2(x, y);
        }

        /// <summary>
        /// Get all floor tiles (for navigation).
        /// </summary>
        public HashSet<Vector2Int> GetFloorTiles()
        {
            return new HashSet<Vector2Int>(floorTiles);
        }

        private struct Corridor
        {
            public Vector2Int start;
            public Vector2Int end;
        }
    }
}
