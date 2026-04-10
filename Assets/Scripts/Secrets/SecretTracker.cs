using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Secrets
{
    /// <summary>
    /// Secret tracking system - tracks discovery without revealing content.
    /// </summary>
    public class SecretTracker : MonoBehaviour
    {
        public static SecretTracker Instance { get; private set; }

        [Header("Settings")]
        public int totalSecrets = 5;

    private HashSet<string> discoveredSecrets = new HashSet<string>();
    private Dictionary<string, SecretData> secretMap;

    // Hidden room tracking (SECR-01)
    private Dictionary<string, Vector3> hiddenRoomPositions = new Dictionary<string, Vector3>();
    private List<string> hiddenRoomIds = new List<string>();

    public event System.Action<string> OnSecretDiscovered;
    public event System.Action<int, int> OnSecretProgressChanged;
    public event System.Action<string> OnHiddenRoomDiscovered;

        #region Initialization

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Initialize secret definitions
            InitializeSecrets();

            // Load saved state
            LoadSecretState();
        }

        private void InitializeSecrets()
        {
            secretMap = new Dictionary<string, SecretData>();

            // 5 initial secrets - names are hidden until discovered
            var secrets = SecretDefinitions.GetAllSecrets();
            foreach (var secret in secrets)
            {
                secretMap[secret.id] = secret;
            }
        }

        #endregion

        #region Discovery

        /// <summary>
        /// Discover a secret by ID.
        /// </summary>
        public void DiscoverSecret(string secretId)
        {
            if (discoveredSecrets.Contains(secretId))
            {
                return;
            }

            if (!secretMap.ContainsKey(secretId))
            {
                Debug.LogWarning($"[SecretTracker] Unknown secret ID: {secretId}");
                return;
            }

            discoveredSecrets.Add(secretId);
            var secret = secretMap[secretId];

            Debug.Log($"[SecretTracker] Secret discovered: {secretId}");
            OnSecretDiscovered?.Invoke(secretId);
            OnSecretProgressChanged?.Invoke(discoveredSecrets.Count, secretMap.Count);

            // Save state
            SaveSecretState();

            // Trigger achievement check
            var achievementSystem = Object.FindAnyObjectByType<Achievements.AchievementSystem>();
            if (achievementSystem != null)
            {
                // Achievement system will check if all secrets discovered
            }
        }

        /// <summary>
        /// Check if a secret has been discovered.
        /// </summary>
        public bool IsSecretDiscovered(string secretId)
        {
            return discoveredSecrets.Contains(secretId);
        }

        /// <summary>
        /// Get secret data (only reveals if discovered).
        /// </summary>
        public SecretData GetSecret(string secretId)
        {
            if (!discoveredSecrets.Contains(secretId))
            {
                // Return hidden data - name and description are masked
                return new SecretData
                {
                    id = secretId,
                    name = "???",
                    description = "This secret has not been discovered yet.",
                    hint = secretMap.ContainsKey(secretId) ? secretMap[secretId].hint : "Explore the world to find secrets.",
                    discoveryTrigger = secretMap.ContainsKey(secretId) ? secretMap[secretId].discoveryTrigger : ""
                };
            }

            return secretMap[secretId];
        }

        /// <summary>
        /// Get all discovered secrets.
        /// </summary>
        public List<SecretData> GetDiscoveredSecrets()
        {
            var list = new List<SecretData>();
            foreach (var secretId in discoveredSecrets)
            {
                if (secretMap.ContainsKey(secretId))
                {
                    list.Add(secretMap[secretId]);
                }
            }
            return list;
        }

        /// <summary>
        /// Get progress (discovered / total).
        /// </summary>
        public (int discovered, int total) GetProgress()
        {
            return (discoveredSecrets.Count, secretMap.Count);
        }

        /// <summary>
        /// Check if all secrets are discovered.
        /// </summary>
        public bool GetAllSecretsDiscovered()
        {
            return discoveredSecrets.Count >= secretMap.Count;
        }

        /// <summary>
        /// Get a hint for undiscovered secrets (partial progress).
        /// </summary>
        public string GetHintForSecret(string secretId)
        {
            if (discoveredSecrets.Contains(secretId))
            {
                return secretMap[secretId].hint;
            }

            if (secretMap.ContainsKey(secretId))
            {
                return $"Secret #{secretId}: Something hidden in {secretMap[secretId].hint}...";
            }

            return "Keep exploring...";
        }

        #endregion

        #region Triggers

        /// <summary>
        /// Called by game events when secret trigger conditions are met.
        /// </summary>
        public void CheckSecretTrigger(string triggerType, object context = null)
        {
            foreach (var kvp in secretMap)
            {
                if (discoveredSecrets.Contains(kvp.Key))
                {
                    continue;
                }

                if (kvp.Value.discoveryTrigger == triggerType)
                {
                    // Additional condition check based on context
                    bool shouldDiscover = true;

                    switch (triggerType)
                    {
                        case "VISIT_ALL_BIOMES":
                            // context should be list of visited biomes
                            break;
                        case "DEFEAT_ENEMY_TYPE":
                            // context should be enemy type
                            break;
                        case "USE_ITEM":
                            // context should be item ID
                            break;
                        case "ENTER_LOCATION":
                            // context should be location ID
                            break;
                        default:
                            break;
                    }

                    if (shouldDiscover)
                    {
                        DiscoverSecret(kvp.Key);
                    }
                }
            }
        }

    #endregion

    #region Hidden Room Tracking (SECR-01)

    /// <summary>
    /// Register a hidden room location. Called by SecretRoomPlacer during level generation.
    /// Per T-06-05-02: Validate hidden room positions are within level bounds.
    /// </summary>
    public void RegisterHiddenRoom(string secretId, Vector3 position)
    {
        // T-06-05-02 mitigation: Validate position is within reasonable bounds
        float levelRadius = 100f;
        if (position.magnitude > levelRadius)
        {
            Debug.LogWarning($"[SecretTracker] Hidden room {secretId} at {position} exceeds level bounds - skipping registration");
            return;
        }

        if (hiddenRoomPositions.ContainsKey(secretId))
        {
            Debug.LogWarning($"[SecretTracker] Hidden room {secretId} already registered");
            return;
        }

        hiddenRoomPositions[secretId] = position;
        hiddenRoomIds.Add(secretId);

        // Add to secret map as dynamic secret
        var hiddenRoomSecret = new SecretData
        {
            id = secretId,
            name = $"Hidden Room #{hiddenRoomIds.Count}",
            description = "A secret chamber with valuable treasures.",
            hint = "Look for suspicious walls or barriers",
            discoveryTrigger = "ENTER_HIDDEN_ROOM",
            iconName = "hidden_room"
        };

        secretMap[secretId] = hiddenRoomSecret;
        totalSecrets = secretMap.Count;

        Debug.Log($"[SecretTracker] Registered hidden room: {secretId} at {position}");
    }

    /// <summary>
    /// Check if player is near any hidden rooms. Called by PlayerController during movement.
    /// </summary>
    public void CheckPlayerProximityToHiddenRooms(Vector3 playerPos)
    {
        float discoveryRadius = 3f; // Proximity detection range

        foreach (var kvp in hiddenRoomPositions)
        {
            if (discoveredSecrets.Contains(kvp.Key))
            {
                continue; // Already discovered
            }

            float distance = Vector3.Distance(playerPos, kvp.Value);
            if (distance <= discoveryRadius)
            {
                // Player has entered hidden room trigger zone
                DiscoverSecret(kvp.Key);
                OnHiddenRoomDiscovered?.Invoke(kvp.Key);
            }
        }
    }

    /// <summary>
    /// Get all hidden room positions for minimap display.
    /// </summary>
    public Dictionary<string, Vector3> GetHiddenRoomPositions()
    {
        return new Dictionary<string, Vector3>(hiddenRoomPositions);
    }

    /// <summary>
    /// Get hidden room IDs for current level.
    /// </summary>
    public List<string> GetHiddenRoomIds()
    {
        return new List<string>(hiddenRoomIds);
    }

    /// <summary>
    /// Check if a secret ID corresponds to a hidden room.
    /// </summary>
    public bool IsHiddenRoom(string secretId)
    {
        return hiddenRoomPositions.ContainsKey(secretId);
    }

    /// <summary>
    /// Clear hidden room data (called on level reset).
    /// </summary>
    public void ClearHiddenRooms()
    {
        hiddenRoomPositions.Clear();
        hiddenRoomIds.Clear();
    }

    #endregion

    #region Persistence

        private void LoadSecretState()
        {
            var saveManager = Object.FindAnyObjectByType<Progression.SaveManager>();
            if (saveManager == null)
            {
                return;
            }

            var saveData = saveManager.LoadSecretData();
            if (saveData != null)
            {
                discoveredSecrets = new HashSet<string>(saveData.discoveredSecrets);
                Debug.Log($"[SecretTracker] Loaded {discoveredSecrets.Count} discovered secrets");
            }
        }

        private void SaveSecretState()
        {
            var saveManager = Object.FindAnyObjectByType<Progression.SaveManager>();
            if (saveManager == null)
            {
                return;
            }

            var saveData = new SecretSaveData
            {
                discoveredSecrets = new List<string>(discoveredSecrets)
            };

            saveManager.SaveSecretData(saveData);
        }

        #endregion
    }

    #region Supporting Types

    [System.Serializable]
    public class SecretData
    {
        public string id;
        public string name;
        public string description;
        public string hint;
        public string discoveryTrigger;
        public string iconName;
    }

    [System.Serializable]
    public class SecretSaveData
    {
        public List<string> discoveredSecrets = new List<string>();
    }

    /// <summary>
    /// Static definitions for all secrets.
    /// </summary>
    public static class SecretDefinitions
    {
        public static List<SecretData> GetAllSecrets()
        {
            return new List<SecretData>
            {
                new SecretData
                {
                    id = "SECRET_BIOME",
                    name = "The Hidden Biome",
                    description = "You discovered the forbidden zone that exists between dimensions.",
                    hint = "Visit all biome types",
                    discoveryTrigger = "VISIT_ALL_BIOMES",
                    iconName = "secret_biome"
                },
                new SecretData
                {
                    id = "SECRET_ENEMY",
                    name = "Shadow Entity",
                    description = "An ancient being that exists only in the spaces between thoughts.",
                    hint = "Defeat a special enemy type",
                    discoveryTrigger = "DEFEAT_ENEMY_TYPE",
                    iconName = "secret_enemy"
                },
                new SecretData
                {
                    id = "SECRET_ITEM",
                    name = "Reality Anchor",
                    description = "A device that can stabilize local spacetime - use it wisely.",
                    hint = "Use a specific crafting combination",
                    discoveryTrigger = "USE_ITEM",
                    iconName = "secret_item"
                },
                new SecretData
                {
                    id = "SECRET_LOCATION",
                    name = "The Void Room",
                    description = "A place where the rules of the game no longer apply.",
                    hint = "Find the hidden room in level generation",
                    discoveryTrigger = "ENTER_LOCATION",
                    iconName = "secret_location"
                },
                new SecretData
                {
                    id = "SECRET_COMBO",
                    name = "Quantum Key",
                    description = "A key that exists in superposition - it opens all doors and none.",
                    hint = "Discover a specific upgrade combination",
                    discoveryTrigger = "UPGRADE_COMBO",
                    iconName = "secret_combo"
                }
            };
        }
    }

    #endregion
}
