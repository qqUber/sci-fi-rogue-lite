using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Central asset loading system - NO manual prefab assignment needed.
    /// Loads assets programmatically from Resources or creates procedural fallbacks.
    /// 
    /// USAGE:
    /// 1. Download assets to Assets/Resources/Downloaded/
    /// 2. Call AssetLoader.GetPrefab() - auto-connects or creates procedural fallback
    /// 3. Everything works without manual Unity Editor work
    /// </summary>
    public static class AssetLoader
    {
        // Asset paths in Resources
        private const string DOWNLOADED_PATH = "Downloaded/";
        private const string GENERATED_PATH = "Generated/";

        // Cache for loaded assets
        private static Dictionary<string, Object> assetCache = new Dictionary<string, Object>();

        // Asset categories
        public static class Categories
        {
            public const string PLAYER = "Player";
            public const string ENEMY_FAST = "Enemies/FastWeak";
            public const string ENEMY_SLOW = "Enemies/SlowStrong";
            public const string ENEMY_RANGED = "Enemies/Ranged";
            public const string PROJECTILE = "Projectiles/Basic";
            public const string WEAPON = "Weapons/BasicBlaster";
            public const string FLOOR = "Tiles/Floor";
            public const string WALL = "Tiles/Wall";
            public const string VFX_HIT = "VFX/HitEffect";
            public const string VFX_EXPLOSION = "VFX/Explosion";
        }

        #region Public API

        /// <summary>
        /// Get a prefab - loads from Resources or creates procedural fallback.
        /// </summary>
        public static GameObject GetPrefab(string category)
        {
            string cacheKey = $"Prefab_{category}";

            if (assetCache.TryGetValue(cacheKey, out Object cached))
            {
                return cached as GameObject;
            }

            GameObject prefab = TryLoadFromResources(category);
            
            if (prefab == null)
            {
                prefab = CreateProceduralPrefab(category);
            }

            if (prefab != null)
            {
                assetCache[cacheKey] = prefab;
            }

            return prefab;
        }

        /// <summary>
        /// Get player prefab with all components.
        /// </summary>
        public static GameObject GetPlayerPrefab()
        {
            return GetPrefab(Categories.PLAYER);
        }

        /// <summary>
        /// Get enemy prefab by archetype.
        /// </summary>
        public static GameObject GetEnemyPrefab(string archetype)
        {
            return archetype switch
            {
                "FastWeak" => GetPrefab(Categories.ENEMY_FAST),
                "SlowStrong" => GetPrefab(Categories.ENEMY_SLOW),
                "Ranged" => GetPrefab(Categories.ENEMY_RANGED),
                _ => GetPrefab(Categories.ENEMY_FAST)
            };
        }

        /// <summary>
        /// Get projectile prefab.
        /// </summary>
        public static GameObject GetProjectilePrefab()
        {
            return GetPrefab(Categories.PROJECTILE);
        }

        /// <summary>
        /// Get tile prefab (floor or wall).
        /// </summary>
        public static GameObject GetTilePrefab(bool isWall)
        {
            return GetPrefab(isWall ? Categories.WALL : Categories.FLOOR);
        }

        /// <summary>
        /// Get weapon data asset.
        /// </summary>
        public static T GetAsset<T>(string path) where T : Object
        {
            string cacheKey = $"Asset_{path}";

            if (assetCache.TryGetValue(cacheKey, out Object cached))
            {
                return cached as T;
            }

            // Try Resources.Load
            T asset = Resources.Load<T>(path);
            
            if (asset == null)
            {
                asset = Resources.Load<T>(DOWNLOADED_PATH + path);
            }

            if (asset != null)
            {
                assetCache[cacheKey] = asset;
            }

            return asset;
        }

        /// <summary>
        /// Preload all common assets (call at game start).
        /// </summary>
        public static void PreloadAssets()
        {
            Debug.Log("[AssetLoader] Preloading assets...");

            GetPlayerPrefab();
            GetEnemyPrefab("FastWeak");
            GetEnemyPrefab("SlowStrong");
            GetEnemyPrefab("Ranged");
            GetProjectilePrefab();
            GetTilePrefab(false);
            GetTilePrefab(true);

            Debug.Log($"[AssetLoader] Preloaded {assetCache.Count} assets");
        }

        /// <summary>
        /// Clear cache (call when changing scenes).
        /// </summary>
        public static void ClearCache()
        {
            assetCache.Clear();
        }

        #endregion

        #region Loading Logic

        private static GameObject TryLoadFromResources(string category)
        {
            // Try multiple paths
            string[] paths = new string[]
            {
                DOWNLOADED_PATH + category,
                GENERATED_PATH + category,
                category
            };

            foreach (string path in paths)
            {
                GameObject asset = Resources.Load<GameObject>(path);
                if (asset != null)
                {
                    Debug.Log($"[AssetLoader] Loaded from Resources: {path}");
                    return asset;
                }
            }

            return null;
        }

        private static GameObject CreateProceduralPrefab(string category)
        {
            Debug.Log($"[AssetLoader] Creating procedural prefab: {category}");

            return category switch
            {
                Categories.PLAYER => CreatePlayerPrefab(),
                Categories.ENEMY_FAST => CreateEnemyPrefab("FastWeak", Color.red, 0.8f),
                Categories.ENEMY_SLOW => CreateEnemyPrefab("SlowStrong", new Color(0.5f, 0f, 0.5f), 1.2f),
                Categories.ENEMY_RANGED => CreateEnemyPrefab("Ranged", Color.yellow, 1f),
                Categories.PROJECTILE => CreateProjectilePrefab(),
                Categories.FLOOR => CreateTilePrefab(false),
                Categories.WALL => CreateTilePrefab(true),
                Categories.VFX_HIT => CreateVFXPrefab("HitEffect"),
                Categories.VFX_EXPLOSION => CreateVFXPrefab("ExplosionEffect"),
                _ => CreateDefaultPrefab(category)
            };
        }

        #endregion

        #region Procedural Prefab Creation

        private static GameObject CreatePlayerPrefab()
        {
            GameObject player = new GameObject("Player_Procedural");
            player.tag = "Player";

            // Rigidbody2D
            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 0f;

            // Collider
            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            // Visual
            SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.green, 32);
            sr.sortingOrder = 10;

            // Components added by prefab instantiator, not here
            // (PlayerController, HitDetection, etc.)

            return player;
        }

        private static GameObject CreateEnemyPrefab(string archetype, Color color, float scale)
        {
            GameObject enemy = new GameObject($"Enemy_{archetype}_Procedural");

            // Rigidbody2D
            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Collider
            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            // Visual
            SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(color, 32);
            sr.sortingOrder = 5;

            enemy.transform.localScale = new Vector3(scale, scale, 1f);

            return enemy;
        }

        private static GameObject CreateProjectilePrefab()
        {
            GameObject projectile = new GameObject("Projectile_Procedural");
            projectile.tag = "Projectile";

            // Rigidbody2D
            Rigidbody2D rb = projectile.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Collider (trigger)
            CircleCollider2D col = projectile.AddComponent<CircleCollider2D>();
            col.radius = 0.2f;
            col.isTrigger = true;

            // Visual
            SpriteRenderer sr = projectile.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.cyan, 16);
            sr.sortingOrder = 15;

            return projectile;
        }

        private static GameObject CreateTilePrefab(bool isWall)
        {
            GameObject tile = new GameObject(isWall ? "Wall_Procedural" : "Floor_Procedural");

            // Visual
            SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite(isWall ? new Color(0.08f, 0.08f, 0.1f) : new Color(0.15f, 0.15f, 0.2f));
            sr.sortingOrder = isWall ? 1 : 0;

            // Wall has collider
            if (isWall)
            {
                BoxCollider2D col = tile.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;
            }

            return tile;
        }

        private static GameObject CreateVFXPrefab(string name)
        {
            GameObject vfx = new GameObject($"{name}_Procedural");
            vfx.AddComponent<SpriteRenderer>();
            return vfx;
        }

        private static GameObject CreateDefaultPrefab(string category)
        {
            GameObject obj = new GameObject($"Default_{category.Replace("/", "_")}");
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.white, 16);
            return obj;
        }

        #endregion

        #region Sprite Generation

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
            int size = 32;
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

        #endregion

        #region Asset Import Helper (Editor Only)

