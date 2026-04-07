using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.WorldGen
{
    /// <summary>
    /// Metadata for WFC-generated tiles containing lore tags and placement rules.
    /// Used by EnvironmentalStorytelling for post-generation lore placement.
    /// </summary>
    [CreateAssetMenu(fileName = "TileMetadata", menuName = "SciFi/WorldGen/TileMetadata")]
    public class WFCTileMetadata : ScriptableObject
    {
        [Header("Identification")]
        public string tileId;
        public string displayName;

        [Header("Lore Tags")]
        [Tooltip("Tags that determine what environmental storytelling can be placed here")]
        public List<string> LoreTags = new List<string>();

        [Header("Placement Rules")]
        [Tooltip("Whether this tile can have props placed on it")]
        public bool allowsPropPlacement = true;
        [Tooltip("Maximum number of lore props that can be placed on this tile")]
        public int maxLoreProps = 2;

        [Header("Environment Type")]
        public EnvironmentType environmentType = EnvironmentType.Generic;

        [Header("Audio Log Settings")]
        [Tooltip("Whether audio logs can spawn on this tile")]
        public bool allowsAudioLogs = false;
        [Tooltip("Specific audio log spawn point offset")]
        public Vector3 audioLogOffset = Vector3.zero;

        /// <summary>
        /// Check if this tile has a specific lore tag.
        /// </summary>
        public bool HasLoreTag(string tag)
        {
            return LoreTags.Contains(tag);
        }

        /// <summary>
        /// Check if this tile has any of the specified lore tags.
        /// </summary>
        public bool HasAnyLoreTag(IEnumerable<string> tags)
        {
            foreach (var tag in tags)
            {
                if (LoreTags.Contains(tag))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Check if all specified lore tags are present.
        /// </summary>
        public bool HasAllLoreTags(IEnumerable<string> tags)
        {
            foreach (var tag in tags)
            {
                if (!LoreTags.Contains(tag))
                    return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Runtime tile instance with world position and metadata reference.
    /// </summary>
    public class WFCTile
    {
        public string TileId { get; set; }
        public Vector3 WorldPosition { get; set; }
        public WFCTileMetadata Metadata { get; set; }
        public Transform Transform { get; set; }

        public WFCTile(string id, Vector3 position, WFCTileMetadata metadata = null, Transform transform = null)
        {
            TileId = id;
            WorldPosition = position;
            Metadata = metadata;
            Transform = transform;
        }
    }

    /// <summary>
    /// Represents a generated level with placed tiles.
    /// </summary>
    public class WFCLevel
    {
        public int LevelNumber { get; set; }
        public int Seed { get; set; }
        public List<WFCTile> PlacedTiles { get; private set; } = new List<WFCTile>();

        public WFCLevel(int levelNumber, int seed)
        {
            LevelNumber = levelNumber;
            Seed = seed;
        }

        /// <summary>
        /// Add a tile to the level.
        /// </summary>
        public void AddTile(WFCTile tile)
        {
            PlacedTiles.Add(tile);
        }

        /// <summary>
        /// Get all tiles with a specific lore tag.
        /// </summary>
        public List<WFCTile> GetTilesWithTag(string tag)
        {
            var result = new List<WFCTile>();
            foreach (var tile in PlacedTiles)
            {
                if (tile.Metadata != null && tile.Metadata.HasLoreTag(tag))
                {
                    result.Add(tile);
                }
            }
            return result;
        }

        /// <summary>
        /// Get all tiles that allow audio log placement.
        /// </summary>
        public List<WFCTile> GetAudioLogSpawnPoints()
        {
            var result = new List<WFCTile>();
            foreach (var tile in PlacedTiles)
            {
                if (tile.Metadata != null && tile.Metadata.allowsAudioLogs)
                {
                    result.Add(tile);
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Environment type classification for tiles.
    /// </summary>
    public enum EnvironmentType
    {
        Generic,
        Corridor,
        Room,
        Junction,
        DeadEnd,
        Secret,
        Boss,
        Hub,
        Outdoor,
        Hazardous
    }
}
