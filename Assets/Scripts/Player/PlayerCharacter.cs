using UnityEngine;

namespace SciFiRogueLite.Player
{
    /// <summary>
    /// Player character component for identity and basic state.
    /// Used as reference type for interaction system.
    /// </summary>
    public class PlayerCharacter : MonoBehaviour
    {
        [Header("Player Identity")]
        [SerializeField] private string playerName = "Player";
        
        /// <summary>
        /// Player's display name.
        /// </summary>
        public string PlayerName => playerName;
        
        /// <summary>
        /// Reference to the player controller component.
        /// </summary>
        public Combat.PlayerController Controller { get; private set; }
        
        /// <summary>
        /// Reference to the player stats component.
        /// </summary>
        public Combat.PlayerStats Stats { get; private set; }

        private void Awake()
        {
            Controller = GetComponent<Combat.PlayerController>();
            Stats = GetComponent<Combat.PlayerStats>();
        }

        /// <summary>
        /// Get the player's current position.
        /// </summary>
        public Vector3 Position => transform.position;
    }
}
