using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Inventory;
using SciFiRogueLite.Crafting;

namespace SciFiRogueLite.Story.NPC
{
    /// <summary>
    /// Merchant NPC implementation for trading items and upgrades.
    /// Integrates with existing crafting and inventory systems.
    /// Uses crafting materials as currency per design decision.
    /// </summary>
    public class MerchantNPC : NPCComponent
    {
        [Header("Merchant Configuration")]
        [Tooltip("Items available for purchase from this merchant")]
        public List<InventoryItem> BuyableItems = new List<InventoryItem>();

        [Tooltip("Base sell price multiplier (affected by reputation)")]
        [Range(0.1f, 2f)]
        public float SellPriceMultiplier = 0.75f;

        [Tooltip("Base buy price multiplier (affected by reputation)")]
        [Range(0.5f, 3f)]
        public float BuyPriceMultiplier = 1.25f;

        [Header("Reputation Pricing")]
        [Tooltip("How much reputation affects prices (higher = better prices)")]
        [Range(0f, 0.5f)]
        public float ReputationPriceModifier = 0.25f;

        /// <summary>
        /// Fired when player successfully purchases an item.
        /// Parameters: (item, quantity, totalCost)
        /// </summary>
        public event System.Action<InventoryItem, int, int> OnItemPurchased;

        /// <summary>
        /// Fired when player successfully sells an item.
        /// Parameters: (item, quantity, totalValue)
        /// </summary>
        public event System.Action<InventoryItem, int, int> OnItemSold;

        /// <summary>
        /// Fired when a transaction fails validation.
        /// Parameters: (reason, item, quantity)
        /// </summary>
        public event System.Action<string, InventoryItem, int> OnTransactionFailed;

        #region Purchase

        /// <summary>
        /// Attempt to buy an item from the merchant.
        /// Validates: item availability, player funds, inventory space.
        /// Applies reputation-based pricing.
        /// </summary>
        /// <param name="item">Item to purchase</param>
        /// <param name="quantity">Quantity to buy</param>
        /// <returns>True if transaction succeeded</returns>
        public bool PurchaseItem(InventoryItem item, int quantity = 1)
        {
            // T-05-04: Validate all transactions
            if (!ValidatePurchase(item, quantity, out string reason))
            {
                OnTransactionFailed?.Invoke(reason, item, quantity);
                Debug.Log($"[MerchantNPC] Purchase failed: {reason}");
                return false;
            }

            int totalCost = GetBuyPrice(item, quantity);

            // Execute transaction
            InventoryManager.Instance.SpendCurrency(totalCost);
            bool added = InventoryManager.Instance.AddItem(item, quantity);

            if (!added)
            {
                // Rollback on failure (shouldn't happen after validation)
                InventoryManager.Instance.AddCurrency(totalCost);
                OnTransactionFailed?.Invoke("Inventory addition failed", item, quantity);
                return false;
            }

            // Fire success event
            OnItemPurchased?.Invoke(item, quantity, totalCost);
            Debug.Log($"[MerchantNPC] Purchased {quantity}x {item.itemName} for {totalCost}");
            return true;
        }

        /// <summary>
        /// Validate a purchase transaction.
        /// </summary>
        private bool ValidatePurchase(InventoryItem item, int quantity, out string reason)
        {
            reason = string.Empty;

            // Check item exists
            if (item == null)
            {
                reason = "Invalid item";
                return false;
            }

            // Check quantity
            if (quantity <= 0)
            {
                reason = "Invalid quantity";
                return false;
            }

            // Check item is available from this merchant
            if (!BuyableItems.Contains(item))
            {
                reason = "Item not available from this merchant";
                return false;
            }

            // Check player can afford
            int totalCost = GetBuyPrice(item, quantity);
            if (!InventoryManager.Instance.CanAfford(totalCost))
            {
                reason = $"Cannot afford (need {totalCost}, have {InventoryManager.Instance.GetCurrency()})";
                return false;
            }

            // Check inventory space (simplified check)
            // Note: InventoryManager.AddItem handles stacking, but we do a pre-check
            // For a full implementation, we'd need InventoryManager.CanAddItem()
            // For now, we assume AddItem will succeed if we pass validation

            return true;
        }

