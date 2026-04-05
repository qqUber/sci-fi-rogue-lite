using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Inventory;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Player stats with equipment and skill tree modifiers.
    /// Applies additive and multiplicative modifiers to base stats.
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Base Stats")]
        public float baseMoveSpeed = 5f;
        public int baseMaxHealth = 100;
        public int baseDamage = 10;
        public float baseAttackSpeed = 1f;
        public float baseCritChance = 0.05f;
        public float baseCritMultiplier = 1.5f;

        // Cached calculated stats (recalculated when modifiers change)
        private int _cachedMaxHealth;
        private int _cachedDamage;
        private float _cachedMoveSpeed;
        private float _cachedAttackSpeed;

        // Active modifiers
        private List<StatModifier> statModifiers = new List<StatModifier>();

        // References
        private InventoryManager inventoryManager;

        public int CurrentMaxHealth => _cachedMaxHealth;
        public int CurrentDamage => _cachedDamage;
        public float CurrentMoveSpeed => _cachedMoveSpeed;
        public float CurrentAttackSpeed => _cachedAttackSpeed;

        private void Awake()
        {
            RecalculateStats();
        }

        private void Start()
        {
            // Subscribe to inventory changes
            if (InventoryManager.Instance != null)
            {
                inventoryManager = InventoryManager.Instance;
                inventoryManager.OnItemEquipped += OnEquipmentChanged;
                inventoryManager.OnItemUnequipped += OnEquipmentChanged;
            }
            RecalculateStats();
        }

        private void OnDestroy()
        {
            if (inventoryManager != null)
            {
                inventoryManager.OnItemEquipped -= OnEquipmentChanged;
                inventoryManager.OnItemUnequipped -= OnEquipmentChanged;
            }
        }

        private void OnEquipmentChanged(InventoryItem item)
        {
            RecalculateStats();
        }

        /// <summary>
        /// Recalculate all stats from base + modifiers.
        /// </summary>
        public void RecalculateStats()
        {
            // Start with base stats
            int health = baseMaxHealth;
            int damage = baseDamage;
            float moveSpeed = baseMoveSpeed;
            float attackSpeed = baseAttackSpeed;

            // Apply inventory equipment bonuses
            if (inventoryManager != null)
            {
                health += inventoryManager.GetTotalHealthBonus();
                damage += inventoryManager.GetTotalDamageBonus();
                moveSpeed += inventoryManager.GetTotalMoveSpeedBonus();
                attackSpeed += inventoryManager.GetTotalAttackSpeedBonus();
            }

            // Apply stat modifiers (e.g., from skill tree)
            foreach (var modifier in statModifiers)
            {
                switch (modifier.statType)
                {
                    case StatType.Health:
                        if (modifier.type == ModifierType.Flat)
                            health += (int)modifier.value;
                        else if (modifier.type == ModifierType.Percent)
                            health = (int)(health * (1 + modifier.value));
                        break;
                    case StatType.Damage:
                        if (modifier.type == ModifierType.Flat)
                            damage += (int)modifier.value;
                        else if (modifier.type == ModifierType.Percent)
                            damage = (int)(damage * (1 + modifier.value));
                        break;
                    case StatType.MoveSpeed:
                        if (modifier.type == ModifierType.Flat)
                            moveSpeed += modifier.value;
                        else if (modifier.type == ModifierType.Percent)
                            moveSpeed *= (1 + modifier.value);
                        break;
                    case StatType.AttackSpeed:
                        if (modifier.type == ModifierType.Flat)
                            attackSpeed += modifier.value;
                        else if (modifier.type == ModifierType.Percent)
                            attackSpeed *= (1 + modifier.value);
                        break;
                }
            }

            // Cache results
            _cachedMaxHealth = Mathf.Max(1, health);
            _cachedDamage = Mathf.Max(1, damage);
            _cachedMoveSpeed = Mathf.Max(0.1f, moveSpeed);
            _cachedAttackSpeed = Mathf.Max(0.1f, attackSpeed);

            // Apply to PlayerController if present
            var playerController = GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.moveSpeed = _cachedMoveSpeed;
            }
        }

        /// <summary>
        /// Add a stat modifier (e.g., from skill tree).
        /// </summary>
        public void AddModifier(StatModifier modifier)
        {
            statModifiers.Add(modifier);
            RecalculateStats();
        }

        /// <summary>
        /// Remove all modifiers of a specific type.
        /// </summary>
        public void RemoveModifiers(StatType statType)
        {
            statModifiers.RemoveAll(m => m.statType == statType);
            RecalculateStats();
        }

        /// <summary>
        /// Clear all modifiers.
        /// </summary>
        public void ClearAllModifiers()
        {
            statModifiers.Clear();
            RecalculateStats();
        }
    }

    public enum StatType
    {
        Health,
        Damage,
        MoveSpeed,
        AttackSpeed,
        CritChance,
        CritMultiplier
    }

    public enum ModifierType
    {
        Flat,      // Additive: +10
        Percent,   // Multiplicative: +10%
    }

    [System.Serializable]
    public class StatModifier
    {
        public StatType statType;
        public ModifierType type;
        public float value;
        public string source; // e.g., "SkillTree_FireMastery"
    }
}
