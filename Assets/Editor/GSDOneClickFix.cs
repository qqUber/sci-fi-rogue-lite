#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Data;

namespace SciFiRogueLiteEditorTools
{
    public static class GSDOneClickFix
    {
        [MenuItem("GSD Tools/ONE-CLICK FIX - Just Assign References", false, 0)]
        public static void OneClickFix()
        {
            Debug.Log("=== GSD ONE-CLICK FIX ===");
            
            Scene scene = EditorSceneManager.GetActiveScene();
            
            // Fix EnemyManager references
            EnemyManager em = Object.FindAnyObjectByType<EnemyManager>();
            if (em != null)
            {
                em.fastWeakPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FastWeakEnemy.prefab");
                em.slowStrongPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SlowStrongEnemy.prefab");
                em.rangedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/RangedEnemy.prefab");
                
                if (em.fastWeakPrefab == null)
                    em.fastWeakPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FastWeak.prefab");
                if (em.slowStrongPrefab == null)
                    em.slowStrongPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SlowStrong.prefab");
                if (em.rangedPrefab == null)
                    em.rangedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Ranged.prefab");
                
                EditorUtility.SetDirty(em);
                Debug.Log($"[Fixed] EnemyManager: fastWeak={em.fastWeakPrefab != null}, slowStrong={em.slowStrongPrefab != null}, ranged={em.rangedPrefab != null}");
            }
            else
            {
                Debug.LogWarning("[Warning] EnemyManager not found in scene!");
            }
            
            // Fix WaveManager
            WaveManager wm = Object.FindAnyObjectByType<WaveManager>();
            if (wm != null && wm.waveConfig == null)
            {
                wm.waveConfig = AssetDatabase.LoadAssetAtPath<WaveConfig>("Assets/Data/WaveConfig_Prototype.asset");
                EditorUtility.SetDirty(wm);
                Debug.Log($"[Fixed] WaveManager: waveConfig={wm.waveConfig != null}");
            }
            
            // Fix Player in scene
            PlayerController pc = Object.FindAnyObjectByType<PlayerController>();
            if (pc != null)
            {
                if (pc.weaponData == null || pc.weaponData.Length == 0)
                {
                    WeaponData blaster = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
                    if (blaster != null)
                    {
                        pc.weaponData = new WeaponData[] { blaster };
                        EditorUtility.SetDirty(pc);
                        Debug.Log("[Fixed] PlayerController: assigned BasicBlaster weapon");
                    }
                }
                else
                {
                    Debug.Log($"[OK] PlayerController has {pc.weaponData.Length} weapon(s)");
                }
            }
            
            // Fix EventSystem
            EventSystem es = Object.FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                es = esObj.AddComponent<EventSystem>();
                
                var inputSystemAssembly = System.AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "Unity.InputSystem");
                if (inputSystemAssembly != null)
                {
                    var moduleType = inputSystemAssembly.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
                    if (moduleType != null)
                        esObj.AddComponent(moduleType);
                }
                Debug.Log("[Fixed] Created EventSystem");
            }
            
            // Ensure projectile assigned to weapon
            WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
            GameObject projectile = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectiles/BasicProjectile.prefab");
            if (weapon != null && projectile != null && weapon.projectilePrefab == null)
            {
                weapon.projectilePrefab = projectile;
                EditorUtility.SetDirty(weapon);
                Debug.Log("[Fixed] BasicBlaster: assigned projectile prefab");
            }
            
            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log("=== FIX COMPLETE ===");
            Debug.Log("Press PLAY to test. Controls: WASD + Mouse Aim + Left Click");
        }
        
        [MenuItem("GSD Tools/Diagnose - Show What's Wrong", false, 50)]
        public static void Diagnose()
        {
            Debug.Log("=== DIAGNOSIS ===");
            
            EnemyManager em = Object.FindAnyObjectByType<EnemyManager>();
            if (em == null)
                Debug.LogError("[MISSING] EnemyManager not in scene!");
            else
            {
                if (em.fastWeakPrefab == null) Debug.LogError("[NULL] EnemyManager.fastWeakPrefab");
                else Debug.Log($"[OK] fastWeakPrefab: {em.fastWeakPrefab.name}");
                
                if (em.slowStrongPrefab == null) Debug.LogError("[NULL] EnemyManager.slowStrongPrefab");
                else Debug.Log($"[OK] slowStrongPrefab: {em.slowStrongPrefab.name}");
                
                if (em.rangedPrefab == null) Debug.LogError("[NULL] EnemyManager.rangedPrefab");
                else Debug.Log($"[OK] rangedPrefab: {em.rangedPrefab.name}");
            }
            
            WaveManager wm = Object.FindAnyObjectByType<WaveManager>();
            if (wm == null)
                Debug.LogError("[MISSING] WaveManager not in scene!");
            else if (wm.waveConfig == null)
                Debug.LogError("[NULL] WaveManager.waveConfig");
            else
                Debug.Log($"[OK] waveConfig: {wm.waveConfig.name}");
            
            PlayerController pc = Object.FindAnyObjectByType<PlayerController>();
            if (pc == null)
                Debug.LogError("[MISSING] PlayerController not in scene!");
            else if (pc.weaponData == null || pc.weaponData.Length == 0)
                Debug.LogError("[NULL] PlayerController.weaponData is empty!");
            else
                Debug.Log($"[OK] weaponData: {pc.weaponData.Length} weapon(s)");
            
            WeaponData weapon = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
            if (weapon == null)
                Debug.LogError("[MISSING] Assets/Data/Weapons/BasicBlaster.asset");
            else if (weapon.projectilePrefab == null)
                Debug.LogError("[NULL] BasicBlaster.projectilePrefab");
            else
                Debug.Log($"[OK] BasicBlaster has projectile: {weapon.projectilePrefab.name}");
            
            EventSystem es = Object.FindAnyObjectByType<EventSystem>();
            if (es == null)
                Debug.LogError("[MISSING] EventSystem not in scene!");
            else
                Debug.Log($"[OK] EventSystem: {es.name}");
            
            Debug.Log("=== END DIAGNOSIS ===");
        }
    }
}
#endif
