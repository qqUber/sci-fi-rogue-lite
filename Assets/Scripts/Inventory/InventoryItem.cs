using UnityEngine;

namespace SciFiRogueLite.Inventory
{
    /// <summary>
    /// Base class for all inventory items.
    /// </summary>
    [CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
    public class InventoryItem : ScriptableObject
    {
        public string itemId;
        public string itemName;
        public string description;
        public Sprite icon;
        public int baseValue;
        public int maxStack = 1;
        public ItemRarity rarity = ItemRarity.Common;
        
        [Header("Equipment")]
        public bool isEquippable;
        public EquipmentSlot equipmentSlot;
        public int damageBonus;
        public float attackSpeedBonus;
        public int healthBonus;
        public float moveSpeedBonus;
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public enum EquipmentSlot
    {
        None,
        Weapon,
        Module,
        Armor
    }
}
