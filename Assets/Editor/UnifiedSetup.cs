#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Core;
using SciFiRogueLite.Data;
using SciFiRogueLite.Generation;

namespace SciFiRogueLiteEditorTools
{
    /// <summary>
    /// ONE unified setup tool - replaces all other GSD Tools.
    /// Use: GSD Tools → COMPLETE SETUP (One Click)
    /// </summary>
    public static class UnifiedSetup
    {
        [MenuItem("GSD Tools/★ COMPLETE SETUP (One Click)", false, 0)]
        public static void CompleteSetup()
        {
            Debug.Log("╔════════════════════════════════════════╗");
            Debug.Log("║   UNIFIED SETUP - Starting...         ║");
            Debug.Log("╚════════════════════════════════════════╝");

            Scene scene = EditorSceneManager.GetActiveScene();

            // 1. Generate Dungeon
            GenerateDungeon();

            // 2. Setup Camera with background
            SetupCamera();

            // 3. Setup Player
            SetupPlayer();

            // 4. Setup Managers
            SetupManagers();

            // 5. Setup EventSystem
            EnsureEventSystem();

            // Save
            EditorSceneManager.MarkSceneDirty(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("╔════════════════════════════════════════╗");
            Debug.Log("║   SETUP COMPLETE!                     ║");
            Debug.Log("║   Controls: WASD + Mouse Aim + Click  ║");
            Debug.Log("╚════════════════════════════════════════╝");
        }

        private static void GenerateDungeon()
        {
            // Remove old dungeon if exists
            GameObject oldDungeon = GameObject.Find("Dungeon");
            if (oldDungeon != null)
            {
                UnityEngine.Object.DestroyImmediate(oldDungeon);
            }

            // Create generator
            GameObject genObj = new GameObject("DungeonGenerator");
            SimpleDungeonGenerator generator = genObj.AddComponent<SimpleDungeonGenerator>();
            generator.roomCount = 8;
            generator.Generate(0);

            Debug.Log("[Dungeon] Generated procedural dungeon with 8 rooms");
        }

        private static void SetupCamera()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
                Debug.Log("[Camera] Created Main Camera");
            }

            mainCam.orthographic = true;
            mainCam.orthographicSize = 10f;
            mainCam.backgroundColor = new Color(0.02f, 0.02f, 0.05f); // Dark space background
            mainCam.transform.position = new Vector3(0, 0, -10f);

            // Add CameraFollow if missing
            CameraFollow cf = mainCam.GetComponent<CameraFollow>();
            if (cf == null)
            {
                cf = mainCam.gameObject.AddComponent<CameraFollow>();
                Debug.Log("[Camera] Added CameraFollow");
            }

            // Find player and assign to camera
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && cf.target == null)
            {
                cf.target = player.transform;
                Debug.Log("[Camera] Assigned player as camera target");
            }

