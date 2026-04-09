// Editor script to create ScriptableObject configs for prototype
// Place in Assets/Editor/ and run from Unity menu: GSD Tools > Create Prototype Configs
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Progression;
using SciFiRogueLite.Generation;
using SciFiRogueLite.Achievements;

namespace SciFiRogueLite.Editor
{
    public class PrototypeConfigCreator : EditorWindow
    {
        [MenuItem("GSD Tools/Create Prototype Configs")]
        public static void CreateConfigs()
        {
            // Create WaveConfig
            CreateWaveConfig();
            
            // Create BiomeRoomDatabase
            CreateBiomeRoomDatabase();
            
            // Create SkillTreeData
            CreateSkillTreeData();
            
            // Create AchievementDefinitions
            CreateAchievementDefinitions();
            
            AssetDatabase.Refresh();
            Debug.Log("[PrototypeConfigCreator] All configs created!");
        }

    private static void CreateWaveConfig()
    {
        string path = "Assets/Data/WaveConfig_Prototype.asset";
        WaveConfig config = ScriptableObject.CreateInstance<WaveConfig>();
        config.waves = new List<WaveEntry>
        {
            // Wave 1: 2 FastWeak + 1 SlowStrong
            new WaveEntry
            {
                waveNumber = 1,
                fastWeakCount = 2,
                slowStrongCount = 1,
                rangedCount = 0,
                eliteFastWeakCount = 0,
                eliteSlowStrongCount = 0,
                eliteRangedCount = 0,
                difficultyBonus = 0f,
                gracePeriod = 3f
            },
            // Wave 2: 2 FastWeak + 2 SlowStrong + 1 Ranged
            new WaveEntry
            {
                waveNumber = 2,
                fastWeakCount = 2,
                slowStrongCount = 2,
                rangedCount = 1,
                eliteFastWeakCount = 0,
                eliteSlowStrongCount = 0,
                eliteRangedCount = 0,
                difficultyBonus = 0.15f,
                gracePeriod = 3f
            },
            // Wave 3: 2 FastWeak + 1 SlowStrong + 1 Ranged + 1 Elite FastWeak
            new WaveEntry
            {
                waveNumber = 3,
                fastWeakCount = 2,
                slowStrongCount = 1,
                rangedCount = 1,
                eliteFastWeakCount = 1,
                eliteSlowStrongCount = 0,
                eliteRangedCount = 0,
                difficultyBonus = 0.30f,
                gracePeriod = 3f
            },
            // Wave 4: 3 FastWeak + 2 SlowStrong + 1 Ranged + 1 Elite SlowStrong
            new WaveEntry
            {
                waveNumber = 4,
                fastWeakCount = 3,
                slowStrongCount = 2,
                rangedCount = 1,
                eliteFastWeakCount = 0,
                eliteSlowStrongCount = 1,
                eliteRangedCount = 0,
                difficultyBonus = 0.45f,
                gracePeriod = 3f
            },
            // Wave 5: 2 FastWeak + 2 SlowStrong + 1 Ranged + 2 Elite
            new WaveEntry
            {
                waveNumber = 5,
                fastWeakCount = 2,
                slowStrongCount = 2,
                rangedCount = 1,
                eliteFastWeakCount = 1,
                eliteSlowStrongCount = 0,
                eliteRangedCount = 1,
                difficultyBonus = 0.60f,
                gracePeriod = 3f
            }
        };

        config.baseDifficultyIncrease = 0.15f;
        config.emergencyEventChance = 0.1f;
        config.emergencyEnemyMultiplier = 2f;
        config.emergencyRewardMultiplier = 2f;
        config.gracePeriod = 3f;

        AssetDatabase.CreateAsset(config, path);
    }

    private static void CreateBiomeRoomDatabase()
    {
        string path = "Assets/Data/BiomeRoomDatabase_Prototype.asset";
        BiomeRoomDatabase db = ScriptableObject.CreateInstance<BiomeRoomDatabase>();

        // Use the GenerateDefaultRooms method to create default biomes
        db.GenerateDefaultRooms();

        AssetDatabase.CreateAsset(db, path);
        Debug.Log("[PrototypeConfigCreator] BiomeRoomDatabase created with default biomes");
    }

