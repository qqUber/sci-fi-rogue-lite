using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Core;
using SciFiRogueLite.Enemy;
using SciFiRogueLite.UI;

namespace SciFiRogueLite.Editor
{
    public static class OneClickGameSetup
    {
        private const string MENU_PATH = "GSD Tools/ONE-CLICK FIX - Create Complete Game";
        
        [MenuItem(MENU_PATH, priority = 1)]
        public static void CreateCompleteGame()
        {
            Debug.Log("=== ONE-CLICK GAME SETUP STARTED ===");
            
            bool success = true;
            
            success &= CreateProjectilePrefab();
            success &= CreateEnemyPrefabs();
            success &= CreatePlayerVisuals();
            success &= SetupScene();
            success &= CreateHUD();
            success &= ConfigureEnemyManager();
            
            EditorSceneManager.SaveOpenScenes();
            
            if (success)
            {
                Debug.Log("=== ONE-CLICK GAME SETUP COMPLETE! ===\n" +
                          "Press Play to test the game!\n" +
                          "- WASD to move\n" +
                          "- Mouse to aim\n" +
                          "- Left-click to shoot");
            }
            else
            {
                Debug.LogError("=== SETUP COMPLETED WITH ERRORS - Check console ===");
            }
        }
        
        private static bool CreateProjectilePrefab()
        {
            string path = "Assets/Prefabs/Combat";
            EnsureFolder(path);
            
            GameObject projectile = new GameObject("BasicProjectile");
            projectile.tag = "Projectile";
            
            projectile.AddComponent<Rigidbody2D>();
            projectile.AddComponent<CircleCollider2D>();
            projectile.AddComponent<Projectile>();
            
            var sr = projectile.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.cyan, 32);
            sr.sortingOrder = 10;
            
            var rb = projectile.GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            
            var col = projectile.GetComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.25f;
            
            string prefabPath = $"{path}/BasicProjectile.prefab";
            SavePrefab(projectile, prefabPath);
            GameObject.DestroyImmediate(projectile);
            
            Debug.Log($"[OK] Created projectile prefab: {prefabPath}");
            return true;
        }
        
        private static bool CreateEnemyPrefabs()
        {
            string path = "Assets/Prefabs/Enemies";
            EnsureFolder(path);
            
            CreateEnemyPrefab("FastWeakEnemy", path, 
                new EnemyConfig { health = 50f, speed = 5f, damage = 10f, color = Color.red, scale = 0.8f },
                EnemyType.Chasing);
            
            CreateEnemyPrefab("SlowStrongEnemy", path,
                new EnemyConfig { health = 200f, speed = 2f, damage = 25f, color = new Color(0.5f, 0f, 0.5f), scale = 1.5f },
                EnemyType.Chasing);
            
            CreateEnemyPrefab("RangedEnemy", path,
                new EnemyConfig { health = 80f, speed = 3f, damage = 15f, color = Color.yellow, scale = 1f },
                EnemyType.Ranged);
            
            return true;
        }
        
        private enum EnemyType { Chasing, Ranged }
        
        private struct EnemyConfig
        {
            public float health, speed, damage;
            public Color color;
            public float scale;
        }
        
        private static void CreateEnemyPrefab(string name, string path, EnemyConfig config, EnemyType type)
        {
            GameObject enemy = new GameObject(name);
            enemy.tag = "Enemy";
            
            var rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            
            var col = enemy.AddComponent<CircleCollider2D>();
            col.radius = config.scale * 0.5f;
            
            if (type == EnemyType.Chasing)
            {
                var chasing = enemy.AddComponent<ChasingEnemy>();
                SetPrivateField(chasing, "maxHealth", config.health);
                SetPrivateField(chasing, "moveSpeed", config.speed);
                SetPrivateField(chasing, "damageToPlayer", config.damage);
            }
            else
            {
                var ranged = enemy.AddComponent<RangedEnemy>();
                SetPrivateField(ranged, "maxHealth", config.health);
                SetPrivateField(ranged, "moveSpeed", config.speed);
                SetPrivateField(ranged, "damageToPlayer", config.damage);
            }
            
            var sr = enemy.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(config.color, 32);
            sr.sortingOrder = 5;
            
            enemy.transform.localScale = Vector3.one * config.scale;
            
            string prefabPath = $"{path}/{name}.prefab";
            SavePrefab(enemy, prefabPath);
            GameObject.DestroyImmediate(enemy);
            
            Debug.Log($"[OK] Created enemy prefab: {prefabPath}");
        }
        
