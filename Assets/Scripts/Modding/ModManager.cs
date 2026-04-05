using UnityEngine;
using System.Collections.Generic;

namespace SciFiRogueLite.Modding
{
    /// <summary>
    /// Mod manager for loading and managing game mods.
    /// </summary>
    public class ModManager : MonoBehaviour
    {
        public static ModManager Instance { get; private set; }

        public List<Mod> loadedMods = new List<Mod>();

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
        /// Load all installed mods.
        /// </summary>
        public void LoadAllMods()
        {
            string modsPath = System.IO.Path.Combine(Application.persistentDataPath, "Mods");
            if (!System.IO.Directory.Exists(modsPath))
            {
                System.IO.Directory.CreateDirectory(modsPath);
                return;
            }

            string[] modDirectories = System.IO.Directory.GetDirectories(modsPath);
            foreach (string modDirectory in modDirectories)
            {
                LoadMod(modDirectory);
            }

            Debug.Log($"Loaded {loadedMods.Count} mods successfully");
        }

        /// <summary>
        /// Load a specific mod from directory.
        /// </summary>
        public void LoadMod(string modDirectory)
        {
            string manifestPath = System.IO.Path.Combine(modDirectory, "mod.json");
            if (!System.IO.File.Exists(manifestPath))
            {
                Debug.LogWarning($"Mod manifest not found at: {manifestPath}");
                return;
            }

            string manifestJson = System.IO.File.ReadAllText(manifestPath);
            Mod manifest = JsonUtility.FromJson<Mod>(manifestJson);
            loadedMods.Add(manifest);
            Debug.Log($"Loaded mod: {manifest.name} v{manifest.version}");
        }
    }

    /// <summary>
    /// Mod manifest structure.
    /// </summary>
    [System.Serializable]
    public class Mod
    {
        public string name;
        public string version;
        public string author;
        public string description;
        public string[] dependencies;
    }
}