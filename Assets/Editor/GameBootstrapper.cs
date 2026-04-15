#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Data;
using TMPro;
using Object = UnityEngine.Object;

namespace SciFiRogueLiteEditorTools
{
    public static class GameBootstrapper
    {
        [MenuItem("Tools/Bootstrap Full Game")]
        public static void BootstrapFullGame()
        {
            Debug.Log("[GameBootstrapper] Starting full game bootstrap...");

            CreateDirectories();
            CreateWeaponDataAssets();
            var playerPrefab = CreatePlayerPrefab();
            var enemyPrefabs = CreateEnemyPrefabs();
            SetupSceneWithPrefabs(playerPrefab, enemyPrefabs);
            CreateUI();

            AssetDatabase.SaveAssets();
            Debug.Log("[GameBootstrapper] Full game bootstrap COMPLETE!");
            Debug.Log("[GameBootstrapper] Press Play to test!");
        }

        private static void CreateDirectories()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Characters"))
            {
                AssetDatabase.CreateFolder("Assets/Prefabs", "Characters");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Enemies"))
            {
                AssetDatabase.CreateFolder("Assets/Prefabs", "Enemies");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Environment"))
            {
                AssetDatabase.CreateFolder("Assets/Prefabs", "Environment");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Data"))
            {
                AssetDatabase.CreateFolder("Assets", "Data");
            }
            if (!AssetDatabase.IsValidFolder("Assets/Data/Weapons"))
            {
                AssetDatabase.CreateFolder("Assets/Data", "Weapons");
            }

            AssetDatabase.Refresh();
        }

        private static void CreateWeaponDataAssets()
        {
            EnsureDirectory("Assets/Data/Weapons");
            
            var existing = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
            if (existing != null) return;
            
            WeaponData blaster = ScriptableObject.CreateInstance<WeaponData>();
            blaster.weaponName = "Basic Blaster";
            blaster.element = WeaponElement.Physical;
            blaster.cooldown = 0.25f;
            blaster.damage = 15f;
            blaster.maxAmmo = 0;
            blaster.projectileSpeed = 18f;
            blaster.projectileCount = 1;
            blaster.range = 15f;
            blaster.maxModSlots = 2;
            blaster.modSlots = new ModSlot[0];
            
            AssetDatabase.CreateAsset(blaster, "Assets/Data/Weapons/BasicBlaster.asset");
            AssetDatabase.SaveAssets();
        }
        
        private static void EnsureDirectory(string path)
        {
            string[] parts = path.Split('/');
            string current = "Assets";
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static GameObject CreatePlayerPrefab()
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";

            SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
            sr.color = new Color(0.35f, 0.95f, 1f);
            sr.sortingOrder = 10;

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            HitDetection hd = player.AddComponent<HitDetection>();
            hd.maxHealth = 150;
            hd.currentHealth = 150;
            hd.isPlayer = true;
            hd.invincibilityFrames = 0.5f;

            PlayerController pc = player.AddComponent<PlayerController>();
            pc.moveSpeed = 5f;
            pc.currentWeaponIndex = 0;

            WeaponData defaultWeapon = AssetDatabase.LoadAssetAtPath<WeaponData>("Assets/Data/Weapons/BasicBlaster.asset");
            if (defaultWeapon != null)
            {
                pc.weaponData = new WeaponData[] { defaultWeapon };
            }

            string path = "Assets/Prefabs/Characters/Player.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(player, path);

            Object.DestroyImmediate(player);

            Debug.Log("[GameBootstrapper] Created Player prefab with WeaponData");
            return prefab;
        }

        private static GameObject[] CreateEnemyPrefabs()
        {
            var prefabs = new GameObject[3];

            prefabs[0] = CreateEnemyPrefab("FastWeak", new Color(1f, 0.4f, 0.3f), 30f, 6f, 5f);
            prefabs[1] = CreateEnemyPrefab("SlowStrong", new Color(0.9f, 0.6f, 0.2f), 110f, 14f, 2.2f);
            prefabs[2] = CreateEnemyPrefab("Ranged", new Color(0.5f, 0.8f, 1f), 50f, 8f, 3.5f);

            return prefabs;
        }

        private static GameObject CreateEnemyPrefab(string name, Color color, float health, float damage, float speed)
        {
            GameObject enemy = new GameObject(name);
            enemy.layer = LayerMask.NameToLayer("Enemy");
            if (enemy.layer == 0) enemy.layer = LayerMask.NameToLayer("Default");

            SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
            sr.color = color;
            sr.sortingOrder = 5;

            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;

            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            HitDetection hd = enemy.AddComponent<HitDetection>();
            hd.maxHealth = health;
            hd.currentHealth = health;
            hd.isPlayer = false;

            EnemyAI ai = enemy.AddComponent<EnemyAI>();
            ai.maxHealth = health;
            ai.damage = damage;
            ai.moveSpeed = speed;
            ai.attackCooldown = 1.5f;

            if (name == "Ranged")
            {
                ai.archetype = EnemyArchetype.Ranged;
                ai.rangedAttackRange = 8f;
                ai.projectileSpeed = 10f;
            }
            else if (name == "FastWeak")
            {
                ai.archetype = EnemyArchetype.FastWeak;
            }
            else
            {
                ai.archetype = EnemyArchetype.SlowStrong;
            }

            string path = "Assets/Prefabs/Enemies/" + name + ".prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemy, path);
            Object.DestroyImmediate(enemy);
            Debug.Log("[GameBootstrapper] Created " + name + " enemy prefab");
            return prefab;
        }

        private static void SetupSceneWithPrefabs(GameObject playerPrefab, GameObject[] enemyPrefabs)
        {
            Scene scene = SceneManager.GetActiveScene();
            GameObject[] rootObjs = scene.GetRootGameObjects();
            
            GameObject managers = null;
            foreach (var obj in rootObjs)
            {
                if (obj.name == "GlobalManagers")
                {
                    managers = obj;
                    break;
                }
            }
            
            if (managers == null)
            {
                managers = new GameObject("GlobalManagers");
            }

            // Setup EnemyManager
            EnemyManager em = managers.GetComponent<EnemyManager>();
            if (em == null) em = managers.AddComponent<EnemyManager>();
            em.fastWeakPrefab = enemyPrefabs[0];
            em.slowStrongPrefab = enemyPrefabs[1];
            em.rangedPrefab = enemyPrefabs[2];

            // Setup WaveManager
            WaveManager wm = managers.GetComponent<WaveManager>();
            if (wm == null) wm = managers.AddComponent<WaveManager>();
            wm.waveConfig = WaveConfig.CreateDefault();

            // Add other managers
            if (managers.GetComponent<CombatFeedbackFX>() == null)
                managers.AddComponent<CombatFeedbackFX>();

            // Find or create EnemySpawner
            EnemySpawner spawner = Object.FindAnyObjectByType<EnemySpawner>();
            if (spawner == null)
            {
                GameObject spawnerObj = new GameObject("EnemySpawner");
                spawner = spawnerObj.AddComponent<EnemySpawner>();
            }
            spawner.enemyPrefabs = new System.Collections.Generic.List<GameObject>(enemyPrefabs);

            // Spawn player
            GameObject player = Object.FindAnyObjectByType<PlayerController>()?.gameObject;
            if (player == null)
            {
                player = PrefabUtility.InstantiatePrefab(playerPrefab) as GameObject;
                player.transform.position = Vector3.zero;
            }

            // Setup Camera
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            
            cam.orthographic = true;
            cam.orthographicSize = 8f;
            cam.transform.position = new Vector3(0, 0, -10f);

            CameraFollow cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
            cf.target = player.transform;
            cf.followSpeed = 8f;
            cf.deadZoneX = 0.5f;
            cf.deadZoneY = 0.5f;

            // Create floor
            GameObject floor = new GameObject("Floor");
            floor.transform.position = new Vector3(0, -6f, 0);
            SpriteRenderer floorSR = floor.AddComponent<SpriteRenderer>();
            floorSR.color = new Color(0.25f, 0.25f, 0.3f);
            floorSR.size = new Vector2(40f, 1f);
            BoxCollider2D floorCol = floor.AddComponent<BoxCollider2D>();
            floorCol.size = new Vector2(40f, 1f);

            // Create walls
            GameObject wallL = new GameObject("WallLeft");
            wallL.transform.position = new Vector3(-20f, 0, 0);
            wallL.AddComponent<SpriteRenderer>().color = new Color(0.25f, 0.25f, 0.3f);
            wallL.AddComponent<BoxCollider2D>().size = new Vector2(1f, 30f);

            GameObject wallR = new GameObject("WallRight");
            wallR.transform.position = new Vector3(20f, 0, 0);
            wallR.AddComponent<SpriteRenderer>().color = new Color(0.25f, 0.25f, 0.3f);
            wallR.AddComponent<BoxCollider2D>().size = new Vector2(1f, 30f);

            Debug.Log("[GameBootstrapper] Scene setup complete");
        }

        private static void CreateUI()
        {
            GameObject canvasGO = new GameObject("GameCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGO.AddComponent<GraphicRaycaster>();

            // Health bar background
            GameObject healthBG = new GameObject("HealthBarBG");
            healthBG.transform.SetParent(canvasGO.transform, false);
            RectTransform healthBGRT = healthBG.AddComponent<RectTransform>();
            healthBGRT.anchorMin = new Vector2(0, 1);
            healthBGRT.anchorMax = new Vector2(0, 1);
            healthBGRT.pivot = new Vector2(0, 1);
            healthBGRT.anchoredPosition = new Vector2(20, -20);
            healthBGRT.sizeDelta = new Vector2(200, 20);
            healthBG.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);

            // Health bar fill
            GameObject healthFill = new GameObject("HealthBarFill");
            healthFill.transform.SetParent(healthBG.transform, false);
            RectTransform fillRT = healthFill.AddComponent<RectTransform>();
            fillRT.anchorMin = Vector2.zero;
            fillRT.anchorMax = Vector2.one;
            fillRT.offsetMin = Vector2.zero;
            fillRT.offsetMax = Vector2.zero;
            Image fillImg = healthFill.AddComponent<Image>();
            fillImg.color = new Color(0.2f, 0.9f, 0.3f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;

            // Wave counter text
            GameObject waveText = new GameObject("WaveText");
            waveText.transform.SetParent(canvasGO.transform, false);
            RectTransform waveRT = waveText.AddComponent<RectTransform>();
            waveRT.anchorMin = new Vector2(0.5f, 1);
            waveRT.anchorMax = new Vector2(0.5f, 1);
            waveRT.pivot = new Vector2(0.5f, 1);
            waveRT.anchoredPosition = new Vector2(0, -20);
            waveRT.sizeDelta = new Vector2(150, 30);
            TextMeshProUGUI waveTMP = waveText.AddComponent<TextMeshProUGUI>();
            waveTMP.text = "Wave: 1";
            waveTMP.fontSize = 24;
            waveTMP.alignment = TextAlignmentOptions.Center;
            waveTMP.color = Color.white;

            Debug.Log("[GameBootstrapper] UI created");
        }
    }
}
#endif