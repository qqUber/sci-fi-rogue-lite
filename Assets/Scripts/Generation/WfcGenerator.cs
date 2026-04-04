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
        /// <returns>2D grid of tile IDs</returns>
        public int[,] GenerateLevel(int seed)
        {
            currentSeed = seed == 0 ? LevelSeedSystem.GetNewSeed() : seed;
            random = new System.Random(currentSeed);
            
            InitializeSlots();
            PropagateConstraints();
            CollapseToDeterministic();
            
            return grid;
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
            // TODO: Implement constraint propagation
            // 1. For each slot, check adjacency constraints
            // 2. Remove impossible tiles based on neighbor states
            // 3. Repeat until stable (no more reductions)
            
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
                slots[x, y].possibleTiles.IntersectWith(allowedTiles);
                reduced = slots[x, y].possibleTiles.Count > 0;
            }
            
            return reduced;
        }
        
        /// <summary>
        /// Gets allowed tile IDs based on neighbor connections.
        /// </summary>
        private void GetNeighborConstraints(int x, int y, HashSet<int> allowedTiles)
        {
            // For each direction, check what tiles can connect
            // N, S, E, W connection compatibility
            
            // TODO: Implement adjacency rules from roomRules JSON
            // This would check door compatibility between adjacent rooms
            
            // Default: all tiles allowed if no constraints
            if (allowedTiles.Count == 0)
            {
                foreach (var tile in slots[x, y].possibleTiles)
                {
                    allowedTiles.Add(tile);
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
                Debug.LogWarning($"Slot at ({x}, {y}) has no valid tiles!");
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
        /// Propagates a collapsed slot's state to neighbors.
        /// </summary>
        private void PropagateCollapse(int x, int y, int tileId)
        {
            // Propagate to N, S, E, W neighbors
            // They can now only accept tiles compatible with this one
            
            // TODO: Implement actual propagation based on door connections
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