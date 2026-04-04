using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Validates level connectivity to ensure all paths lead to exit.
    /// Uses BFS to verify reachability from spawn to exit.
    /// </summary>
    public class ConnectivityValidator : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        private bool validateOnGenerate = true;
        
        [SerializeField]
        private bool allowDeadEnds = false; // If false, all rooms must connect to exit
        
        [SerializeField]
        private float validationTimeout = 5f; // Seconds
        
        /// <summary>
        /// Validates that a path exists from spawn to exit.
        /// </summary>
        /// <param name="grid">The tile grid</param>
        /// <param name="exitPos">Position of the exit tile</param>
        /// <returns>True if path exists</returns>
        public bool ValidateConnectivity(int[,] grid, Vector2Int exitPos)
        {
            if (grid == null) return false;
            
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            
            // Find spawn position (assumed to be at 0,0 or first valid tile)
            Vector2Int spawnPos = FindSpawnPoint(grid);
            
            // BFS from spawn to exit
            return BfsPathExists(grid, spawnPos, exitPos, width, height);
        }
        
        /// <summary>
        /// Validates that all tiles can reach the exit (no isolated rooms).
        /// </summary>
        /// <param name="grid">The tile grid</param>
        /// <param name="exitPos">Position of the exit tile</param>
        /// <returns>True if all rooms reachable</returns>
        public bool ValidateFullConnectivity(int[,] grid, Vector2Int exitPos)
        {
            if (grid == null || allowDeadEnds) return allowDeadEnds;
            
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            
            Vector2Int spawnPos = FindSpawnPoint(grid);
            
            // BFS from spawn to find all reachable tiles
            HashSet<Vector2Int> reachable = BfsReachableTiles(grid, spawnPos, width, height);
            
            // Check all valid tiles are reachable
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y] >= 0 && !reachable.Contains(new Vector2Int(x, y)))
                    {
                        return false;
                    }
                }
            }
            
            return true;
        }
        
        /// <summary>
        /// Finds a path from spawn to exit and returns it.
        /// </summary>
        /// <param name="grid">The tile grid</param>
        /// <param name="exitPos">Position of the exit tile</param>
        /// <returns>List of positions forming the path, or null if no path</returns>
        public List<Vector2Int> FindPathToExit(int[,] grid, Vector2Int exitPos)
        {
            if (grid == null) return null;
            
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            
            Vector2Int spawnPos = FindSpawnPoint(grid);
            
            // BFS with path tracking
            return BfsFindPath(grid, spawnPos, exitPos, width, height);
        }
        
        /// <summary>
        /// Finds the spawn point in the grid.
        /// </summary>
        private Vector2Int FindSpawnPoint(int[,] grid)
        {
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            
            // Default: return (0, 0)
            // TODO: Could be enhanced to find start room marker
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y] >= 0)
                        return new Vector2Int(x, y);
                }
            }
            
            return new Vector2Int(0, 0);
        }
        
        /// <summary>
        /// BFS to check if a path exists between two points.
        /// </summary>
        private bool BfsPathExists(int[,] grid, Vector2Int start, Vector2Int end, int width, int height)
        {
            if (!IsValidPosition(start, width, height) || !IsValidPosition(end, width, height))
                return false;
            
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            
            queue.Enqueue(start);
            visited.Add(start);
            
            Vector2Int[] directions = {
                Vector2Int.up,    // North
                Vector2Int.down,  // South
                Vector2Int.right, // East
                Vector2Int.left   // West
            };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                
                if (current == end)
                    return true;
                
                // Check all neighbors
                foreach (var dir in directions)
                {
                    Vector2Int neighbor = current + dir;
                    
                    if (IsValidPosition(neighbor, width, height) &&
                        grid[neighbor.x, neighbor.y] >= 0 &&
                        !visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            
            return false;
        }
        
        /// <summary>
        /// BFS to find all reachable tiles from start.
        /// </summary>
        private HashSet<Vector2Int> BfsReachableTiles(int[,] grid, Vector2Int start, int width, int height)
        {
            HashSet<Vector2Int> reachable = new HashSet<Vector2Int>();
            
            if (!IsValidPosition(start, width, height))
                return reachable;
            
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            reachable.Add(start);
            
            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left
            };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                
                foreach (var dir in directions)
                {
                    Vector2Int neighbor = current + dir;
                    
                    if (IsValidPosition(neighbor, width, height) &&
                        grid[neighbor.x, neighbor.y] >= 0 &&
                        !reachable.Contains(neighbor))
                    {
                        reachable.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            
            return reachable;
        }
        
        /// <summary>
        /// BFS to find a path between two points.
        /// </summary>
        private List<Vector2Int> BfsFindPath(int[,] grid, Vector2Int start, Vector2Int end, int width, int height)
        {
            if (!IsValidPosition(start, width, height) || !IsValidPosition(end, width, height))
                return null;
            
            // BFS with parent tracking
            Dictionary<Vector2Int, Vector2Int> parent = new Dictionary<Vector2Int, Vector2Int>();
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            
            queue.Enqueue(start);
            parent[start] = start;
            
            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left
            };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                
                if (current == end)
                {
                    // Reconstruct path
                    List<Vector2Int> path = new List<Vector2Int>();
                    Vector2Int node = end;
                    while (node != start)
                    {
                        path.Add(node);
                        node = parent[node];
                    }
                    path.Add(start);
                    path.Reverse();
                    return path;
                }
                
                foreach (var dir in directions)
                {
                    Vector2Int neighbor = current + dir;
                    
                    if (IsValidPosition(neighbor, width, height) &&
                        grid[neighbor.x, neighbor.y] >= 0 &&
                        !parent.ContainsKey(neighbor))
                    {
                        parent[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }
            
            return null; // No path found
        }
        
        /// <summary>
        /// Checks if a position is valid in the grid.
        /// </summary>
        private bool IsValidPosition(Vector2Int pos, int width, int height)
        {
            return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
        }
        
        /// <summary>
        /// Gets the number of isolated groups in the grid.
        /// </summary>
        public int CountIsolatedGroups(int[,] grid)
        {
            if (grid == null) return 0;
            
            int width = grid.GetLength(0);
            int height = grid.GetLength(1);
            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            int groupCount = 0;
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    if (grid[x, y] >= 0 && !visited.Contains(pos))
                    {
                        // BFS to mark all connected tiles
                        BfsMarkConnected(grid, pos, visited, width, height);
                        groupCount++;
                    }
                }
            }
            
            return groupCount;
        }
        
        /// <summary>
        /// Marks all tiles reachable from start as visited.
        /// </summary>
        private void BfsMarkConnected(int[,] grid, Vector2Int start, HashSet<Vector2Int> visited, int width, int height)
        {
            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(start);
            visited.Add(start);
            
            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.right, Vector2Int.left
            };
            
            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();
                
                foreach (var dir in directions)
                {
                    Vector2Int neighbor = current + dir;
                    
                    if (IsValidPosition(neighbor, width, height) &&
                        grid[neighbor.x, neighbor.y] >= 0 &&
                        !visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
    }
}