#if UNITY_EDITOR
        /// <summary>
        /// Import downloaded assets to correct locations.
        /// Call this after downloading asset packs.
        /// </summary>
        public static void ImportDownloadedAssets(string sourcePath)
        {
            // This is called from Unity Editor to organize downloaded assets
            // Example: ImportDownloadedAssets("Downloads/SciFi_Sprites/")
            
            if (!Directory.Exists(sourcePath))
            {
                Debug.LogError($"[AssetLoader] Source path not found: {sourcePath}");
                return;
            }

            // Copy to Resources/Downloaded/
            string targetPath = Path.Combine(Application.dataPath, "Resources/Downloaded");
            
            if (!Directory.Exists(targetPath))
            {
                Directory.CreateDirectory(targetPath);
            }

            // Organize by type
            OrganizeAssets(sourcePath, targetPath);

            UnityEditor.AssetDatabase.Refresh();
            
            Debug.Log($"[AssetLoader] Imported assets from {sourcePath}");
        }

        private static void OrganizeAssets(string source, string target)
        {
            // Auto-organize by file type
            // Sprites -> Sprites/
            // Audio -> Audio/
            // etc.
            
            foreach (string file in Directory.GetFiles(source, "*.*", SearchOption.AllDirectories))
            {
                string ext = Path.GetExtension(file).ToLower();
                string fileName = Path.GetFileName(file);
                string subDir = GetSubdirectoryForExtension(ext);

                string destDir = Path.Combine(target, subDir);
                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                }

                string destFile = Path.Combine(destDir, fileName);
                File.Copy(file, destFile, true);
            }
        }

        private static string GetSubdirectoryForExtension(string ext)
        {
            return ext switch
            {
                ".png" or ".jpg" or ".jpeg" => "Sprites",
                ".wav" or ".mp3" or ".ogg" => "Audio",
                ".prefab" => "Prefabs",
                ".asset" => "Data",
                _ => "Other"
            };
        }
#endif

        #endregion
    }
}
