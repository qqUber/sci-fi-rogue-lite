using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Branching skill tree structure with 3 branches (Combat, Defense, Utility).
    /// Create as ScriptableObject via: Create > Roguelite > Skill Tree
    /// </summary>
    [CreateAssetMenu(fileName = "SkillTree", menuName = "SciFiRogueLite/Skill Tree")]
    public class SkillTreeData : ScriptableObject
    {
        [Header("Branches")]
        public List<SkillBranch> branches = new List<SkillBranch>();

        /// <summary>
        /// Get all unlocked nodes across all branches.
        /// </summary>
        public List<SkillNode> GetUnlockedNodes()
        {
            List<SkillNode> unlocked = new List<SkillNode>();
            foreach (var branch in branches)
            {
                foreach (var node in branch.nodes)
                {
                    if (node.unlocked)
                    {
                        unlocked.Add(node);
                    }
                }
            }
            return unlocked;
        }

        /// <summary>
        /// Check if a node can be unlocked (all prerequisites unlocked).
        /// </summary>
        public bool CanUnlockNode(string nodeId)
        {
            foreach (var branch in branches)
            {
                foreach (var node in branch.nodes)
                {
                    if (node.nodeId == nodeId)
                    {
                        // Check prerequisites
                        if (node.prerequisites == null || node.prerequisites.Length == 0)
                        {
                            return !node.unlocked;
                        }
                        foreach (var prereqId in node.prerequisites)
                        {
                            if (!IsNodeUnlocked(prereqId))
                            {
                                return false;
                            }
                        }
                        return !node.unlocked;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Check if a specific node is unlocked.
        /// </summary>
        public bool IsNodeUnlocked(string nodeId)
        {
            foreach (var branch in branches)
            {
                foreach (var node in branch.nodes)
                {
                    if (node.nodeId == nodeId && node.unlocked)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Unlock a node if prerequisites are met.
        /// </summary>
        public bool UnlockNode(string nodeId)
        {
            if (CanUnlockNode(nodeId))
            {
                foreach (var branch in branches)
                {
                    foreach (var node in branch.nodes)
                    {
                        if (node.nodeId == nodeId)
                        {
                            node.unlocked = true;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Reset all unlocks (for new game).
        /// </summary>
        public void ResetTree()
        {
            foreach (var branch in branches)
            {
                foreach (var node in branch.nodes)
                {
                    node.unlocked = false;
                }
            }
        }

        /// <summary>
        /// A skill branch (Combat, Defense, or Utility).
        /// </summary>
        [System.Serializable]
        public class SkillBranch
        {
            public string branchId;          // "combat", "defense", "utility"
            public string displayName;       // "Combat", "Defense", "Utility"
            public string description;      // Branch flavor text
            public Color branchColor;       // UI color for this branch
            public List<SkillNode> nodes = new List<SkillNode>();
            public int maxUnlocks = 5;      // Max nodes per branch
        }

        /// <summary>
        /// A single skill node in the tree.
        /// </summary>
        [System.Serializable]
        public class SkillNode
        {
            public string nodeId;           // Unique identifier
            public string displayName;      // UI display name
            public string description;      // Tooltip description
            public int cost;                // Scrap cost to unlock
            public bool unlocked;           // Current unlock state
            public string[] prerequisites;  // Required node IDs to unlock
            public SkillEffect effect;     // What this node provides

            // Visual position in tree (for UI layout)
            public int tier;                // 0 = root, 1 = tier 1, etc.
            public int positionInTier;      // Order within tier
        }

        /// <summary>
        /// The effect this node provides when unlocked.
        /// </summary>
        [System.Serializable]
        public class SkillEffect
        {
            public EffectType type;
            public float value;             // Numeric effect value
            public string modifierId;       // Reference to actual stat

            public enum EffectType
            {
                DamageBoost,
                AttackSpeed,
                HealthMax,
                HealthRegen,
                MoveSpeed,
                DefenseBoost,
                CritChance,
                CritDamage,
                ScrapBonus,
                EnemySpeedSlow
            }
        }
    }
}