using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using SciFiRogueLite.Achievements;
using SciFiRogueLite.Secrets;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Handles meta saves (permanent upgrades) and checkpoint saves (mid-run resume).
    /// Uses JSON format for human-readable debugging.
    /// Save path: Application.persistentDataPath/
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

    [Header("Save Paths")]
    public string metaSaveFile = "save_meta.json";
    public string checkpointSaveFile = "save_checkpoint.json";
    public string unlockSaveFile = "unlocks.json"; // Per T-02-07: Discovery unlock persistence

    [Header("Settings")]
    public bool autoSaveOnCheckpoint = true;
    public int maxCheckpoints = 3; // Keep last N checkpoints

    private string SavePath => Application.persistentDataPath;

    // Per T-02-07: Unlock system integration
    private UnlockManager unlockManager;
    private float lastUnlockSaveTime;
    private const float SAVE_DEBOUNCE = 2f; // Per T-02-07-03: Max 1 save per 2 seconds

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Per T-02-07: Auto-load unlock data on start
        LoadUnlockData();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveUnlockData();
        }
    }

    private void OnApplicationQuit()
    {
        SaveUnlockData();
    }

        #region Meta Save (Permanent)

        /// <summary>
        /// Save meta progression (skill tree, total scrap, run count).
        /// </summary>
        public void SaveMeta()
        {
            var metaData = new MetaSaveData
            {
                totalRuns = ProgressionManager.Instance.totalRuns,
                totalScrap = ProgressionManager.Instance.totalScrap,
                lastPlayed = System.DateTime.Now,
                skillTree = ProgressionManager.Instance.skillTree
            };

            string json = JsonUtility.ToJson(metaData, true);
            string path = Path.Combine(SavePath, metaSaveFile);
            
            try
            {
                File.WriteAllText(path, json);
                Debug.Log($"[SaveManager] Meta saved to {path}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to save meta: {e.Message}");
            }
        }

        /// <summary>
        /// Load meta progression on game start.
        /// </summary>
        public void LoadMeta()
        {
            string path = Path.Combine(SavePath, metaSaveFile);
            
            if (!File.Exists(path))
            {
                Debug.Log("[SaveManager] No meta save found, starting fresh");
                InitializeNewGame();
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                var metaData = JsonUtility.FromJson<MetaSaveData>(json);
                
                ProgressionManager.Instance.totalRuns = metaData.totalRuns;
                ProgressionManager.Instance.totalScrap = metaData.totalScrap;
                // Skill tree will be assigned in editor or at runtime
                
                Debug.Log($"[SaveManager] Meta loaded: {metaData.totalRuns} runs, {metaData.totalScrap} scrap");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to load meta: {e.Message}");
                InitializeNewGame();
            }
        }

        /// <summary>
        /// Initialize fresh game state.
        /// </summary>
        private void InitializeNewGame()
        {
            ProgressionManager.Instance.totalRuns = 0;
            ProgressionManager.Instance.totalScrap = 0;
            if (ProgressionManager.Instance.skillTree != null)
            {
                ProgressionManager.Instance.skillTree.ResetTree();
            }
        }

        #endregion

        #region Checkpoint Save (Mid-Run)

        /// <summary>
        /// Save checkpoint for mid-run resume.
        /// </summary>
        public void SaveCheckpoint(RunProgression runData)
        {
            // Add current player state
            var player = Object.FindAnyObjectByType<PlayerController>(); // Will be implemented in Combat
            if (player != null)
            {
                runData.playerPosition = player.transform.position;
                // runData.currentWeaponIndex = player.currentWeaponIndex;
            }

            string json = JsonUtility.ToJson(runData, true);
            string path = Path.Combine(SavePath, checkpointSaveFile);
            
            try
            {
                File.WriteAllText(path, json);
                Debug.Log($"[SaveManager] Checkpoint saved at room {runData.roomIndex}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to save checkpoint: {e.Message}");
            }
        }

        /// <summary>
        /// Load checkpoint and return run data, or null if no checkpoint.
        /// </summary>
        public RunProgression LoadCheckpoint()
        {
            string path = Path.Combine(SavePath, checkpointSaveFile);
            
            if (!File.Exists(path))
            {
                Debug.Log("[SaveManager] No checkpoint found");
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                var checkpoint = JsonUtility.FromJson<RunProgression>(json);
                Debug.Log($"[SaveManager] Checkpoint loaded: Zone {checkpoint.zoneIndex}, Room {checkpoint.roomIndex}");
                return checkpoint;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to load checkpoint: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// Check if checkpoint exists.
        /// </summary>
        public bool HasCheckpoint()
        {
            string path = Path.Combine(SavePath, checkpointSaveFile);
            return File.Exists(path);
        }

        /// <summary>
        /// Delete checkpoint after successful run completion.
        /// </summary>
        public void ClearCheckpoint()
        {
            string path = Path.Combine(SavePath, checkpointSaveFile);
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log("[SaveManager] Checkpoint cleared");
            }
        }

        #endregion

        #region Achievement Save

        public AchievementSaveData achievementData = new AchievementSaveData();

        /// <summary>
        /// Save achievement progress.
        /// </summary>
        public void SaveAchievementData(AchievementSaveData data)
        {
            achievementData = data;
            string json = JsonUtility.ToJson(data, true);
            string path = Path.Combine(SavePath, "save_achievements.json");

            try
            {
                File.WriteAllText(path, json);
                Debug.Log($"[SaveManager] Achievement data saved");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to save achievements: {e.Message}");
            }
        }

        /// <summary>
        /// Load achievement progress.
        /// </summary>
        public AchievementSaveData LoadAchievementData()
        {
            string path = Path.Combine(SavePath, "save_achievements.json");

            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<AchievementSaveData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to load achievements: {e.Message}");
                return null;
            }
        }

        #endregion

    #region Secret Save

    public SecretSaveData secretData = new SecretSaveData();

    /// <summary>
    /// Save secret discovery progress.
    /// </summary>
    public void SaveSecretData(SecretSaveData data)
    {
        secretData = data;
        string json = JsonUtility.ToJson(data, true);
        string path = Path.Combine(SavePath, "save_secrets.json");

        try
        {
            File.WriteAllText(path, json);
            Debug.Log($"[SaveManager] Secret data saved");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to save secrets: {e.Message}");
        }
    }

    /// /// <summary>
    /// Load secret discovery progress.
    /// </summary>
    public SecretSaveData LoadSecretData()
    {
        string path = Path.Combine(SavePath, "save_secrets.json");

        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SecretSaveData>(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to load secrets: {e.Message}");
            return null;
        }
    }

    #endregion

    #region Unlock Save (T-02-07: Discovery Unlocks)

    /// <summary>
    /// Get reference to UnlockManager (lazy initialization).
    /// </summary>
    public UnlockManager GetUnlockManager()
    {
        if (unlockManager == null)
        {
            unlockManager = UnlockManager.Instance;
        }
        return unlockManager;
    }

    /// <summary>
    /// Save unlock data to file.
    /// Per T-02-07-03: Debounce saves to prevent rapid writes.
    /// </summary>
    public void SaveUnlockData()
    {
        // Debounce check
        if (Time.unscaledTime - lastUnlockSaveTime < SAVE_DEBOUNCE)
        {
            Debug.Log("[SaveManager] Save debounced (too soon)");
            return;
        }

        if (GetUnlockManager() == null)
        {
            Debug.LogWarning("[SaveManager] No UnlockManager to save");
            return;
        }

        UnlockData data = unlockManager.GetUnlockData();
        if (data == null)
        {
            Debug.LogWarning("[SaveManager] No unlock data to save");
            return;
        }

        string json = JsonUtility.ToJson(data, true);
        string path = Path.Combine(SavePath, unlockSaveFile);

        try
        {
            // Per T-02-07-01: Validate structure before writing
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("[SaveManager] Invalid unlock data (empty JSON)");
                return;
            }

            File.WriteAllText(path, json);
            lastUnlockSaveTime = Time.unscaledTime;
            Debug.Log($"[SaveManager] Unlock data saved to {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to save unlocks: {e.Message}");
        }
    }

    /// <summary>
    /// Load unlock data from file.
    /// Per T-02-07-01: Validate JSON structure before loading.
    /// Per T-02-07-02: Check if item IDs exist in database before adding.
    /// </summary>
    public UnlockData LoadUnlockData()
    {
        string path = Path.Combine(SavePath, unlockSaveFile);

        if (!File.Exists(path))
        {
            Debug.Log("[SaveManager] No unlock save found, starting fresh");
            return new UnlockData();
        }

        try
        {
            string json = File.ReadAllText(path);

            // Per T-02-07-01: Validate JSON structure
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning("[SaveManager] Empty unlock file, creating new");
                return new UnlockData();
            }

            UnlockData data = JsonUtility.FromJson<UnlockData>(json);

            // Per T-02-07-01: Validate structure
            if (data == null)
            {
                Debug.LogWarning("[SaveManager] Malformed unlock JSON, creating new");
                return new UnlockData();
            }

            // Per T-02-07-02: Validate item IDs exist (integration with UnlockManager)
            if (GetUnlockManager() != null)
            {
                unlockManager.InitializeWithData(data);
            }

            Debug.Log($"[SaveManager] Unlock data loaded: {data.unlockedWeapons.Count} weapons, {data.unlockedItems.Count} items");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to load unlocks: {e.Message}");
            return new UnlockData();
        }
    }

    /// <summary>
    /// Force save unlock data (bypass debounce).
    /// </summary>
    public void ForceSaveUnlockData()
    {
        lastUnlockSaveTime = 0f; // Reset debounce
        SaveUnlockData();
    }

    #endregion

    #region Legend Character Save (Phase 5)

    private Dictionary<string, LegendSaveData> legendStates = new Dictionary<string, LegendSaveData>();
    private string legendSaveFile = "save_legends.json";

    /// <summary>
    /// Save a legend character's state to persistent storage.
    /// </summary>
    public void SaveLegendState(string legendId, LegendSaveData state)
    {
        if (string.IsNullOrEmpty(legendId) || state == null) return;

        legendStates[legendId] = state;
        SaveAllLegendStates();
    }

    /// <summary>
    /// Load a legend character's state from persistent storage.
    /// Returns null if no saved state exists.
    /// </summary>
    public LegendSaveData LoadLegendState(string legendId)
    {
        // Load from disk if not cached
        if (legendStates.Count == 0)
        {
            LoadAllLegendStates();
        }

        if (legendStates.TryGetValue(legendId, out LegendSaveData state))
        {
            return state;
        }

        return null;
    }

    /// <summary>
    /// Save all legend states to disk.
    /// </summary>
    private void SaveAllLegendStates()
    {
        var container = new LegendSaveContainer { Legends = new List<LegendSaveData>(legendStates.Values) };
        string json = JsonUtility.ToJson(container, true);
        string path = Path.Combine(SavePath, legendSaveFile);

        try
        {
            File.WriteAllText(path, json);
            Debug.Log($"[SaveManager] Saved {legendStates.Count} legend states");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to save legend states: {e.Message}");
        }
    }

    /// <summary>
    /// Load all legend states from disk.
    /// </summary>
    private void LoadAllLegendStates()
    {
        string path = Path.Combine(SavePath, legendSaveFile);

        if (!File.Exists(path))
        {
            Debug.Log("[SaveManager] No legend save found");
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            var container = JsonUtility.FromJson<LegendSaveContainer>(json);

            legendStates.Clear();
            if (container?.Legends != null)
            {
                foreach (var legend in container.Legends)
                {
                    legendStates[legend.LegendId] = legend;
                }
            }

            Debug.Log($"[SaveManager] Loaded {legendStates.Count} legend states");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveManager] Failed to load legend states: {e.Message}");
        }
    }

    /// <summary>
    /// Clear a specific legend's state.
    /// </summary>
    public void ClearLegendState(string legendId)
    {
        if (legendStates.Remove(legendId))
        {
            SaveAllLegendStates();
        }
    }

    #endregion

    #region System

        /// <summary>
        /// Delete all saves (new game).
        /// </summary>
        public void DeleteAllSaves()
        {
            string metaPath = Path.Combine(SavePath, metaSaveFile);
            string checkpointPath = Path.Combine(SavePath, checkpointSaveFile);
            
            if (File.Exists(metaPath)) File.Delete(metaPath);
            if (File.Exists(checkpointPath)) File.Delete(checkpointPath);
            
            InitializeNewGame();
            Debug.Log("[SaveManager] All saves deleted");
        }

        #endregion
    }

/// <summary>
/// Serializable meta save data.
/// </summary>
[System.Serializable]
public class MetaSaveData
{
    public int totalRuns;
    public int totalScrap;
    public System.DateTime lastPlayed;
    public SkillTreeData skillTree;
}

/// <summary>
/// Container for legend character save data.
/// </summary>
[System.Serializable]
public class LegendSaveContainer
{
    public List<LegendSaveData> Legends = new List<LegendSaveData>();
}

/// <summary>
/// Serializable legend character state.
/// Cross-run persistence for NPC memory and attitude.
/// </summary>
[System.Serializable]
public class LegendSaveData
{
    public string LegendId;
    public int CurrentAttitude;
    public List<LegendMemoryEntry> Memories = new List<LegendMemoryEntry>();
    public List<string> KnownFactsList = new List<string>();
    public int EncounterCount;
}

/// <summary>
/// Single memory entry for a legend character.
/// </summary>
[System.Serializable]
public class LegendMemoryEntry
{
    public string EventId;
    public long Timestamp;
    public int AttitudeChange;
    public string Description;
}
}
