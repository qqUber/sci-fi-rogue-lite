namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Interface for objects that can be interacted with by the player.
    /// Implemented by NPCs, items, doors, and other interactable objects.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Called when the player interacts with this object.
        /// </summary>
        /// <param name="player">The player performing the interaction</param>
        void OnInteract(Player.PlayerCharacter player);

        /// <summary>
        /// Check if the player can currently interact with this object.
        /// Used to validate distance, state, or other conditions.
        /// </summary>
        /// <param name="player">The player attempting to interact</param>
        /// <returns>True if interaction is allowed, false otherwise</returns>
        bool CanInteract(Player.PlayerCharacter player);
    }
}
