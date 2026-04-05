using UnityEngine;
using SciFiRogueLite.Inventory;
using SciFiRogueLite.Crafting;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// Merchant NPC implementation for trading items and upgrades.
    /// </summary>
    public class MerchantNPC : NPCComponent
    {
        [Header("Merchant Configuration")]
        public List<InventoryItem> BuyableItems;
        public float SellPriceMultiplier = 0.75f;
        public float BuyPriceMultiplier = 1.25f;
        
        public event System.Action<InventoryItem, int> OnItemPurchased;
        public event System.Action<InventoryItem, int> OnItemSold;

        /// <summary>
        /// Attempt to buy an item from the merchant.
        /// </summary>
        public bool PurchaseItem(InventoryItem item, int quantity = 1)
        {
            if (!BuyableItems.Contains(item)) return false;
            
            int totalCost = Mathf.RoundToInt(item.BaseValue * BuyPriceMultiplier * quantity);
            
            if (!InventoryManager.Instance.CanAfford(totalCost))
                return false;

            InventoryManager.Instance.SpendCurrency(totalCost);
            InventoryManager.Instance.AddItem(item, quantity);
            
            OnItemPurchased?.Invoke(item, quantity);
            return true;
        }

        /// <summary>
        /// Sell an item to the merchant.
        /// </summary>
        public bool SellItem(InventoryItem item, int quantity = 1)
        {
            if (!InventoryManager.Instance.HasItem(item, quantity))
                return false;

            int totalValue = Mathf.RoundToInt(item.BaseValue * SellPriceMultiplier * quantity);
            
            InventoryManager.Instance.RemoveItem(item, quantity);
            InventoryManager.Instance.AddCurrency(totalValue);
            
            OnItemSold?.Invoke(item, quantity);
            return true;
        }

        /// <summary>
        /// Get adjusted buy price for item.
        /// </summary>
        public int GetBuyPrice(InventoryItem item)
        {
            return Mathf.RoundToInt(item.BaseValue * BuyPriceMultiplier);
        }

        /// <summary>
        /// Get adjusted sell price for item.
        /// </summary>
        public int GetSellPrice(InventoryItem item)
        {
            return Mathf.RoundToInt(item.BaseValue * SellPriceMultiplier);
        }
    }
}
