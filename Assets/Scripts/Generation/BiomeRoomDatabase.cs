using System.Collections.Generic;
using UnityEngine;

namespace SciFiRogueLite.Generation
{
    /// <summary>
    /// Room template database for procedural generation.
    /// Defines biomes and their room variants with connection points.
    /// </summary>
    [CreateAssetMenu(fileName = "RoomDatabase", menuName = "Roguelite/Room Database")]
    public class BiomeRoomDatabase : ScriptableObject
    {
        [Header("Biomes")]
        [SerializeField]
        private Biome[] biomes;
        
        /// <summary>
        /// Gets all biomes in the database.
        /// </summary>
        public Biome[] Biomes => biomes;
        
        /// <summary>
        /// Gets a biome by index.
        /// </summary>
        public Biome GetBiome(int index)
        {
            if (biomes == null || index < 0 || index >= biomes.Length)
                return null;
            return biomes[index];
        }
        
        /// <summary>
        /// Gets a biome by name.
        /// </summary>
        public Biome GetBiomeByName(string name)
        {
            if (biomes == null) return null;
            
            foreach (var biome in biomes)
            {
                if (biome.name == name) return biome;
            }
            return null;
        }
        
        /// <summary>
        /// Gets the total number of rooms across all biomes.
        /// </summary>
        public int GetTotalRoomCount()
        {
            int count = 0;
            if (biomes != null)
            {
                foreach (var biome in biomes)
                {
                    count += biome.rooms?.Length ?? 0;
                }
            }
            return count;
        }
        
        /// <summary>
        /// Gets a room by global ID.
        /// </summary>
        public RoomTemplate GetRoomById(int globalId)
        {
            if (biomes == null) return null;
            
            int currentId = 0;
            foreach (var biome in biomes)
            {
                if (biome.rooms != null)
                {
                    foreach (var room in biome.rooms)
                    {
                        if (currentId == globalId) return room;
                        currentId++;
                    }
                }
            }
            return null;
        }
        
        /// <summary>
        /// Defines a biome with distinct visual and connection properties.
        /// </summary>
        [System.Serializable]
        public class Biome
        {
            [SerializeField]
            private string name; // "SpaceStation", "Colony", "AbandonedShip"
            
            [SerializeField]
            private RoomTemplate[] rooms;
            
            [SerializeField]
            private Material floorMaterial;
            
            [SerializeField]
            private Material wallMaterial;
            
            [SerializeField]
            private Color ambientColor = Color.gray;
            
            [SerializeField]
            private Color accentColor = Color.white;
            
            [SerializeField]
            private int difficultyWeight = 1;
            
            public string Name => name;
            public RoomTemplate[] Rooms => rooms;
            public Material FloorMaterial => floorMaterial;
            public Material WallMaterial => wallMaterial;
            public Color AmbientColor => ambientColor;
            public Color AccentColor => accentColor;
            public int DifficultyWeight => difficultyWeight;
            
            /// <summary>
            /// Gets the number of rooms in this biome.
            /// </summary>
            public int RoomCount => rooms?.Length ?? 0;
            
            /// <summary>
            /// Gets a room by index within this biome.
            /// </summary>
            public RoomTemplate GetRoom(int index)
            {
                if (rooms == null || index < 0 || index >= rooms.Length)
                    return null;
                return rooms[index];
            }
        }
        
        /// <summary>
        /// Defines a room template with connection points.
        /// </summary>
        [System.Serializable]
        public class RoomTemplate
        {
            [SerializeField]
            private string roomId;
            
            [SerializeField]
            private GameObject prefab;
            
            [SerializeField]
            private DoorConnection[] doors; // N, S, E, W
            
            [SerializeField]
            private int[] validNextBiomes; // Biome indices that can follow this room
            
            [SerializeField]
            private int minEnemies = 0;
            
            [SerializeField]
            private int maxEnemies = 3;
            
            [SerializeField]
            private bool hasChests = false;
            
            [SerializeField]
            private bool isStartRoom = false;
            
            [SerializeField]
            private bool isBossRoom = false;
            
            [SerializeField]
            private bool isExitRoom = false;
            
            public string RoomId => roomId;
            public GameObject Prefab => prefab;
            public DoorConnection[] Doors => doors;
            public int[] ValidNextBiomes => validNextBiomes;
            public int MinEnemies => minEnemies;
            public int MaxEnemies => maxEnemies;
            public bool HasChests => hasChests;
            public bool IsStartRoom => isStartRoom;
            public bool IsBossRoom => isBossRoom;
            public bool IsExitRoom => isExitRoom;
            
            /// <summary>
            /// Checks if this room has a door in the specified direction.
            /// </summary>
            public bool HasDoor(DoorDirection direction)
            {
                if (doors == null) return false;
                
                foreach (var door in doors)
                {
                    if (door.direction == direction && door.isOpen)
                        return true;
                }
                return false;
            }
            
            /// <summary>
            /// Checks if this room has a door on the specified side index (0=North, 1=South, 2=East, 3=West).
            /// </summary>
            public bool HasDoorOnSide(int sideIndex)
            {
                return HasDoor((DoorDirection)sideIndex);
            }
            
            /// <summary>
            /// Gets the number of open connections.
            /// </summary>
            public int OpenDoorCount()
            {
                if (doors == null) return 0;
                
                int count = 0;
                foreach (var door in doors)
                {
                    if (door.isOpen) count++;
                }
                return count;
            }
        }
        
        /// <summary>
        /// Defines a door connection point.
        /// </summary>
        [System.Serializable]
        public class DoorConnection
        {
            [SerializeField]
            private DoorDirection direction;
            
            [SerializeField]
            private bool isOpen = true;
            
            [SerializeField]
            private bool requiresKey = false;
            
            [SerializeField]
            private string requiredItemId;
            
            [SerializeField]
            private Vector2 position; // Relative position in room
            
            public DoorDirection Direction => direction;
            public bool IsOpen => isOpen;
            public bool RequiresKey => requiresKey;
            public string RequiredItemId => requiredItemId;
            public Vector2 Position => position;
        }
        
        /// <summary>
        /// Cardinal directions for door connections.
        /// </summary>
        [System.Serializable]
        public enum DoorDirection
        {
            North = 0,
            South = 1,
            East = 2,
            West = 3
        }
    }
}