        private static bool CreatePlayerVisuals()
        {
            string path = "Assets/Prefabs/Characters";
            EnsureFolder(path);
            
            GameObject existingPlayer = AssetDatabase.LoadAssetAtPath<GameObject>($"{path}/Player.prefab");
            
            if (existingPlayer == null)
            {
                GameObject player = new GameObject("Player");
                player.tag = "Player";
                
                var rb = player.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.freezeRotation = true;
                
                var col = player.AddComponent<CircleCollider2D>();
                col.radius = 0.5f;
                
                player.AddComponent<CharacterHealth>();
                
                var sr = player.AddComponent<SpriteRenderer>();
                sr.sprite = CreateCircleSprite(Color.green, 64);
                sr.sortingOrder = 10;
                
                string prefabPath = $"{path}/Player.prefab";
                SavePrefab(player, prefabPath);
                GameObject.DestroyImmediate(player);
                
                Debug.Log($"[OK] Created player prefab: {prefabPath}");
            }
            else
            {
                Debug.Log("[OK] Player prefab already exists");
            }
            
            return true;
        }
        
        private static bool SetupScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            
            GameObject arena = GameObject.Find("Arena");
            if (arena == null)
            {
                arena = new GameObject("Arena");
                arena.AddComponent<ArenaRoom>();
                Debug.Log("[OK] Created Arena with floor and walls");
            }
            
            GameObject mainCamera = GameObject.Find("Main Camera");
            if (mainCamera == null)
            {
                mainCamera = new GameObject("Main Camera");
                mainCamera.AddComponent<Camera>();
                mainCamera.AddComponent<AudioListener>();
                mainCamera.tag = "MainCamera";
            }
            
