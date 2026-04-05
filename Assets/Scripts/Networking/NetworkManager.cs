using UnityEngine;
using Unity.Netcode;

namespace SciFiRogueLite.Networking
{
    /// <summary>
    /// Network manager for multiplayer co-op support.
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        public bool IsHost { get; private set; }
        public bool IsClient { get; private set; }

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
        /// Start hosting a game session.
        /// </summary>
        public void StartHost()
        {
            Unity.Netcode.NetworkManager.Singleton.StartHost();
            IsHost = true;
            IsClient = true;
            Debug.Log("Host started successfully");
        }

        /// <summary>
        /// Start client and connect to host.
        /// </summary>
        public void StartClient()
        {
            Unity.Netcode.NetworkManager.Singleton.StartClient();
            IsClient = true;
            Debug.Log("Client started successfully");
        }

        /// <summary>
        /// Disconnect from the current session.
        /// </summary>
        public void Disconnect()
        {
            if (Unity.Netcode.NetworkManager.Singleton.IsServer)
            {
                Unity.Netcode.NetworkManager.Singleton.Shutdown();
            }
            else if (Unity.Netcode.NetworkManager.Singleton.IsClient)
            {
                Unity.Netcode.NetworkManager.Singleton.Shutdown();
            }

            IsHost = false;
            IsClient = false;
        }
    }
}