using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Crafting
{
    /// <summary>
    /// Material types available for crafting.
    /// </summary>
    public enum MaterialType
    {
        ScrapMetal,
        CircuitBoard,
        PowerCore,
        OrganicTissue,
        CrystalShard,
        NaniteGel,
        AlloyPlate,
        EnergyCell
    }

    /// <summary>
    /// Tracks material collection and inventory for crafting.
    /// </summary>
    public class MaterialSystem : MonoBehaviour
    {
        private Dictionary<MaterialType, int> materials = new Dictionary<MaterialType, int>();

        private void Awake()
        {
            // Initialize all materials to 0
            foreach (MaterialType type in System.Enum.GetValues(typeof(MaterialType)))
            {
                materials[type] = 0;
            }
        }

        /// <summary>
        /// Add materials to inventory.
        /// </summary>
        public void AddMaterial(MaterialType type, int amount = 1)
        {
            if (materials.ContainsKey(type))
            {
                materials[type] += amount;
            }
        }

        /// <summary>
        /// Consume materials from inventory.
        /// </summary>
        public bool UseMaterial(MaterialType type, int amount = 1)
        {
            if (materials.TryGetValue(type, out int currentAmount) && currentAmount >= amount)
            {
                materials[type] -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Get current count of specified material.
        /// </summary>
        public int GetMaterialCount(MaterialType type)
        {
            return materials.TryGetValue(type, out int count) ? count : 0;
        }

        /// <summary>
        /// Check if enough materials are available.
        /// </summary>
        public bool HasMaterials(Dictionary<MaterialType, int> requiredMaterials)
        {
            foreach (var requirement in requiredMaterials)
            {
                if (GetMaterialCount(requirement.Key) < requirement.Value)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Reset all materials to 0.
        /// </summary>
        public void ResetMaterials()
        {
            foreach (MaterialType type in System.Enum.GetValues(typeof(MaterialType)))
            {
                materials[type] = 0;
            }
        }
    }
}