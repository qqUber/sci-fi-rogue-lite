using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using SciFiRogueLite.Achievements;
using SciFiRogueLite.Secrets;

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

        [Header("Settings")]
        public bool autoSaveOnCheckpoint = true;
        public int maxCheckpoints = 3; // Keep last N checkpoints

        private string SavePath => Application.persistentDataPath;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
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
            var player = FindObjectOfType<PlayerController>(); // Will be implemented in Combat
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

        ///         /// <summary>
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
}