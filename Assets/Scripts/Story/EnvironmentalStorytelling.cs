using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.WorldGen;
using SciFiRogueLite.Campaign;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Post generation pass for adding environmental storytelling elements.
    /// Places lore props, audio logs, and environmental clues based on tile metadata.
    /// Performance budget: <1ms per level generation pass.
    /// </summary>
    public class EnvironmentalStorytelling : MonoBehaviour
    {
        public static EnvironmentalStorytelling Instance { get; private set; }

        /// <summary>
        /// Fired when environmental storytelling pass completes.
        /// </summary>
        public event System.Action<int> OnStorytellingPassComplete;

        [System.Serializable]
        public class LoreProp
        {
            public string PropId;
            public GameObject Prefab;
            [Tooltip("All required tags must be present on tile for placement")]
            public List<string> RequiredTileTags = new List<string>();
            [Range(0f, 1f)] public float PlacementChance = 0.3f;
            public int MaxPerLevel = 3;
            [TextArea(1, 3)] public string LoreDescription;
        }

        [System.Serializable]
        public class AudioLogEntry
        {
            public string LogId;
            public AudioClip AudioClip;
            [TextArea(2, 4)] public string TranscriptText;
            [Tooltip("Story flags required for this audio log to be available")]
            public List<string> RequiredFlags = new List<string>();
            [Tooltip("Story flags granted when audio log is discovered")]
            public List<string> GrantedFlags = new List<string>();
            public float Duration = 30f;
        }

        [Header("Lore Content")]
        public List<LoreProp> LoreProps = new List<LoreProp>();
        public List<AudioLogEntry> AudioLogs = new List<AudioLogEntry>();

        [Header("Audio Log Prefab")]
        [Tooltip("Prefab for audio log collectible")]
        public GameObject audioLogPrefab;

        [Header("Settings")]
        [Tooltip("Maximum audio logs per level")]
        public int maxAudioLogsPerLevel = 2;
        [Tooltip("Enable performance logging")]
        public bool enablePerformanceLogging = true;

        private Dictionary<string, int> _placedCount = new Dictionary<string, int>();
        private Dictionary<string, AudioLogCollectible> _placedAudioLogs = new Dictionary<string, AudioLogCollectible>();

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

        /// <summary>
        /// Run post generation pass on completed level.
        /// Called by level generation system after tiles are placed.
        /// </summary>
        public void RunPlacementPass(WFCLevel level)
        {
            if (level == null)
            {
                Debug.LogWarning("[EnvironmentalStorytelling] Cannot run pass on null level");
                return;
            }

            System.Diagnostics.Stopwatch sw = null;
            if (enablePerformanceLogging)
            {
                sw = System.Diagnostics.Stopwatch.StartNew();
            }

            _placedCount.Clear();

            int totalPropsPlaced = 0;
            int totalAudioLogsPlaced = 0;

            // Place lore props
            foreach (var tile in level.PlacedTiles)
            {
                if (tile.Metadata == null) continue;
                if (!tile.Metadata.allowsPropPlacement) continue;

                foreach (var prop in LoreProps)
                {
                    // Check placement limits
                    if (_placedCount.TryGetValue(prop.PropId, out int placed) && placed >= prop.MaxPerLevel)
                        continue;

                    // Check required tags
                    if (!tile.Metadata.HasAllLoreTags(prop.RequiredTileTags))
                        continue;

                    // Roll placement chance
                    if (Random.value > prop.PlacementChance)
                        continue;

                    PlaceProp(prop, tile);
                    totalPropsPlaced++;

                    if (!_placedCount.ContainsKey(prop.PropId))
                        _placedCount[prop.PropId] = 0;
                    _placedCount[prop.PropId]++;
                }
            }

            // Place audio logs
            totalAudioLogsPlaced = PlaceAudioLogs(level);

            if (enablePerformanceLogging && sw != null)
            {
                sw.Stop();
                Debug.Log($"[EnvironmentalStorytelling] Placement pass completed in {sw.ElapsedMilliseconds}ms " +
                         $"(Props: {totalPropsPlaced}, AudioLogs: {totalAudioLogsPlaced})");
            }

            // Fire completion event
            OnStorytellingPassComplete?.Invoke(level.LevelNumber);
        }

        /// <summary>
        /// Run placement pass for a level number (looks up from current scene).
        /// </summary>
        public void RunPlacementPassForLevel(int levelNumber)
        {
            // Create a simple level representation from scene objects
            var level = CreateLevelFromScene(levelNumber);
            if (level != null)
            {
                RunPlacementPass(level);
            }
        }

        private WFCLevel CreateLevelFromScene(int levelNumber)
        {
            var level = new WFCLevel(levelNumber, UnityEngine.Random.Range(0, int.MaxValue));

            // Find all tile objects in scene (tagged or by component)
            var tileObjects = GameObject.FindGameObjectsWithTag("EnvironmentTile");

            foreach (var tileObj in tileObjects)
            {
                var metadata = GetTileMetadataForObject(tileObj);
                var tile = new WFCTile(
                    tileObj.name,
                    tileObj.transform.position,
                    metadata,
                    tileObj.transform
                );
                level.AddTile(tile);
            }

            return level;
        }

        private WFCTileMetadata GetTileMetadataForObject(GameObject obj)
        {
            // In a full implementation, this would look up metadata from a registry
            // For now, create basic metadata based on tags or name
            var metadata = ScriptableObject.CreateInstance<WFCTileMetadata>();
            metadata.tileId = obj.name;
            metadata.displayName = obj.name;

            // Check for common lore tags based on object name or tags
            if (obj.name.ToLower().Contains("corridor"))
            {
                metadata.LoreTags.Add("corridor");
                metadata.allowsPropPlacement = true;
            }
            if (obj.name.ToLower().Contains("room"))
            {
                metadata.LoreTags.Add("room");
                metadata.allowsPropPlacement = true;
                metadata.allowsAudioLogs = true;
            }
            if (obj.name.ToLower().Contains("junction"))
            {
                metadata.LoreTags.Add("junction");
                metadata.allowsPropPlacement = true;
            }

            // Check for explicit lore tag
            if (obj.CompareTag("AudioLogSpawn"))
            {
                metadata.allowsAudioLogs = true;
                metadata.LoreTags.Add("audiolog_spawn");
            }

            return metadata;
        }

        private void PlaceProp(LoreProp prop, WFCTile tile)
        {
            if (prop.Prefab == null)
            {
                Debug.LogWarning($"[EnvironmentalStorytelling] No prefab for prop: {prop.PropId}");
                return;
            }

            var position = tile.WorldPosition + new Vector3(0, 0.1f, 0);
            var rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);

            var instance = Instantiate(prop.Prefab, position, rotation);

            if (tile.Transform != null)
            {
                instance.transform.SetParent(tile.Transform);
            }

            // Add lore component if needed
            var loreComponent = instance.GetComponent<LorePropComponent>();
            if (loreComponent == null)
            {
                loreComponent = instance.AddComponent<LorePropComponent>();
            }
            loreComponent.Initialize(prop.PropId, prop.LoreDescription);
        }

        private int PlaceAudioLogs(WFCLevel level)
        {
            if (audioLogPrefab == null)
            {
                Debug.LogWarning("[EnvironmentalStorytelling] No audio log prefab assigned");
                return 0;
            }

            // Get available audio logs based on story flags
            var availableLogs = new List<AudioLogEntry>();
            foreach (var log in AudioLogs)
            {
                bool requirementsMet = true;
                foreach (var flag in log.RequiredFlags)
                {
                    if (!StoryFlags.Instance.HasFlag(flag))
                    {
                        requirementsMet = false;
                        break;
                    }
                }

                if (requirementsMet)
                {
                    availableLogs.Add(log);
                }
            }

            if (availableLogs.Count == 0)
            {
                return 0;
            }

            // Get valid spawn points
            var spawnPoints = level.GetAudioLogSpawnPoints();
            if (spawnPoints.Count == 0)
            {
                // Fallback: use any tile with allowsPropPlacement
                foreach (var tile in level.PlacedTiles)
                {
                    if (tile.Metadata != null && tile.Metadata.allowsPropPlacement)
                    {
                        spawnPoints.Add(tile);
                    }
                }
            }

            if (spawnPoints.Count == 0)
            {
                return 0;
            }

            // Place audio logs
            int logsPlaced = 0;
            int logsToPlace = Mathf.Min(maxAudioLogsPerLevel, availableLogs.Count, spawnPoints.Count);

            for (int i = 0; i < logsToPlace; i++)
            {
                int logIndex = Random.Range(0, availableLogs.Count);
                var selectedLog = availableLogs[logIndex];
                availableLogs.RemoveAt(logIndex);

                int spawnIndex = Random.Range(0, spawnPoints.Count);
                var targetTile = spawnPoints[spawnIndex];
                spawnPoints.RemoveAt(spawnIndex);

                PlaceAudioLog(selectedLog, targetTile);
                logsPlaced++;
            }

            return logsPlaced;
        }

        private void PlaceAudioLog(AudioLogEntry log, WFCTile tile)
        {
            var position = tile.WorldPosition + Vector3.up * 0.5f;
            if (tile.Metadata != null)
            {
                position += tile.Metadata.audioLogOffset;
            }

            var rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            var instance = Instantiate(audioLogPrefab, position, rotation);

            if (tile.Transform != null)
            {
                instance.transform.SetParent(tile.Transform);
            }

            // Setup collectible component
            var collectible = instance.GetComponent<AudioLogCollectible>();
            if (collectible == null)
            {
                collectible = instance.AddComponent<AudioLogCollectible>();
            }
            collectible.Initialize(log.LogId, log.AudioClip, log.TranscriptText, log.GrantedFlags, log.Duration);

            _placedAudioLogs[log.LogId] = collectible;

            Debug.Log($"[EnvironmentalStorytelling] Placed audio log: {log.LogId} at {position}");
        }

        /// <summary>
        /// Get all available audio logs for current game state.
        /// </summary>
        public List<AudioLogEntry> GetAvailableAudioLogs()
        {
            var available = new List<AudioLogEntry>();
            foreach (var log in AudioLogs)
            {
                bool requirementsMet = true;
                foreach (var flag in log.RequiredFlags)
                {
                    if (!StoryFlags.Instance.HasFlag(flag))
                    {
                        requirementsMet = false;
                        break;
                    }
                }
                if (requirementsMet)
                {
                    available.Add(log);
                }
            }
            return available;
        }

        /// <summary>
        /// Called by LevelManager when level starts.
        /// </summary>
        public void OnLevelStart(int levelNumber)
        {
            RunPlacementPassForLevel(levelNumber);
        }

        private void OnEnable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted += OnLevelStart;
            }
        }

        private void OnDisable()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted -= OnLevelStart;
            }
        }
    }

    /// <summary>
    /// Component attached to placed lore props for interaction.
    /// </summary>
    public class LorePropComponent : MonoBehaviour
    {
        public string PropId { get; private set; }
        public string LoreDescription { get; private set; }

        public void Initialize(string propId, string description)
        {
            PropId = propId;
            LoreDescription = description;
        }
    }

    /// <summary>
    /// Component for audio log collectibles.
    /// Handles playback and flag granting on discovery.
    /// </summary>
    public class AudioLogCollectible : MonoBehaviour
    {
        public string LogId { get; private set; }
        public AudioClip AudioClip { get; private set; }
        public string TranscriptText { get; private set; }
        public List<string> GrantedFlags { get; private set; }
        public float Duration { get; private set; }
        public bool HasBeenCollected { get; private set; }

        private AudioSource _audioSource;

        public void Initialize(string logId, AudioClip clip, string transcript, List<string> grantedFlags, float duration)
        {
            LogId = logId;
            AudioClip = clip;
            TranscriptText = transcript;
            GrantedFlags = grantedFlags ?? new List<string>();
            Duration = duration;
            HasBeenCollected = false;

            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null)
            {
                _audioSource = gameObject.AddComponent<AudioSource>();
            }
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 1f; // 3D sound
        }

        /// <summary>
        /// Called when player collects this audio log.
        /// </summary>
        public void Collect()
        {
            if (HasBeenCollected) return;

            HasBeenCollected = true;

            // Grant associated story flags
            foreach (var flag in GrantedFlags)
            {
                StoryFlags.Instance.SetFlag(flag, true);
            }

            // Play audio if available
            if (AudioClip != null && _audioSource != null)
            {
                _audioSource.PlayOneShot(AudioClip);
            }

            Debug.Log($"[AudioLogCollectible] Collected: {LogId}");

            // Disable visual but keep for audio playback
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                renderer.enabled = false;
            }

            var collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            // Destroy after audio finishes
            if (AudioClip != null)
            {
                Destroy(gameObject, AudioClip.length + 0.5f);
            }
            else
            {
                Destroy(gameObject, 0.5f);
            }
        }
    }
}