            var cam = mainCamera.GetComponent<Camera>();
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 10f;
                cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
            }
            
            if (mainCamera.GetComponent<GameCamera>() == null)
            {
                mainCamera.AddComponent<GameCamera>();
            }
            
            mainCamera.transform.position = new Vector3(0, 0, -10);
            
            Debug.Log("[OK] Setup camera");
            
            GameObject[] lights = GameObject.FindGameObjectsWithTag("Light");
            if (lights.Length == 0)
            {
                GameObject light = new GameObject("Directional Light");
                light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                Light l = light.AddComponent<Light>();
                l.type = LightType.Directional;
                l.intensity = 1f;
                Debug.Log("[OK] Created lighting");
            }
            
            return true;
        }
        
        private static bool CreateHUD()
        {
            GameObject existingHUD = GameObject.Find("HUD");
            if (existingHUD != null)
            {
                Debug.Log("[OK] HUD already exists");
                return true;
            }
            
            GameObject hud = new GameObject("HUD");
            
            Canvas canvas = hud.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            hud.AddComponent<CanvasScaler>();
            hud.AddComponent<GraphicRaycaster>();
            
            GameObject healthPanel = new GameObject("HealthPanel");
            healthPanel.transform.SetParent(hud.transform);
            
            RectTransform healthRect = healthPanel.AddComponent<RectTransform>();
            healthRect.anchorMin = new Vector2(0, 1);
            healthRect.anchorMax = new Vector2(0, 1);
            healthRect.pivot = new Vector2(0, 1);
            healthRect.anchoredPosition = new Vector2(20, -20);
            healthRect.sizeDelta = new Vector2(200, 30);
            
            GameObject healthBg = new GameObject("Background");
            healthBg.transform.SetParent(healthPanel.transform);
            Image bgImage = healthBg.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            RectTransform bgRect = healthBg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            
            GameObject healthSliderObj = new GameObject("HealthBar");
            healthSliderObj.transform.SetParent(healthPanel.transform);
            Slider healthSlider = healthSliderObj.AddComponent<Slider>();
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
            healthSlider.value = 1f;
            
            RectTransform sliderRect = healthSliderObj.GetComponent<RectTransform>();
            sliderRect.anchorMin = Vector2.zero;
            sliderRect.anchorMax = Vector2.one;
            sliderRect.sizeDelta = Vector2.zero;
            
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(healthSliderObj.transform);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;
            
            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform);
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = Color.green;
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            
            healthSlider.fillRect = fillRect;
            
            GameObject waveTextObj = new GameObject("WaveText");
            waveTextObj.transform.SetParent(hud.transform);
            RectTransform waveRect = waveTextObj.AddComponent<RectTransform>();
            waveRect.anchorMin = new Vector2(0.5f, 1);
            waveRect.anchorMax = new Vector2(0.5f, 1);
            waveRect.pivot = new Vector2(0.5f, 1);
            waveRect.anchoredPosition = new Vector2(0, -20);
            waveRect.sizeDelta = new Vector2(200, 40);
            TextMeshProUGUI waveText = waveTextObj.AddComponent<TextMeshProUGUI>();
            waveText.text = "Wave 1";
            waveText.alignment = TextAlignmentOptions.Center;
            waveText.fontSize = 24;
            waveText.color = Color.white;
            
            GameHUD gameHUD = hud.AddComponent<GameHUD>();
            
            Debug.Log("[OK] Created HUD");
            return true;
        }
        
        private static bool ConfigureEnemyManager()
        {
            EnemyManager manager = Object.FindFirstObjectByType<EnemyManager>();
            if (manager == null)
            {
                GameObject managerObj = new GameObject("EnemyManager");
                manager = managerObj.AddComponent<EnemyManager>();
            }
            
            GameObject fastWeak = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FastWeakEnemy.prefab");
            GameObject slowStrong = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SlowStrongEnemy.prefab");
            GameObject ranged = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/RangedEnemy.prefab");
            
            if (fastWeak != null)
            {
                SetPrivateField(manager, "fastWeakPrefab", fastWeak);
                Debug.Log($"[OK] Assigned FastWeakEnemy to EnemyManager");
            }
            if (slowStrong != null)
            {
                SetPrivateField(manager, "slowStrongPrefab", slowStrong);
                Debug.Log($"[OK] Assigned SlowStrongEnemy to EnemyManager");
            }
            if (ranged != null)
            {
                SetPrivateField(manager, "rangedPrefab", ranged);
                Debug.Log($"[OK] Assigned RangedEnemy to EnemyManager");
            }
            
            return true;
        }
        
        private static void EnsureFolder(string path)
        {
            string[] folders = path.Split('/');
            string current = "";
            foreach (string folder in folders)
            {
                if (string.IsNullOrEmpty(folder)) continue;
                current = string.IsNullOrEmpty(current) ? folder : $"{current}/{folder}";
                if (!AssetDatabase.IsValidFolder(current))
                {
                    string parent = current.Substring(0, current.LastIndexOf('/'));
                    AssetDatabase.CreateFolder(parent, folder);
                }
            }
        }
        
        private static void SavePrefab(GameObject obj, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(obj, path, InteractionMode.UserAction);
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
        
        private static void SetPrivateField(object obj, string fieldName, object value)
        {
            var field = obj.GetType().GetField(fieldName, 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.Public);
            if (field != null)
            {
                field.SetValue(obj, value);
            }
        }
    }
}
