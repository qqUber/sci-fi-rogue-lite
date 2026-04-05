using UnityEngine;
using Steamworks;

namespace SciFiRogueLite.Steam
{
    /// <summary>
    /// Steam platform integration manager.
    /// </summary>
    public class SteamManager : MonoBehaviour
    {
        public static bool IsInitialized { get; private set; }

        protected virtual void Awake()
        {
            if (!Packsize.Test()) 
            {
                Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.");
            }

            if (!DllCheck.Test()) 
            {
                Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.");
            }

            try
            {
                IsInitialized = SteamAPI.Init();
                if (!IsInitialized)
                {
                    Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed.");
                    return;
                }
            }
            catch (System.DllNotFoundException e)
            {
                Debug.LogError("[Steamworks.NET] Could not load Steamworks native library: " + e);
                IsInitialized = false;
                return;
            }

            Debug.Log("Steamworks initialized successfully");
        }

        protected virtual void Update()
        {
            if (IsInitialized)
            {
                SteamAPI.RunCallbacks();
            }
        }

        protected virtual void OnDestroy()
        {
            if (IsInitialized)
            {
                SteamAPI.Shutdown();
            }
        }
    }
}