            EditorUtility.SetDirty(mainCam);
        }

        private static void SetupPlayer()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerController pc = null;

            if (player == null)
            {
                // Create player from prefab
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Characters/Player.prefab");
                if (prefab != null)
                {
                    player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                    player.transform.position = Vector3.zero;
                    Debug.Log("[Player] Spawned from prefab");
                }
                else
                {
                    // Create basic player
                    player = CreateBasicPlayer();
                    Debug.Log("[Player] Created basic player (no prefab)");
                }
            }

            pc = player.GetComponent<PlayerController>();
            if (pc == null)
            {
                pc = player.AddComponent<PlayerController>();
            }

            // Ensure Rigidbody2D
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = player.AddComponent<Rigidbody2D>();
            }
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 0f; // No drag - smooth movement!

            // Ensure collider
            CircleCollider2D col = player.GetComponent<CircleCollider2D>();
            if (col == null)
            {
                col = player.AddComponent<CircleCollider2D>();
                col.radius = 0.5f;
            }

            // Ensure visual
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
            {
                sr = player.GetComponent<SpriteRenderer>();
                if (sr == null) sr = player.AddComponent<SpriteRenderer>();
                sr.sprite = CreateCircleSprite(Color.green, 32);
                sr.sortingOrder = 10;
            }

            // Assign weapon if missing
            if (pc.weaponData == null || pc.weaponData.Length == 0)
            {
                WeaponData blaster = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
                if (blaster != null)
                {
                    pc.weaponData = new WeaponData[] { blaster };
                    Debug.Log("[Player] Assigned BasicBlaster weapon");
                }
            }

            EditorUtility.SetDirty(player);
        }

        private static GameObject CreateBasicPlayer()
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = Vector3.zero;

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            player.AddComponent<PlayerController>();

            SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.green, 32);
            sr.sortingOrder = 10;

            return player;
        }

        private static void SetupManagers()
        {
            // GameBootstrap
            GameBootstrap bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            if (bootstrap == null)
            {
                GameObject bootstrapObj = new GameObject("GameBootstrap");
                bootstrap = bootstrapObj.AddComponent<GameBootstrap>();
                Debug.Log("[Managers] Created GameBootstrap");
            }

            // EnemyManager
            EnemyManager enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            if (enemyManager == null)
            {
                GameObject managerObj = new GameObject("EnemyManager");
                enemyManager = managerObj.AddComponent<EnemyManager>();
                Debug.Log("[Managers] Created EnemyManager");
            }

            // Assign prefabs to EnemyManager
            AssignPrefabIfMissing(enemyManager, "fastWeakPrefab", "Assets/Prefabs/Enemies/FastWeakEnemy.prefab");
            AssignPrefabIfMissing(enemyManager, "slowStrongPrefab", "Assets/Prefabs/Enemies/SlowStrongEnemy.prefab");
            AssignPrefabIfMissing(enemyManager, "rangedPrefab", "Assets/Prefabs/Enemies/RangedEnemy.prefab");

            EditorUtility.SetDirty(enemyManager);

            // WaveManager
            WaveManager waveManager = Object.FindAnyObjectByType<WaveManager>();
            if (waveManager == null)
            {
                GameObject waveObj = new GameObject("WaveManager");
                waveManager = waveObj.AddComponent<WaveManager>();
                Debug.Log("[Managers] Created WaveManager");
            }

            // Assign WaveConfig
            if (waveManager.waveConfig == null)
            {
                WaveConfig config = AssetDatabase.LoadAssetAtPath<WaveConfig>("Assets/Data/WaveConfig_Prototype.asset");
                if (config == null)
                {
                    config = WaveConfig.CreateDefault();
                    AssetDatabase.CreateAsset(config, "Assets/Data/WaveConfig_Prototype.asset");
                    Debug.Log("[Managers] Created default WaveConfig");
                }
                waveManager.waveConfig = config;
            }

            // Ensure WaveSpawner
            WaveSpawner spawner = waveManager.GetComponent<WaveSpawner>();
            if (spawner == null)
            {
                spawner = waveManager.gameObject.AddComponent<WaveSpawner>();
            }
            if (spawner.enemyManager == null)
            {
                spawner.enemyManager = enemyManager;
            }

            EditorUtility.SetDirty(waveManager);
        }

        private static void CreateArenaFloor()
        {
            // Find or create arena floor
            GameObject floor = GameObject.Find("ArenaFloor");
            if (floor == null)
            {
                floor = new GameObject("ArenaFloor");
                floor.transform.position = Vector3.zero;
                floor.transform.localScale = new Vector3(30f, 30f, 1f);

                SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
                sr.sprite = CreateSquareSprite(new Color(0.1f, 0.1f, 0.15f));
                sr.sortingOrder = -100; // Behind everything
                sr.color = new Color(0.08f, 0.08f, 0.12f);

                Debug.Log("[Arena] Created arena floor (30x30 units)");
            }
        }

        private static void EnsureEventSystem()
        {
            EventSystem es = Object.FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                GameObject esObj = new GameObject("EventSystem");
                es = esObj.AddComponent<EventSystem>();

                // Try to add InputSystemUIInputModule
                var inputSystemAssembly = System.AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "Unity.InputSystem");
                if (inputSystemAssembly != null)
                {
                    var moduleType = inputSystemAssembly.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
                    if (moduleType != null)
                    {
                        esObj.AddComponent(moduleType);
                        Debug.Log("[EventSystem] Added InputSystemUIInputModule");
                    }
                }

                Debug.Log("[EventSystem] Created EventSystem");
            }
        }

        private static void AssignPrefabIfMissing(Object target, string fieldName, string prefabPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"[Setup] Prefab not found: {prefabPath}");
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
                    Debug.Log($"[Setup] Assigned {fieldName} = {prefab.name}");
                }
            }
        }

        private static Sprite CreateCircleSprite(Color color, int size)
        {
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f - 1;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    pixels[y * size + x] = dist <= radius ? color : Color.clear;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static Sprite CreateSquareSprite(Color color)
        {
            int size = 64;
            Texture2D tex = new Texture2D(size, size);
            Color[] pixels = new Color[size * size];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        [MenuItem("GSD Tools/Diagnose Current Scene", false, 100)]
        public static void Diagnose()
        {
            Debug.Log("╔════════════════════════════════════════╗");
            Debug.Log("║   DIAGNOSIS - Checking scene...       ║");
            Debug.Log("╚════════════════════════════════════════╝");

            // Player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("❌ PLAYER: Missing!");
            }
            else
            {
                PlayerController pc = player.GetComponent<PlayerController>();
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

                Debug.Log($"✓ PLAYER: {player.name}");
                Debug.Log($"  - Position: {player.transform.position}");
                Debug.Log($"  - PlayerController: {(pc != null ? "Yes" : "MISSING")}");
                Debug.Log($"  - Rigidbody2D: {(rb != null ? $"Yes (drag={rb.linearDamping})" : "MISSING")}");
                Debug.Log($"  - SpriteRenderer: {(sr != null && sr.sprite != null ? "Yes" : "MISSING")}");
                
                if (pc != null)
                {
                    Debug.Log($"  - Input Source: {(pc.inputSource != null ? pc.inputSource.GetType().Name : "null")}");
                    Debug.Log($"  - Weapons: {(pc.weaponData != null ? pc.weaponData.Length.ToString() : "0")}");
                }
            }

            // Camera
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                Debug.LogError("❌ CAMERA: Missing!");
            }
            else
            {
                CameraFollow cf = mainCam.GetComponent<CameraFollow>();
                Debug.Log($"✓ CAMERA: {mainCam.name}");
                Debug.Log($"  - Orthographic: {mainCam.orthographic} (size={mainCam.orthographicSize})");
                Debug.Log($"  - Position: {mainCam.transform.position}");
                Debug.Log($"  - CameraFollow: {(cf != null ? $"Yes (target={cf.target})" : "MISSING")}");
            }

            // Managers
            EnemyManager em = Object.FindAnyObjectByType<EnemyManager>();
            WaveManager wm = Object.FindAnyObjectByType<WaveManager>();
            GameBootstrap gb = Object.FindAnyObjectByType<GameBootstrap>();

            Debug.Log($"✓ EnemyManager: {(em != null ? "Yes" : "MISSING")}");
            if (em != null)
            {
                Debug.Log($"  - fastWeakPrefab: {em.fastWeakPrefab}");
                Debug.Log($"  - slowStrongPrefab: {em.slowStrongPrefab}");
                Debug.Log($"  - rangedPrefab: {em.rangedPrefab}");
            }

            Debug.Log($"✓ WaveManager: {(wm != null ? "Yes" : "MISSING")}");
            if (wm != null)
            {
                Debug.Log($"  - waveConfig: {wm.waveConfig}");
                Debug.Log($"  - CurrentWave: {wm.CurrentWave}");
                Debug.Log($"  - State: {wm.State}");
            }

            Debug.Log($"✓ GameBootstrap: {(gb != null ? "Yes" : "MISSING")}");

            // Arena Floor
            GameObject floor = GameObject.Find("ArenaFloor");
            Debug.Log($"✓ ArenaFloor: {(floor != null ? "Yes" : "MISSING - run Complete Setup")}");

            Debug.Log("╚════════════════════════════════════════╝");
        }
    }
}
#endif
