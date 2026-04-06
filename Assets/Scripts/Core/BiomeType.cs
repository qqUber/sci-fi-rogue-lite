using UnityEngine;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Shared biome type enum used across all systems.
    /// v2.0 had 3 biomes, v3.0 expands to 10 biomes.
    /// </summary>
    public enum BiomeType
    {
        // Original 3 biomes (v1.0/v2.0)
        SpaceStation = 0,
        Colony = 1,
        AbandonedShip = 2,

        // Expanded biomes (v3.0)
        IndustrialDeck = 3,
        Hydroponics = 4,
        ReactorCore = 5,
        CrewQuarters = 6,
        ResearchLab = 7,
        StorageBay = 8,
        CommandBridge = 9,
        AlienNest = 10,
        EngineRoom = 11,
        FinalCore = 12,

        // Phase 1 new biomes (v3.0) - Per D-01
        FrozenStation = 13,
        ToxicWastes = 14,
        VoidRift = 15,

        // Placeholder for future expansion
        Count = 16
    }

    /// <summary>
    /// Extension methods for BiomeType.
    /// </summary>
    public static class BiomeTypeExtensions
    {
        /// <summary>
        /// Gets display name for biome.
        /// </summary>
        public static string GetDisplayName(this BiomeType biomeType)
        {
            return biomeType switch
            {
                BiomeType.SpaceStation => "Space Station",
                BiomeType.Colony => "Colony",
                BiomeType.AbandonedShip => "Abandoned Ship",
                BiomeType.IndustrialDeck => "Industrial Deck",
                BiomeType.Hydroponics => "Hydroponics",
                BiomeType.ReactorCore => "Reactor Core",
                BiomeType.CrewQuarters => "Crew Quarters",
                BiomeType.ResearchLab => "Research Lab",
                BiomeType.StorageBay => "Storage Bay",
                BiomeType.CommandBridge => "Command Bridge",
            BiomeType.AlienNest => "Alien Nest",
            BiomeType.EngineRoom => "Engine Room",
            BiomeType.FinalCore => "Final Core",
            BiomeType.FrozenStation => "Frozen Station",
            BiomeType.ToxicWastes => "Toxic Wastes",
            BiomeType.VoidRift => "Void Rift",
            _ => biomeType.ToString()
            };
        }

        /// <summary>
        /// Gets difficulty weight for biome (1-5 scale).
        /// </summary>
        public static int GetDifficultyWeight(this BiomeType biomeType)
        {
            return biomeType switch
            {
                BiomeType.SpaceStation => 1,
                BiomeType.Colony => 2,
                BiomeType.AbandonedShip => 3,
                BiomeType.IndustrialDeck => 1,
                BiomeType.Hydroponics => 2,
                BiomeType.ReactorCore => 3,
                BiomeType.CrewQuarters => 2,
                BiomeType.ResearchLab => 3,
                BiomeType.StorageBay => 2,
                BiomeType.CommandBridge => 4,
            BiomeType.AlienNest => 4,
            BiomeType.EngineRoom => 5,
            BiomeType.FinalCore => 5,
            BiomeType.FrozenStation => 2,  // Early-mid difficulty
            BiomeType.ToxicWastes => 3,    // Mid difficulty
            BiomeType.VoidRift => 4,       // Mid-late difficulty
            _ => 1
            };
        }

        /// <summary>
        /// Gets ambient color for biome theming.
        /// </summary>
        public static Color GetAmbientColor(this BiomeType biomeType)
        {
            return biomeType switch
            {
                BiomeType.SpaceStation => new Color(0.2f, 0.3f, 0.5f),
                BiomeType.Colony => new Color(0.3f, 0.2f, 0.1f),
                BiomeType.AbandonedShip => new Color(0.1f, 0.15f, 0.1f),
                BiomeType.IndustrialDeck => new Color(0.25f, 0.2f, 0.15f),
                BiomeType.Hydroponics => new Color(0.1f, 0.3f, 0.15f),
                BiomeType.ReactorCore => new Color(0.3f, 0.15f, 0.15f),
                BiomeType.CrewQuarters => new Color(0.2f, 0.2f, 0.3f),
                BiomeType.ResearchLab => new Color(0.15f, 0.25f, 0.35f),
                BiomeType.StorageBay => new Color(0.2f, 0.18f, 0.12f),
                BiomeType.CommandBridge => new Color(0.1f, 0.15f, 0.3f),
            BiomeType.AlienNest => new Color(0.15f, 0.05f, 0.1f),
            BiomeType.EngineRoom => new Color(0.3f, 0.2f, 0.1f),
            BiomeType.FinalCore => new Color(0.05f, 0.05f, 0.15f),
            BiomeType.FrozenStation => new Color(0.6f, 0.8f, 0.95f),  // Blue-white ice
            BiomeType.ToxicWastes => new Color(0.2f, 0.4f, 0.15f),    // Green poison
            BiomeType.VoidRift => new Color(0.15f, 0.05f, 0.25f),     // Purple void
            _ => Color.gray
            };
        }

        /// <summary>
        /// Gets accent color for biome theming.
        /// </summary>
        public static Color GetAccentColor(this BiomeType biomeType)
        {
            return biomeType switch
            {
                BiomeType.SpaceStation => new Color(0.4f, 0.8f, 1f),
                BiomeType.Colony => new Color(1f, 0.5f, 0.2f),
                BiomeType.AbandonedShip => new Color(0.3f, 0.8f, 0.4f),
                BiomeType.IndustrialDeck => new Color(1f, 0.6f, 0.1f),
                BiomeType.Hydroponics => new Color(0.2f, 1f, 0.3f),
                BiomeType.ReactorCore => new Color(1f, 0.2f, 0.2f),
                BiomeType.CrewQuarters => new Color(0.6f, 0.6f, 1f),
                BiomeType.ResearchLab => new Color(0.3f, 0.9f, 1f),
                BiomeType.StorageBay => new Color(0.8f, 0.7f, 0.3f),
                BiomeType.CommandBridge => new Color(0.2f, 0.4f, 1f),
            BiomeType.AlienNest => new Color(0.8f, 0.1f, 0.6f),
            BiomeType.EngineRoom => new Color(1f, 0.4f, 0.1f),
            BiomeType.FinalCore => new Color(0.5f, 0.1f, 1f),
            BiomeType.FrozenStation => new Color(0.8f, 0.95f, 1f),   // Ice white
            BiomeType.ToxicWastes => new Color(0.6f, 1f, 0.2f),     // Toxic green
            BiomeType.VoidRift => new Color(0.6f, 0.1f, 0.8f),      // Void purple
            _ => Color.white
            };
        }

        /// <summary>
        /// Gets the original 3 biome indices for backward compatibility with v2.0 room database.
        /// </summary>
        public static bool IsOriginalBiome(this BiomeType biomeType)
        {
            return biomeType == BiomeType.SpaceStation ||
                   biomeType == BiomeType.Colony ||
                   biomeType == BiomeType.AbandonedShip;
        }
    }
}
