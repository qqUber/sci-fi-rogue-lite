using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Adds procedural details to generated rooms using Perlin noise.
    /// Handles props, decorations, and environmental variance.
    /// </summary>
    public class NoiseDetailGenerator : MonoBehaviour
    {
        [Header("Noise Settings")]
        [SerializeField]
        private float noiseScale = 0.1f;
        
        [SerializeField]
        private float detailDensity = 0.3f;
        
        [Header("Detail Prefabs")]
        [SerializeField]
        private GameObject[] propPrefabs; // Crates, barrels, etc.
        
        [SerializeField]
        private GameObject[] decorationPrefabs; // Lights, particles, etc.
        
        [SerializeField]
        private GameObject[] hazardPrefabs; // Spikes, gaps, etc.
        
        [Header("Biome Overrides")]
        [SerializeField]
        private bool useBiomeMaterials = true;
        
        [SerializeField]
        private Color[] biomeAccentColors; // Per-biome accent colors
        
        private System.Random random;
        
        /// <summary>
        /// Adds procedural details to a room based on noise.
        /// </summary>
        /// <param name="room">The room to add details to</param>
        /// <param name="seed">Random seed for reproducibility</param>
        public void AddDetails(Room room, int seed)
        {
            random = new System.Random(seed);
            
            if (room == null)
            {
                Debug.LogWarning("Cannot add details: room is null");
                return;
            }
            
            GenerateProps(room);
            GenerateDecorations(room);
            GenerateHazards(room);
            ApplyBiomeVariance(room);
        }
        
        /// <summary>
        /// Adds props (crates, barrels, interactive objects) using noise.
        /// </summary>
        private void GenerateProps(Room room)
        {
            if (propPrefabs == null || propPrefabs.Length == 0) return;
            
            Vector2Int roomSize = room.GetSize();
            
            for (int x = 0; x < roomSize.x; x++)
            {
                for (int y = 0; y < roomSize.y; y++)
                {
                    float noiseValue = GetNoiseValue(x, y, room.GetSeed());
                    
                    // Place prop if noise indicates and random chance
                    if (noiseValue < detailDensity && random.NextDouble() < 0.5)
                    {
                        int propIndex = random.Next(propPrefabs.Length);
                        GameObject prop = propPrefabs[propIndex];
                        
                        if (prop != null)
                        {
                            Vector3 worldPos = room.GetWorldPosition(x, y);
                            SpawnDetail(prop, worldPos, room.transform);
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Adds decorations (lights, particles, ambient effects) using noise.
        /// </summary>
        private void GenerateDecorations(Room room)
        {
            if (decorationPrefabs == null || decorationPrefabs.Length == 0) return;
            
            Vector2Int roomSize = room.GetSize();
            
            for (int x = 0; x < roomSize.x; x++)
            {
                for (int y = 0; y < roomSize.y; y++)
                {
                    float noiseValue = GetNoiseValue(x + 1000, y + 1000, room.GetSeed());
                    
                    // Place decoration with lower density
                    if (noiseValue < detailDensity * 0.5f && random.NextDouble() < 0.3)
                    {
                        int decorIndex = random.Next(decorationPrefabs.Length);
                        GameObject decor = decorationPrefabs[decorIndex];
                        
                        if (decor != null)
                        {
                            Vector3 worldPos = room.GetWorldPosition(x, y);
                            SpawnDetail(decor, worldPos, room.transform);
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Adds hazards (environmental dangers) using noise.
        /// </summary>
        private void GenerateHazards(Room room)
        {
            if (hazardPrefabs == null || hazardPrefabs.Length == 0) return;
            
            Vector2Int roomSize = room.GetSize();
            
            for (int x = 0; x < roomSize.x; x++)
            {
                for (int y = 0; y < roomSize.y; y++)
                {
                    float noiseValue = GetNoiseValue(x + 2000, y + 2000, room.GetSeed());
                    
                    // Hazards are rarer
                    if (noiseValue < detailDensity * 0.2f && random.NextDouble() < 0.2)
                    {
                        int hazardIndex = random.Next(hazardPrefabs.Length);
                        GameObject hazard = hazardPrefabs[hazardIndex];
                        
                        if (hazard != null)
                        {
                            Vector3 worldPos = room.GetWorldPosition(x, y);
                            SpawnDetail(hazard, worldPos, room.transform);
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Applies biome-specific color and material variance.
        /// </summary>
        private void ApplyBiomeVariance(Room room)
        {
            if (!useBiomeMaterials || biomeAccentColors == null) return;
            
            int biomeIndex = room.GetBiomeIndex();
            
            if (biomeIndex >= 0 && biomeIndex < biomeAccentColors.Length)
            {
                Renderer[] renderers = room.GetComponentsInChildren<Renderer>();
                Color accent = biomeAccentColors[biomeIndex];
                
                foreach (Renderer r in renderers)
                {
                    // Apply accent color to materials
                    // TODO: Implement proper material override
                }
            }
        }
        
        /// <summary>
        /// Gets a Perlin noise value for position.
        /// </summary>
        private float GetNoiseValue(int x, int y, int seed)
        {
            float xCoord = (float)x * noiseScale + seed;
            float yCoord = (float)y * noiseScale + seed;
            
            return Mathf.PerlinNoise(xCoord, yCoord);
        }
        
        /// <summary>
        /// Spawns a detail prefab at the specified position.
        /// </summary>
        private void SpawnDetail(GameObject prefab, Vector3 position, Transform parent)
        {
            if (prefab == null) return;
            
            GameObject detail = Instantiate(prefab, position, Quaternion.identity, parent);
            
            // Add some random rotation and scale variance
            float rotationVariance = (float)(random.NextDouble() * 60 - 30);
            detail.transform.Rotate(0, rotationVariance, 0);
            
            float scaleVariance = (float)(random.NextDouble() * 0.4 + 0.8);
            detail.transform.localScale *= scaleVariance;
        }
        
        /// <summary>
        /// Sets the noise scale for detail generation.
        /// </summary>
        public void SetNoiseScale(float scale)
        {
            noiseScale = Mathf.Max(0.01f, scale);
        }
        
        /// <summary>
        /// Sets the detail density.
        /// </summary>
        public void SetDetailDensity(float density)
        {
            detailDensity = Mathf.Clamp01(density);
        }
        
        /// <summary>
        /// Sets biome accent colors.
        /// </summary>
        public void SetBiomeAccentColors(Color[] colors)
        {
            if (colors != null)
            {
                biomeAccentColors = colors;
            }
        }
        
        /// <summary>
        /// Simple Room class for detail generation target.
        /// </summary>
        public class Room
        {
            private Transform _transform;
            private Vector2Int size;
            private int seed;
            private int biomeIndex;
            
            public Room(Transform t, Vector2Int roomSize, int roomSeed, int biome)
            {
                _transform = t;
                size = roomSize;
                seed = roomSeed;
                biomeIndex = biome;
            }
            
            public Transform transform => _transform;
            
            public Vector2Int GetSize() => size;
            
            public int GetSeed() => seed;
            
            public int GetBiomeIndex() => biomeIndex;
            
            public Vector3 GetWorldPosition(int x, int y)
            {
                return transform.position + new Vector3(x, 0, y);
            }
            
            public T[] GetComponentsInChildren<T>()
            {
                return transform.GetComponentsInChildren<T>();
            }
        }
    }
}