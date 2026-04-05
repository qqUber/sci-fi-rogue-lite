using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Inventory;

namespace SciFiRogueLite.Crafting
{
    /// <summary>
    /// Main system for crafting logic and orchestration.
    /// </summary>
    public class CraftingManager : MonoBehaviour
    {
        [Header("Dependencies")]
        public MaterialSystem materialSystem;
        public RecipeDatabase recipeDatabase;
        [Header("Inventory")]
        public InventoryManager inventoryManager;

        /// <summary>
        /// Try to craft an item using the specified recipe.
        /// </summary>
        public bool CraftItem(CraftingRecipe recipe)
        {
            if (!recipeDatabase.IsRecipeDiscovered(recipe))
            {
                Debug.LogWarning("Recipe not discovered yet");
                return false;
            }

            // Check if materials are available
            var requiredMaterials = new Dictionary<MaterialType, int>();
            foreach (var requirement in recipe.requiredMaterials)
            {
                requiredMaterials[requirement.material] = requirement.amount;
            }

            if (!materialSystem.HasMaterials(requiredMaterials))
            {
                Debug.LogWarning("Insufficient materials to craft item");
                return false;
            }

            // Consume materials
            foreach (var requirement in recipe.requiredMaterials)
            {
                materialSystem.UseMaterial(requirement.material, requirement.amount);
            }

            // Add crafted item to inventory (if it's an InventoryItem)
            if (recipe.craftedInventoryItem != null && inventoryManager != null)
            {
                inventoryManager.AddItem(recipe.craftedInventoryItem);
                Debug.Log($"Successfully crafted: {recipe.recipeName} (added to inventory)");
            }
            // Fallback: spawn prefab if no InventoryItem
            else if (recipe.craftedItemPrefab != null)
            {
                var spawnPoint = GetComponent<Transform>();
                if (spawnPoint == null)
                {
                    var player = GameObject.FindGameObjectWithTag("Player");
                    spawnPoint = player?.transform;
                }
                if (spawnPoint != null)
                {
                    Instantiate(recipe.craftedItemPrefab, spawnPoint.position, spawnPoint.rotation);
                }
                Debug.Log($"Successfully crafted: {recipe.recipeName} (spawned)");
            }
            else
            {
                Debug.LogWarning($"Recipe {recipe.recipeName} has no item to produce");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check if a recipe can be crafted with current materials.
        /// </summary>
        public bool CanCraft(CraftingRecipe recipe)
        {
            if (!recipeDatabase.IsRecipeDiscovered(recipe))
            {
                return false;
            }

            var requiredMaterials = new Dictionary<MaterialType, int>();
            foreach (var requirement in recipe.requiredMaterials)
            {
                requiredMaterials[requirement.material] = requirement.amount;
            }

            return materialSystem.HasMaterials(requiredMaterials);
        }

        /// <summary>
        /// Get all craftable recipes based on current materials.
        /// </summary>
        public List<CraftingRecipe> GetCraftableRecipes()
        {
            var craftable = new List<CraftingRecipe>();
            foreach (var recipe in recipeDatabase.GetDiscoveredRecipes())
            {
                if (CanCraft(recipe))
                {
                    craftable.Add(recipe);
                }
            }
            return craftable;
        }
    }
}