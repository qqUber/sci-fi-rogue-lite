using System.Collections.Generic;
using UnityEngine;
using SciFiRogueLite.Core;
using SciFiRogueLite.Data;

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
        /// Gets the biome index for a given global room ID.
        /// </summary>
        public int GetBiomeIndexForRoomId(int globalId)
        {
            if (biomes == null) return 0;

            int currentId = 0;
            for (int biomeIndex = 0; biomeIndex < biomes.Length; biomeIndex++)
            {
                if (biomes[biomeIndex].rooms != null)
                {
                    foreach (var room in biomes[biomeIndex].rooms)
                    {
                        if (currentId == globalId) return biomeIndex;
                        currentId++;
                    }
                }
            }
            return 0;
        }

        /// <summary>
        /// Gets a random room for a specific biome.
        /// </summary>
        public RoomTemplate GetRandomRoom(int biomeIndex, System.Random random)
        {
            var biome = GetBiome(biomeIndex);
            if (biome == null || biome.rooms == null || biome.rooms.Length == 0)
                return null;

            int index = random.Next(biome.rooms.Length);
            return biome.rooms[index];
        }

        /// <summary>
        /// Adds a new biome from BiomeData ScriptableObject.
        /// Validates BiomeType and creates Biome entry with room templates.
        /// Per D-01, D-02, D-03.
        /// </summary>
        public void AddNewBiome(BiomeData data)
        {
            // Validate BiomeType exists in enum
            if (!System.Enum.IsDefined(typeof(BiomeType), data.biomeType))
            {
                Debug.LogError($"Invalid BiomeType: {data.biomeType}");
                return;
            }

            // Expand biome array
            var newBiomes = new Biome[biomes.Length + 1];
            System.Array.Copy(biomes, newBiomes, biomes.Length);

            // Create Biome entry from BiomeData
            newBiomes[biomes.Length] = new Biome
            {
                biomeType = data.biomeType,
                rooms = GenerateBiomeRooms(data),
                ambientColor = data.ambientColor,
                accentColor = data.accentColor,
                difficultyWeight = data.difficultyWeight
            };

            biomes = newBiomes;
        }

        /// <summary>
        /// Generates room templates for a biome based on BiomeData.
        /// </summary>
        private RoomTemplate[] GenerateBiomeRooms(BiomeData data)
        {
            // Generate 3-5 rooms per biome for variety
            int roomCount = UnityEngine.Random.Range(3, 6);
            var rooms = new RoomTemplate[roomCount];

            for (int i = 0; i < roomCount; i++)
            {
                string roomId = $"{data.displayName.Replace(" ", "")}_Room{i + 1}";
                rooms[i] = CreateRoom(roomId, 2, false, false, false);
            }

            return rooms;
        }

        /// <summary>
        /// Loads all BiomeData assets from Assets/Scripts/Data/BiomeData/ and adds them to database.
        /// </summary>
        public void LoadBiomeDataAssets()
        {
            var biomeDataAssets = Resources.LoadAll<BiomeData>("BiomeData/");
            if (biomeDataAssets == null || biomeDataAssets.Length == 0)
            {
                Debug.LogWarning("No BiomeData assets found in Resources/BiomeData/");
                return;
            }

            foreach (var data in biomeDataAssets)
            {
                AddNewBiome(data);
            }

            Debug.Log($"Loaded {biomeDataAssets.Length} BiomeData assets");
        }
        
        /// <summary>
        /// Generates default room templates for demonstration purposes.
        /// These create distinct visual characters for each biome.
        /// </summary>
        public void GenerateDefaultRooms()
        {
            if (biomes == null || biomes.Length < 3)
            {
                // Create default biomes
                biomes = new Biome[3];
            }
            
            // Space Station biome - clean, metallic, blue/white accents
            biomes[0] = new Biome
            {
                biomeType = BiomeType.SpaceStation,
                rooms = GenerateSpaceStationRooms(),
                ambientColor = new Color(0.2f, 0.3f, 0.5f),
                accentColor = new Color(0.4f, 0.8f, 1f),
                difficultyWeight = 1
            };
            
            // Colony biome - industrial, orange/rust accents
            biomes[1] = new Biome
            {
                biomeType = BiomeType.Colony,
                rooms = GenerateColonyRooms(),
                ambientColor = new Color(0.3f, 0.2f, 0.1f),
                accentColor = new Color(1f, 0.5f, 0.2f),
                difficultyWeight = 2
            };
            
            // Abandoned Ship biome - dark, green/purple accents
            biomes[2] = new Biome
            {
                biomeType = BiomeType.AbandonedShip,
                rooms = GenerateAbandonedShipRooms(),
                ambientColor = new Color(0.1f, 0.15f, 0.1f),
                accentColor = new Color(0.3f, 0.8f, 0.4f),
                difficultyWeight = 3
            };
        }
        
        private RoomTemplate[] GenerateSpaceStationRooms()
        {
            return new RoomTemplate[]
            {
                CreateRoom("StationCorridor", 2, false, false, false),
                CreateRoom("StationControl", 1, false, true, false),
                CreateRoom("StationQuarters", 2, false, false, false),
                CreateRoom("StationAirlock", 1, true, false, false),
                CreateRoom("StationCaused", 2, false, false, false),
            };
        }
        
        private RoomTemplate[] GenerateColonyRooms()
        {
            return new RoomTemplate[]
            {
                CreateRoom("ColonyTunnel", 2, false, false, false),
                CreateRoom("ColonyBarracks", 2, false, false, false),
                CreateRoom("ColonyStorage", 1, false, false, true),
                CreateRoom("ColonyWorkshop", 1, false, true, false),
                CreateRoom("ColonyMessHall", 2, false, false, false),
            };
        }
        
        private RoomTemplate[] GenerateAbandonedShipRooms()
        {
            return new RoomTemplate[]
            {
                CreateRoom("ShipCorridor", 1, false, false, false),
                CreateRoom("ShipCargo", 1, false, false, true),
                CreateRoom("ShipBridge", 1, false, true, false),
                CreateRoom("ShipEngine", 1, false, false, false),
                CreateRoom("ShipMedbay", 1, false, false, false),
            };
        }
        
        private RoomTemplate CreateRoom(string id, int doorCount, bool hasStart, bool hasBoss, bool hasChests)
        {
            var doors = new DoorConnection[doorCount];
            
            // Create doors on random sides
            var directions = new DoorDirection[] {
                DoorDirection.North, DoorDirection.South, DoorDirection.East, DoorDirection.West
            };
            
            // Shuffle directions for variety
            for (int i = 0; i < doorCount; i++)
            {
                int dirIndex = i % 4;
                doors[i] = new DoorConnection
                {
                    direction = directions[dirIndex],
                    isOpen = true,
                    requiresKey = false,
                    requiredItemId = null,
                    position = Vector2.zero
                };
            }
            
            return new RoomTemplate
            {
                roomId = id,
                prefab = null,
                doors = doors,
                validNextBiomes = new BiomeType[] { BiomeType.SpaceStation, BiomeType.Colony, BiomeType.AbandonedShip },
                minEnemies = 1,
                maxEnemies = 3,
                hasChests = hasChests,
                isStartRoom = hasStart,
                isBossRoom = hasBoss,
                isExitRoom = false
            };
        }
        
        /// <summary>
        /// Defines a biome with distinct visual and connection properties.
        /// </summary>
        [System.Serializable]
        public class Biome
        {
            [SerializeField]
            private BiomeType biomeType;
            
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
            
            public BiomeType BiomeType => biomeType;
            public string Name => biomeType.GetDisplayName();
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
            private BiomeType[] validNextBiomes; // Biome types that can follow this room
            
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
            public BiomeType[] ValidNextBiomes => validNextBiomes;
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