using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Wave Function Collapse procedural generator.
    /// Produces tile-based levels from constraint-adjacency rules.
    /// </summary>
    public class WfcGenerator : MonoBehaviour
    {
        [Header("WFC Settings")]
        [SerializeField]
        private int gridWidth = 10;
        
        [SerializeField]
        private int gridHeight = 10;
        
        [SerializeField]
        private TextAsset roomRules; // JSON constraint rules
        
        [SerializeField]
        private BiomeRoomDatabase biomeDatabase;
        
        [Header("Debug")]
        [SerializeField]
        private bool generateOnStart = true;
        
        // Core WFC state
        private int[,] grid;
        private string[,] tileTypes;
        private Slot[,] slots;
        private int currentSeed;
        private System.Random random;
        
        // Slot tracking for constraint propagation
        private class Slot
        {
            public HashSet<int> possibleTiles = new HashSet<int>();
            public bool collapsed = false;
            public int tileId = -1;
            
            public Slot(HashSet<int> tiles)
            {
                possibleTiles = new HashSet<int>(tiles);
            }
        }
        
        private void Start()
        {
            if (generateOnStart)
            {
                GenerateLevel(0);
            }
        }
        
        /// <summary>
        /// Generates a level using the WFC algorithm.
        /// </summary>
        /// <param name="seed">Seed for reproducibility (0 = generate new)</param>
        /// <param name="maxRetries">Maximum attempts to generate valid connected layout</param>
        /// <returns>2D grid of tile IDs</returns>
        public int[,] GenerateLevel(int seed, int maxRetries = 10)
        {
            currentSeed = seed == 0 ? LevelSeedSystem.GetNewSeed() : seed;
            
            int[,] result = null;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                // Use different seed for each retry to get different layout
                random = new System.Random(currentSeed + attempt);
                
                InitializeSlots();
                PropagateConstraints();
                CollapseToDeterministic();
                
                // Validate connectivity - ensure all rooms can reach exit
                if (ValidateConnectivity())
                {
                    result = grid;
                    break;
                }
                
                // Clear grid for retry
                grid = new int[gridWidth, gridHeight];
                slots = null;
            }
            
            if (result == null)
            {
                Debug.LogWarning($"Failed to generate connected layout after {maxRetries} attempts");
                // Return best effort - still has grid
                InitializeSlots();
                PropagateConstraints();
                CollapseToDeterministic();
            }
            
            return grid;
        }
        
        /// <summary>
        /// Validates that all tiles form a connected graph (no isolated groups).
        /// </summary>
        private bool ValidateConnectivity()
        {
            // Find all valid tiles
            List<Vector2Int> validTiles = new List<Vector2Int>();
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] >= 0)
                    {
                        validTiles.Add(new Vector2Int(x, y));
                    }
                }
            }
            
            if (validTiles.Count == 0) return false;
            
            // BFS from first tile to see if all others are reachable
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            
            queue.Enqueue(validTiles[0]);
            visited.Add(validTiles[0]);
            
            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left
            };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                
                foreach (var dir in directions)
                {
                    Vector2Int neighbor = current + dir;
                    
                    if (neighbor.x >= 0 && neighbor.x < gridWidth &&
                        neighbor.y >= 0 && neighbor.y < gridHeight &&
                        grid[neighbor.x, neighbor.y] >= 0 &&
                        !visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            
            return visited.Count == validTiles.Count;
        }
        
        /// <summary>
        /// Gets the current seed used for generation.
        /// </summary>
        public int GetCurrentSeed() => currentSeed;
        
        /// <summary>
        /// Gets the biome database reference.
        /// </summary>
        public BiomeRoomDatabase GetBiomeDatabase() => biomeDatabase;
        
        /// <summary>
        /// Gets the grid dimensions.
        /// </summary>
        public Vector2Int GetGridSize() => new Vector2Int(gridWidth, gridHeight);
        
        /// <summary>
        /// Initializes all slots with possible tile states.
        /// </summary>
        private void InitializeSlots()
        {
            slots = new Slot[gridWidth, gridHeight];
            grid = new int[gridWidth, gridHeight];
            tileTypes = new string[gridWidth, gridHeight];
            
            // Get valid tile IDs from biome database
            HashSet<int> validTiles = GetValidTileIds();
            
            // Initialize each slot with all possible tiles
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    slots[x, y] = new Slot(validTiles);
                    grid[x, y] = -1; // Not collapsed yet
                }
            }
        }
        
        /// <summary>
        /// Gets all valid tile IDs from the biome database.
        /// </summary>
        private HashSet<int> GetValidTileIds()
        {
            HashSet<int> validTiles = new HashSet<int>();
            
            if (biomeDatabase != null && biomeDatabase.biomes != null)
            {
                int tileId = 0;
                foreach (var biome in biomeDatabase.biomes)
                {
                    if (biome.rooms != null)
                    {
                        foreach (var room in biome.rooms)
                        {
                            validTiles.Add(tileId++);
                        }
                    }
                }
            }
            else
            {
                // Default tiles if no database
                for (int i = 0; i < 10; i++)
                {
                    validTiles.Add(i);
                }
            }
            
            return validTiles;
        }
        
    /// <summary>
    /// Propagates constraints through the grid.
    /// Iterates until all slots have valid possibilities or are collapsed.
    /// </summary>
    private void PropagateConstraints()
    {
        bool changed = true;
        int iterations = 0;
        int maxIterations = gridWidth * gridHeight * 10;

        while (changed && iterations < maxIterations)
        {
            changed = false;
            iterations++;

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (!slots[x, y].collapsed && slots[x, y].possibleTiles.Count > 1)
                    {
                        if (ReduceConstraints(x, y))
                        {
                            changed = true;
                        }
                    }
                }
            }
        }
    }
        
    /// <summary>
    /// Reduces constraints for a single slot based on neighbors.
    /// </summary>
    private bool ReduceConstraints(int x, int y)
    {
        bool reduced = false;
        HashSet<int> allowedTiles = new HashSet<int>();

        // Get constraints from neighbors
        GetNeighborConstraints(x, y, allowedTiles);

        // Remove disallowed tiles
        if (allowedTiles.Count > 0)
        {
            int previousCount = slots[x, y].possibleTiles.Count;
            slots[x, y].possibleTiles.IntersectWith(allowedTiles);
            reduced = slots[x, y].possibleTiles.Count < previousCount;
            
            // Check for contradiction (no valid tiles)
            if (slots[x, y].possibleTiles.Count == 0)
            {
                Debug.LogWarning($"Contradiction detected at ({x}, {y}) - no valid tiles remain");
                return false;
            }
        }

        return reduced;
    }
        
        /// <summary>
        /// Gets allowed tile IDs based on neighbor connections.
        /// </summary>
        private void GetNeighborConstraints(int x, int y, HashSet<int> allowedTiles)
        {
            // Start with all possible tiles
            allowedTiles.UnionWith(slots[x, y].possibleTiles);
            
            // Define direction pairs (we check opposite direction for neighbor)
            var directionChecks = new (Vector2Int dir, int thisSide, int neighborSide)[]
            {
                (Vector2Int.up, 0, 1),    // This tile's North <-> Neighbor's South
                (Vector2Int.down, 1, 0),  // This tile's South <-> Neighbor's North
                (Vector2Int.right, 2, 3), // This tile's East <-> Neighbor's West
                (Vector2Int.left, 3, 2)   // This tile's West <-> Neighbor's East
            };
            
            // Check each neighbor
            foreach (var check in directionChecks)
            {
                int nx = x + check.dir.x;
                int ny = y + check.dir.y;
                
                if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                {
                    var neighbor = slots[nx, ny];
                    
                    if (neighbor.collapsed)
                    {
                        // Neighbor is collapsed - only allow tiles that connect to it
                        var neighborRoom = biomeDatabase?.GetRoomById(neighbor.tileId);
                        bool neighborHasDoor = neighborRoom != null && neighborRoom.HasDoorOnSide(check.neighborSide);
                        
                        // Filter allowed tiles to only those with matching door state
                        HashSet<int> compatibleTiles = new HashSet<int>();
                        foreach (int tileId in allowedTiles)
                        {
                            var room = biomeDatabase?.GetRoomById(tileId);
                            bool thisHasDoor = room != null && room.HasDoorOnSide(check.thisSide);
                            
                            // Doors must match: both open or both closed
                            if (thisHasDoor == neighborHasDoor)
                            {
                                compatibleTiles.Add(tileId);
                            }
                        }
                        
                        allowedTiles.IntersectWith(compatibleTiles);
                    }
                    else if (neighbor.possibleTiles.Count > 0)
                    {
                        // Neighbor not collapsed - find intersection of possible door states
                        HashSet<int> possibleTiles = new HashSet<int>();
                        
                        foreach (int tileId in allowedTiles)
                        {
                            var room = biomeDatabase?.GetRoomById(tileId);
                            bool thisDoor = room != null && room.HasDoorOnSide(check.thisSide);
                            
                            // Check if neighbor has at least one tile with matching door
                            bool hasCompatible = false;
                            foreach (int neighborTile in neighbor.possibleTiles)
                            {
                                var nRoom = biomeDatabase?.GetRoomById(neighborTile);
                                bool nDoor = nRoom != null && nRoom.HasDoorOnSide(check.neighborSide);
                                
                                if (thisDoor == nDoor)
                                {
                                    hasCompatible = true;
                                    break;
                                }
                            }
                            
                            if (hasCompatible)
                            {
                                possibleTiles.Add(tileId);
                            }
                        }
                        
                        allowedTiles.IntersectWith(possibleTiles);
                    }
                }
            }
        }
        
        /// <summary>
        /// Collapses all slots to deterministic states.
        /// Uses entropy-based selection (fewest possibilities first).
        /// </summary>
        private void CollapseToDeterministic()
        {
            // Sort slots by entropy (fewest possibilities first)
            List<Vector2Int> slotOrder = GetSlotOrderByEntropy();
            
            // Collapse each slot in order
            foreach (var pos in slotOrder)
            {
                if (!slots[pos.x, pos.y].collapsed)
                {
                    CollapseSlot(pos.x, pos.y);
                }
            }
        }
        
        /// <summary>
        /// Gets slots ordered by entropy (least determined first).
        /// </summary>
        private List<Vector2Int> GetSlotOrderByEntropy()
        {
            List<Vector2Int> order = new List<Vector2Int>();
            
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    order.Add(new Vector2Int(x, y));
                }
            }
            
            // Sort by number of possible tiles (ascending)
            order.Sort((a, b) => slots[a.x, a.y].possibleTiles.Count 
                .CompareTo(slots[b.x, b.y].possibleTiles.Count));
            
            return order;
        }
        
    /// <summary>
    /// Collapses a single slot to a deterministic state.
    /// </summary>
    private void CollapseSlot(int x, int y)
    {
        var slot = slots[x, y];

        if (slot.possibleTiles.Count == 0)
        {
            Debug.LogError($"Slot at ({x}, {y}) has no valid tiles! Assigning fallback tile.");
            slot.tileId = GetFallbackTile();
            slot.collapsed = true;
            grid[x, y] = slot.tileId;
            return;
        }

        // Select a tile based on weighted random
        int[] tileArray = new int[slot.possibleTiles.Count];
        slot.possibleTiles.CopyTo(tileArray);

        int selectedIndex = random.Next(tileArray.Length);
        slot.tileId = tileArray[selectedIndex];
        slot.collapsed = true;

        grid[x, y] = slot.tileId;

        // Propagate this collapse to neighbors
        PropagateCollapse(x, y, slot.tileId);
    }

    /// <summary>
    /// Gets a fallback tile when no valid tiles remain.
    /// </summary>
    private int GetFallbackTile()
    {
        if (biomeDatabase != null && biomeDatabase.Biomes != null && 
            biomeDatabase.Biomes.Length > 0 && biomeDatabase.Biomes[0].Rooms != null &&
            biomeDatabase.Biomes[0].Rooms.Length > 0)
        {
            return 0;
        }
        return 0;
    }
        
        /// <summary>
        /// Propagates a collapsed slot's state to neighbors.
        /// </summary>
        private void PropagateCollapse(int x, int y, int tileId)
        {
            // Queue for constraint propagation
            Queue<Vector2Int> propagationQueue = new Queue<Vector2Int>();
            propagationQueue.Enqueue(new Vector2Int(x, y));
            
            while (propagationQueue.Count > 0)
            {
                var pos = propagationQueue.Dequeue();
                var slot = slots[pos.x, pos.y];
                
                if (!slot.collapsed) continue;
                
                // Check all 4 directions
                var directions = new Vector2Int[] {
                    Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left
                };
                
                foreach (var dir in directions)
                {
                    int nx = pos.x + dir.x;
                    int ny = pos.y + dir.y;
                    
                    if (nx >= 0 && nx < gridWidth && ny >= 0 && ny < gridHeight)
                    {
                        var neighbor = slots[nx, ny];
                        if (neighbor.collapsed) continue;
                        
                        int previousCount = neighbor.possibleTiles.Count;
                        
                        // Reduce neighbor constraints based on this collapsed slot
                        HashSet<int> allowed = new HashSet<int>();
                        GetNeighborConstraints(nx, ny, allowed);
                        
                        if (allowed.Count > 0)
                        {
                            neighbor.possibleTiles.IntersectWith(allowed);
                        }
                        
                        // If possibilities were reduced, add neighbor to queue
                        if (neighbor.possibleTiles.Count < previousCount)
                        {
                            propagationQueue.Enqueue(new Vector2Int(nx, ny));
                        }
                        
                        // If only one possibility left, collapse it
                        if (neighbor.possibleTiles.Count == 1 && !neighbor.collapsed)
                        {
                            CollapseSlot(nx, ny);
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Regenerates the level with a new seed.
        /// </summary>
        public void Regenerate()
        {
            GenerateLevel(0);
        }
        
        /// <summary>
        /// Regenerates with a specific seed.
        /// </summary>
        public void RegenerateWithSeed(int seed)
        {
            GenerateLevel(seed);
        }
    }
}