using UnityEngine;
using UnityEngine.Events;
using SciFiRogueLite.UI;

namespace SciFiRogueLite.Progression
{
    /// <summary>
    /// Single currency system using "Scrap" as the only resource.
    /// Enemies and chests drop scrap, used for skill tree upgrades.
    /// </summary>
    public class CurrencySystem : MonoBehaviour
    {
        public static CurrencySystem Instance { get; private set; }

        [Header("Currency")]
        public int scrap;

        [Header("Earn Rates")]
        public int scrapPerEnemy = 1;
        public int scrapPerChest = 10;
        public int scrapPerRoomClear = 5;

        [Header("Events")]
        public UnityEvent<int> onScrapChanged;
        public UnityEvent<int> onScrapSpent;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Add scrap and notify listeners.
        /// </summary>
        public void AddScrap(int amount)
        {
            if (amount <= 0) return;
            
            scrap += amount;
            onScrapChanged?.Invoke(scrap);
            
            // Update HUD if it exists
            var hud = Object.FindAnyObjectByType<HUD>();
            hud?.UpdateScrap(scrap);
        }

        /// <summary>
        /// Add scrap from enemy kill.
        /// </summary>
        public void AddScrapFromEnemy()
        {
            AddScrap(scrapPerEnemy);
        }

        /// <summary>
        /// Add scrap from chest pickup.
        /// </summary>
        public void AddScrapFromChest()
        {
            AddScrap(scrapPerChest);
        }

        /// <summary>
        /// Add scrap from room completion.
        /// </summary>
        public void AddScrapFromRoomClear()
        {
            AddScrap(scrapPerRoomClear);
        }

        /// <summary>
        /// Attempt to spend scrap. Returns true if successful.
        /// </summary>
        public bool SpendScrap(int amount)
        {
            if (amount <= 0) return false;
            
            if (scrap >= amount)
            {
                scrap -= amount;
                onScrapSpent?.Invoke(amount);
                
                // Update HUD if it exists
                var hud = Object.FindAnyObjectByType<HUD>();
                hud?.UpdateScrap(scrap);
                
                return true;
            }
            return false;
        }

        /// <summary>
        /// Check if player can afford a cost.
        /// </summary>
        public bool CanAfford(int amount)
        {
            return scrap >= amount;
        }

        /// <summary>
        /// Reset scrap (new game).
        /// </summary>
        public void ResetScrap()
        {
            scrap = 0;
            onScrapChanged?.Invoke(scrap);
        }

        /// <summary>
        /// Sync scrap from meta progression (on load).
        /// </summary>
        public void SyncFromMeta(int metaScrap)
        {
            scrap = metaScrap;
            onScrapChanged?.Invoke(scrap);
        }

        /// <summary>
        /// Transfer scrap to meta on run end.
        /// </summary>
        public int TransferToMeta()
        {
            int earned = scrap;
            scrap = 0;
            onScrapChanged?.Invoke(scrap);
            return earned;
        }
    }
}
