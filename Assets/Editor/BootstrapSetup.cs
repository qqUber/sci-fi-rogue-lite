#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using SciFiRogueLite.Core;
using SciFiRogueLite.Combat;

namespace SciFiRogueLiteEditorTools
{
    public static class BootstrapSetup
    {
        [MenuItem("GSD Tools/Setup Game Bootstrap")]
        public static void SetupBootstrap()
        {
            Debug.Log("=== Setting up Game Bootstrap ===");

            GameBootstrap bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            if (bootstrap == null)
            {
                GameObject bootstrapObj = new GameObject("GameBootstrap");
                bootstrap = bootstrapObj.AddComponent<GameBootstrap>();
                Debug.Log("[OK] Created GameBootstrap");
            }
            else
            {
                Debug.Log("[OK] GameBootstrap already exists");
            }

            EnemyManager enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            if (enemyManager == null)
            {
                GameObject managerObj = new GameObject("EnemyManager");
                enemyManager = managerObj.AddComponent<EnemyManager>();
                Debug.Log("[OK] Created EnemyManager");
            }
            else
            {
                Debug.Log("[OK] EnemyManager exists");
            }

            AssignPrefabIfMissing(enemyManager, "fastWeakPrefab", "Assets/Prefabs/Enemies/FastWeakEnemy.prefab");
            AssignPrefabIfMissing(enemyManager, "slowStrongPrefab", "Assets/Prefabs/Enemies/SlowStrongEnemy.prefab");
            AssignPrefabIfMissing(enemyManager, "rangedPrefab", "Assets/Prefabs/Enemies/RangedEnemy.prefab");

            EditorUtility.SetDirty(enemyManager);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();

            Debug.Log("=== Bootstrap Setup Complete ===");
            Debug.Log("Press PLAY - GameBootstrap will auto-spawn player and start waves!");
        }

        private static void AssignPrefabIfMissing(Object target, string fieldName, string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[Warning] Prefab not found: {prefabPath}");
                return;
            }

            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (field != null)
            {
                object currentValue = field.GetValue(target);
                if (currentValue == null)
                {
                    field.SetValue(target, prefab);
                    Debug.Log($"[OK] Assigned {fieldName} = {prefab.name}");
                }
                else
                {
                    Debug.Log($"[OK] {fieldName} already assigned: {prefab.name}");
                }
            }
        }
    }
}
#endif
