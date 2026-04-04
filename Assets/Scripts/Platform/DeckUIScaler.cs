using UnityEngine;

namespace SciFiRogueLite.Platform
{
    /// <summary>
    /// UI scaling and touch controls for Steam Deck.
    /// </summary>
    public class DeckUIScaler : MonoBehaviour
    {
        [Header("Scaling Settings")]
        public float uiScaleFactor = 1.2f;
        public float touchTargetSize = 48f;

        private void Awake()
        {
            if (SteamDeckOptimizer.IsRunningOnSteamDeck())
            {
                // Apply UI scaling for Deck display
                var canvasScaler = GetComponent<UnityEngine.UI.CanvasScaler>();
                if (canvasScaler != null)
                {
                    canvasScaler.scaleFactor *= uiScaleFactor;
                }
            }
        }
    }
}