using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.WorldGen;

namespace SciFiRogueLite.Story
{
    /// <summary>
    /// Post generation pass for adding environmental storytelling elements.
    /// </summary>
    public class EnvironmentalStorytelling : MonoBehaviour
    {
        public static EnvironmentalStorytelling Instance { get; private set; }

        [System.Serializable]
        public class LoreProp
        {
            public string PropId;
            public GameObject Prefab;
            public List<string> RequiredTileTags = new List<string>();
            public float PlacementChance = 0.3f;
            public int MaxPerLevel = 3;
        }

        [System.Serializable]
        public class AudioLogEntry
        {
            public string LogId;
            public AudioClip AudioClip;
            public string TranscriptText;
            public List<string> RequiredFlags = new List<string>();
        }

        public List<LoreProp> LoreProps = new List<LoreProp>();
        public List<AudioLogEntry> AudioLogs = new List<AudioLogEntry>();
        
        private Dictionary<string, int> _placedCount = new Dictionary<string, int>();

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
        /// </summary>
        public void RunPlacementPass(WFCLevel level)
        {
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            
            _placedCount.Clear();
            
            // Iterate through all placed tiles
            foreach (var tile in level.PlacedTiles)
            {
                if (tile.Metadata == null) continue;
                
                // Check each lore prop for placement
                foreach (var prop in LoreProps)
                {
                    // Check placement limits
                    if (_placedCount.TryGetValue(prop.PropId, out int placed) && placed >= prop.MaxPerLevel)
                        continue;
                    
                    // Check tile tags
                    bool tagsMatch = true;
                    foreach (var tag in prop.RequiredTileTags)
                    {
                        if (!tile.Metadata.LoreTags.Contains(tag))
                        {
                            tagsMatch = false;
                            break;
                        }
                    }
                    
                    if (!tagsMatch) continue;
                    
                    // Roll placement chance
                    if (Random.value <= prop.PlacementChance)
                    {
                        PlaceProp(prop, tile);
                        
                        if (!_placedCount.ContainsKey(prop.PropId))
                            _placedCount[prop.PropId] = 0;
                            
                        _placedCount[prop.PropId]++;
                    }
                }
            }
            
            // Place audio logs
            PlaceAudioLogs(level);
            
            sw.Stop();
            Debug.Log($"Environmental storytelling pass completed in {sw.ElapsedMilliseconds}ms");
        }

        private void PlaceProp(LoreProp prop, WFCTile tile)
        {
            var position = tile.WorldPosition + new Vector3(0, 0.1f, 0);
            var rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            
            var instance = Instantiate(prop.Prefab, position, rotation);
            instance.transform.SetParent(tile.transform);
        }

        private void PlaceAudioLogs(WFCLevel level)
        {
            // Place up to 2 audio logs per level
            int logsToPlace = Random.Range(0, 3);
            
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
            
            for (int i = 0; i < logsToPlace && availableLogs.Count > 0; i++)
            {
                int index = Random.Range(0, availableLogs.Count);
                var selectedLog = availableLogs[index];
                availableLogs.RemoveAt(index);
                
                // Find valid tile for placement
                var validTiles = level.PlacedTiles.FindAll(t => t.Metadata != null && t.Metadata.LoreTags.Contains("audiolog_spawn"));
                
                if (validTiles.Count > 0)
                {
                    var targetTile = validTiles[Random.Range(0, validTiles.Count)];
                    // TODO: Spawn audio log collectible
                }
            }
        }

        private void OnEnable()
        {
            EventManager.Instance.OnLevelPostProcess += RunPlacementPass;
        }

        private void OnDisable()
        {
            if (EventManager.Instance != null)
            {
                EventManager.Instance.OnLevelPostProcess -= RunPlacementPass;
            }
        }
    }
}
