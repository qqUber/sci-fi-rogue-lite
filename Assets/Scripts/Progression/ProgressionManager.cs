using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Tracks meta-progression (between runs) and current run progress.
    /// Persists across game sessions via SaveManager.
    /// </summary>
    public class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance { get; private set; }

        [Header("Meta Progress")]
        public int totalRuns;
        public int totalScrap;
        
        [Header("Current Run")]
        public RunProgression currentRun;

        [Header("Skill Tree")]
        public SkillTreeData skillTree;
        
        [Header("Player Stats")]
        public PlayerStats playerStats;

    [Header("Run State")]
    public int currentZone;
    public int currentRoom;
    public bool isCheckpointLoaded;

        public event System.Action<bool, bool, float, bool> OnRunComplete;
        public event System.Action<int> OnZoneChanged;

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

        private void Start()
        {
            // Wait for SaveManager to be ready, then load meta data
            StartCoroutine(InitializeAfterSaveManager());
        }

        private System.Collections.IEnumerator InitializeAfterSaveManager()
        {
            // Wait for next frame to ensure SaveManager Awake has run
            yield return null;
            
            // Load meta data on game start
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.LoadMeta();
            }
        }

        /// <summary>
        /// Initialize a new run from the hub.
        /// </summary>
        public void StartNewRun()
        {
            totalRuns++;
            currentRun = new RunProgression
            {
                runNumber = totalRuns,
                zoneIndex = 1,
                roomIndex = 0,
                currentHealth = 100f,
                maxHealth = 100f,
                scrapCollected = 0,
                enemiesKilled = 0,
                startTime = System.DateTime.Now
            };
            currentZone = 1;
            currentRoom = 0;
            isCheckpointLoaded = false;
        }

        /// <summary>
        /// Resume from a checkpoint.
        /// </summary>
        public void ResumeFromCheckpoint(RunProgression checkpointData)
        {
            currentRun = checkpointData;
            currentZone = checkpointData.zoneIndex;
            currentRoom = checkpointData.roomIndex;
            isCheckpointLoaded = true;
        }

        /// <summary>
        /// Complete current room and advance.
        /// </summary>
        public void CompleteRoom(int scrapGained, int enemiesGained)
        {
            if (currentRun != null)
            {
                currentRun.scrapCollected += scrapGained;
                currentRun.enemiesKilled += enemiesGained;
                currentRun.roomIndex++;
            }
            currentRoom++;
        }

        /// <summary>
        /// Advance to next zone (e.g., after zone 3, 6, 9).
        /// </summary>
        public void AdvanceZone()
        {
            currentZone++;
            currentRoom = 0;
            if (currentRun != null)
            {
                currentRun.zoneIndex = currentZone;
            }
        }

        /// <summary>
        /// Called on player death mid-run - triggers checkpoint save.
        /// </summary>
        public void OnPlayerDeath()
        {
            if (currentRun != null && currentRoom > 0)
            {
                SaveManager.Instance?.SaveCheckpoint(currentRun);
            }
        }

    /// <summary>
    /// Called on run completion (victory or defeat in hub).
    /// </summary>
    public void CompleteRun(bool isVictory)
    {
        if (currentRun != null)
        {
            currentRun.endTime = System.DateTime.Now;
            currentRun.duration = (currentRun.endTime - currentRun.startTime).TotalSeconds;
            currentRun.isVictory = isVictory;

            // Add run scrap to total
            totalScrap += currentRun.scrapCollected;

            // Fire event: victory, tookDamage, duration, usedUpgrades
            OnRunComplete?.Invoke(isVictory, false, (float)currentRun.duration, false);
        }

        // Save meta progress
        SaveManager.Instance?.SaveMeta();
    }
}

    /// <summary>
    /// Serializable run progression data for checkpoint saves.
    /// </summary>
    [System.Serializable]
    public class RunProgression
    {
        public int runNumber;
        public int zoneIndex;
        public int roomIndex;
        public float currentHealth;
        public float maxHealth;
        public int scrapCollected;
        public int enemiesKilled;
        public System.DateTime startTime;
        public System.DateTime endTime;
        public double duration;
        public bool isVictory;

        // Player state for checkpoint restoration
        public Vector3 playerPosition;
        public int currentWeaponIndex;
        public List<string> unlockedSkillNodeIds;
    }
}