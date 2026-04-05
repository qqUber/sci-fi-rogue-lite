using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Inventory;

namespace SciFiRogueLite.Crafting
{
    /// <summary>
    /// Crafting recipe that defines required materials and produced item.
    /// </summary>
    [CreateAssetMenu(fileName = "New Recipe", menuName = "Crafting/Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public string recipeName;
        public string description;
        [Header("Output")]
        public GameObject craftedItemPrefab;
        public InventoryItem craftedInventoryItem;
        public List<MaterialRequirement> requiredMaterials;
        public bool isDiscovered;
    }

    /// <summary>
    /// Material requirement for a crafting recipe.
    /// </summary>
    [System.Serializable]
    public class MaterialRequirement
    {
        public MaterialType material;
        public int amount;
    }

    /// <summary>
    /// Database of all crafting recipes available in the game.
    /// </summary>
    public class RecipeDatabase : MonoBehaviour
    {
        public List<CraftingRecipe> allRecipes = new List<CraftingRecipe>();
        private List<CraftingRecipe> discoveredRecipes = new List<CraftingRecipe>();

        private void Awake()
        {
            // Load all recipes from resources
            CraftingRecipe[] recipes = Resources.LoadAll<CraftingRecipe>("Recipes");
            allRecipes.AddRange(recipes);

            // Initialize discovered recipes
            foreach (var recipe in allRecipes)
            {
                if (recipe.isDiscovered)
                {
                    discoveredRecipes.Add(recipe);
                }
            }
        }

        /// <summary>
        /// Get a recipe by name.
        /// </summary>
        public CraftingRecipe GetRecipe(string recipeName)
        {
            return allRecipes.Find(r => r.recipeName == recipeName);
        }

        /// <summary>
        /// Get all discovered recipes.
        /// </summary>
        public List<CraftingRecipe> GetDiscoveredRecipes()
        {
            return new List<CraftingRecipe>(discoveredRecipes);
        }

        /// <summary>
        /// Discover a new recipe.
        /// </summary>
        public void DiscoverRecipe(CraftingRecipe recipe)
        {
            if (!discoveredRecipes.Contains(recipe))
            {
                discoveredRecipes.Add(recipe);
                recipe.isDiscovered = true;
            }
        }

        /// <summary>
        /// Check if a recipe has been discovered.
        /// </summary>
        public bool IsRecipeDiscovered(CraftingRecipe recipe)
        {
            return discoveredRecipes.Contains(recipe);
        }
    }
}