    private static void CreateSkillTreeData()
    {
        string path = "Assets/Data/SkillTreeData_Prototype.asset";
        SkillTreeData data = ScriptableObject.CreateInstance<SkillTreeData>();

        // Combat branch
        SkillTreeData.SkillBranch combatBranch = new SkillTreeData.SkillBranch
        {
            branchId = "combat",
            displayName = "Combat",
            description = "Increase your offensive capabilities",
            branchColor = new Color(0.9f, 0.3f, 0.3f), // Red
            maxUnlocks = 5,
            nodes = new List<SkillTreeData.SkillNode>()
        };

        combatBranch.nodes.Add(new SkillTreeData.SkillNode
        {
            nodeId = "damage_1",
            displayName = "Damage Up",
            description = "+5% damage",
            cost = 100,
            unlocked = false,
            prerequisites = new string[0],
            effect = new SkillTreeData.SkillEffect
            {
                type = SkillTreeData.SkillEffect.EffectType.DamageBoost,
                value = 0.05f,
                modifierId = "damage_multiplier"
            },
            tier = 0,
            positionInTier = 0
        });

        combatBranch.nodes.Add(new SkillTreeData.SkillNode
        {
            nodeId = "attack_speed_1",
            displayName = "Attack Speed",
            description = "+10% attack speed",
            cost = 150,
            unlocked = false,
            prerequisites = new string[] { "damage_1" },
            effect = new SkillTreeData.SkillEffect
            {
                type = SkillTreeData.SkillEffect.EffectType.AttackSpeed,
                value = 0.1f,
                modifierId = "attack_speed"
            },
            tier = 1,
            positionInTier = 0
        });

        // Defense branch
        SkillTreeData.SkillBranch defenseBranch = new SkillTreeData.SkillBranch
        {
            branchId = "defense",
            displayName = "Defense",
            description = "Increase your survivability",
            branchColor = new Color(0.3f, 0.5f, 0.9f), // Blue
            maxUnlocks = 5,
            nodes = new List<SkillTreeData.SkillNode>()
        };

        defenseBranch.nodes.Add(new SkillTreeData.SkillNode
        {
            nodeId = "health_1",
            displayName = "Max Health",
            description = "+10 max health",
            cost = 100,
            unlocked = false,
            prerequisites = new string[0],
            effect = new SkillTreeData.SkillEffect
            {
                type = SkillTreeData.SkillEffect.EffectType.HealthMax,
                value = 10f,
                modifierId = "max_health"
            },
            tier = 0,
            positionInTier = 0
        });

        // Utility branch
        SkillTreeData.SkillBranch utilityBranch = new SkillTreeData.SkillBranch
        {
            branchId = "utility",
            displayName = "Utility",
            description = "Enhance your movement and resource gain",
            branchColor = new Color(0.3f, 0.9f, 0.5f), // Green
            maxUnlocks = 5,
            nodes = new List<SkillTreeData.SkillNode>()
        };

        utilityBranch.nodes.Add(new SkillTreeData.SkillNode
        {
            nodeId = "speed_1",
            displayName = "Move Speed",
            description = "+5% movement speed",
            cost = 75,
            unlocked = false,
            prerequisites = new string[0],
            effect = new SkillTreeData.SkillEffect
            {
                type = SkillTreeData.SkillEffect.EffectType.MoveSpeed,
                value = 0.05f,
                modifierId = "move_speed"
            },
            tier = 0,
            positionInTier = 0
        });

        data.branches.Add(combatBranch);
        data.branches.Add(defenseBranch);
        data.branches.Add(utilityBranch);

        AssetDatabase.CreateAsset(data, path);
        Debug.Log("[PrototypeConfigCreator] SkillTreeData created with 3 branches");
    }

    private static void CreateAchievementDefinitions()
    {
        string path = "Assets/Data/AchievementDataCollection_Prototype.asset";
        AchievementDataCollection container = ScriptableObject.CreateInstance<AchievementDataCollection>();

        // Create prototype achievements using AchievementData
        container.achievements = new AchievementData[3];

        container.achievements[0] = new AchievementData
        {
            id = "KILLS_10",
            name = "First Blood",
            description = "Kill 10 enemies",
            iconName = "sword",
            steamId = "PROTOTYPE_KILLS_10",
            category = AchievementCategory.Wave,
            trigger = AchievementTrigger.WaveComplete
        };

        container.achievements[1] = new AchievementData
        {
            id = "WAVE_1_COMPLETE",
            name = "Wave Survivor",
            description = "Complete wave 1",
            iconName = "wave",
            steamId = "PROTOTYPE_WAVE_1",
            category = AchievementCategory.Wave,
            trigger = AchievementTrigger.WaveComplete
        };

        container.achievements[2] = new AchievementData
        {
            id = "SCRAP_100",
            name = "Scrap Collector",
            description = "Collect 100 scrap",
            iconName = "scrap",
            steamId = "PROTOTYPE_SCRAP_100",
            category = AchievementCategory.Special,
            trigger = AchievementTrigger.RunComplete
        };

        AssetDatabase.CreateAsset(container, path);
        Debug.Log("[PrototypeConfigCreator] AchievementDataCollection created with 3 prototype achievements");
    }
}

/// <summary>
/// Simple wrapper ScriptableObject to hold AchievementData array.
/// Used for prototype config creation.
/// </summary>
public class AchievementDataCollection : ScriptableObject
{
    public AchievementData[] achievements;
}
}