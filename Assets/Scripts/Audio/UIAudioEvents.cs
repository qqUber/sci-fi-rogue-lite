using UnityEngine;
using SciFiRogueLite.Audio;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// UI audio event handler for wiring UI sounds to button events.
    /// Per D-21: Minimal sounds - subtle clicks for navigation, confirm for actions.
    /// Usage: Add to EventSystem or Canvas, call PlayClick() from button navigation events.
    /// </summary>
    public class UIAudioEvents : MonoBehaviour
    {
        /// <summary>
        /// Play click sound for UI navigation events.
        /// Call this from Button navigation events.
        /// </summary>
        public void PlayClick()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUIClick();
            }
        }

        /// <summary>
        /// Play confirm sound for action confirmations.
        /// Call this from Button submit events.
        /// </summary>
        public void PlayConfirm()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUIConfirm();
            }
        }

        /// <summary>
        /// Play cancel sound for back/cancel actions.
        /// Call this from Button cancel events.
        /// </summary>
        public void PlayCancel()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUICancel();
            }
        }
    }
}
