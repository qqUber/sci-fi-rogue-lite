// Editor script to help set up prototype scene
// Run from Unity menu: GSD Tools > Setup Prototype Scene
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using SciFiRogueLite.Progression;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Combat;

namespace SciFiRogueLite.Editor
{
    public class PrototypeSceneSetup : EditorWindow
    {
        [MenuItem("GSD Tools/Setup Prototype Scene")]
        public static void SetupScene()
        {
            // Create Managers empty object
            GameObject managers = new GameObject("GlobalManagers");
            
            // Add singleton managers
            AddManager<SaveManager>(managers, "SaveManager");
            AddManager<ProgressionManager>(managers, "ProgressionManager");
            AddManager<WaveManager>(managers, "WaveManager");
            AddManager<CurrencySystem>(managers, "CurrencySystem");
            AddManager<PerformanceMonitor>(managers, "PerformanceMonitor");
            
            // Find or create EnemyManager
            EnemyManager enemyManager = FindAnyObjectByType<EnemyManager>();
            if (enemyManager == null)
            {
                GameObject enemyMgr = new GameObject("EnemyManager");
                enemyManager = enemyMgr.AddComponent<EnemyManager>();
                Debug.Log("[PrototypeSceneSetup] Added EnemyManager - assign prefabs in Inspector");
            }
            
            // Find or create WaveSpawner
            WaveSpawner waveSpawner = FindAnyObjectByType<WaveSpawner>();
            if (waveSpawner == null)
            {
                GameObject spawner = new GameObject("WaveSpawner");
                waveSpawner = spawner.AddComponent<WaveSpawner>();
                Debug.Log("[PrototypeSceneSetup] Added WaveSpawner - configure in Inspector");
            }
            
            // Ensure Player exists
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("[PrototypeSceneSetup] No Player found - create Player prefab or spawn one");
            }
            
            // Load configs
            LoadConfigs();
            
            Debug.Log("[PrototypeSceneSetup] Scene setup complete!");
            Debug.Log("[PrototypeSceneSetup] Next steps: 1) Create prefabs in Assets/Prefabs/ 2) Assign to managers 3) Assign configs");
        }
        
        private static void AddManager<T>(GameObject parent, string name) where T : MonoBehaviour
        {
            T existing = FindAnyObjectByType<T>();
            if (existing != null)
            {
                Debug.Log($"[PrototypeSceneSetup] {name} already exists");
                return;
            }
            
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent.transform);
            obj.AddComponent<T>();
        }
        
        private static void LoadConfigs()
        {
            // Try to find and assign WaveConfig
            string[] guids = AssetDatabase.FindAssets("t:WaveConfig");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                WaveConfig config = AssetDatabase.LoadAssetAtPath<WaveConfig>(path);
                WaveManager wm = FindAnyObjectByType<WaveManager>();
                if (wm != null) wm.waveConfig = config;
                Debug.Log($"[PrototypeSceneSetup] Loaded WaveConfig: {config.name}");
            }
            else
            {
                Debug.LogWarning("[PrototypeSceneSetup] No WaveConfig found - create via GSD Tools > Create Prototype Configs");
            }
        }
    }
}