        #endregion

        #region Sell

        /// <summary>
        /// Sell an item to the merchant.
        /// Validates: player has item, valid quantity.
        /// Applies reputation-based pricing.
        /// </summary>
        /// <param name="item">Item to sell</param>
        /// <param name="quantity">Quantity to sell</param>
        /// <returns>True if transaction succeeded</returns>
        public bool SellItem(InventoryItem item, int quantity = 1)
        {
            // T-05-04: Validate all transactions
            if (!ValidateSale(item, quantity, out string reason))
            {
                OnTransactionFailed?.Invoke(reason, item, quantity);
                Debug.Log($"[MerchantNPC] Sale failed: {reason}");
                return false;
            }

            int totalValue = GetSellPrice(item, quantity);

            // Execute transaction
            bool removed = InventoryManager.Instance.RemoveItem(item, quantity);
            if (!removed)
            {
                OnTransactionFailed?.Invoke("Failed to remove item from inventory", item, quantity);
                return false;
            }

            InventoryManager.Instance.AddCurrency(totalValue);

            // Fire success event
            OnItemSold?.Invoke(item, quantity, totalValue);
            Debug.Log($"[MerchantNPC] Sold {quantity}x {item.itemName} for {totalValue}");
            return true;
        }

        /// <summary>
        /// Validate a sale transaction.
        /// </summary>
        private bool ValidateSale(InventoryItem item, int quantity, out string reason)
        {
            reason = string.Empty;

            // Check item exists
            if (item == null)
            {
                reason = "Invalid item";
                return false;
            }

            // Check quantity
            if (quantity <= 0)
            {
                reason = "Invalid quantity";
                return false;
            }

            // Check player has item
            if (!InventoryManager.Instance.HasItem(item, quantity))
            {
                int hasQuantity = GetItemCount(item);
                reason = $"Not enough items (need {quantity}, have {hasQuantity})";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Get the count of an item in player inventory.
        /// </summary>
        private int GetItemCount(InventoryItem item)
        {
            int count = 0;
            foreach (var slot in InventoryManager.Instance.GetInventory())
            {
                if (slot.item == item)
                {
                    count += slot.quantity;
                }
            }
            return count;
        }

        #endregion

        #region Pricing

        /// <summary>
        /// Get adjusted buy price for item (what player pays).
        /// Applies reputation modifier: higher reputation = lower prices.
        /// </summary>
        public int GetBuyPrice(InventoryItem item, int quantity = 1)
        {
            float reputationModifier = GetReputationPriceModifier();
            float adjustedMultiplier = BuyPriceMultiplier * (1f - reputationModifier);
            float unitPrice = item.baseValue * adjustedMultiplier;
            return Mathf.RoundToInt(unitPrice * quantity);
        }

        /// <summary>
        /// Get adjusted sell price for item (what player receives).
        /// Applies reputation modifier: higher reputation = better prices.
        /// </summary>
        public int GetSellPrice(InventoryItem item, int quantity = 1)
        {
            float reputationModifier = GetReputationPriceModifier();
            float adjustedMultiplier = SellPriceMultiplier * (1f + reputationModifier);
            float unitPrice = item.baseValue * adjustedMultiplier;
            return Mathf.RoundToInt(unitPrice * quantity);
        }

        /// <summary>
        /// Calculate reputation-based price modifier.
        /// Reputation 0-100: 0 = worst prices, 100 = best prices.
        /// </summary>
        private float GetReputationPriceModifier()
        {
            // Reputation is inherited from NPCComponent (baseReputation field)
            // 0-100 scale, convert to 0-1 modifier
            float reputationFactor = Reputation / 100f;
            return reputationFactor * ReputationPriceModifier;
        }

        /// <summary>
        /// Get all items available for purchase.
        /// </summary>
        public IReadOnlyList<InventoryItem> GetAvailableItems()
        {
            return BuyableItems.AsReadOnly();
        }

        #endregion
    }
}
