#if UNITY_EDITOR
using System.Collections.Generic;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Core;
using SciFiRogueLite.Data;
using SciFiRogueLite.UI;
using SciFiRogueLite.VFX;
using SciFiRogueLite.Waves;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SciFiRogueLite.EditorTools
{
    /// <summary>
    /// One-click project content bootstrap based on ASSETS_GUIDE.md.
    /// </summary>
    public static class AssetGuideContentBuilder
    {
        private const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";
        private const string WeaponPrefabPath = "Assets/Prefabs/Weapons/BasicBlaster.prefab";
        private const string PlayerProjectilePath = "Assets/Prefabs/Projectiles/PlayerProjectile.prefab";
        private const string EnemyProjectilePath = "Assets/Prefabs/Projectiles/EnemyProjectile.prefab";
        private const string FastEnemyPath = "Assets/Prefabs/Enemies/FastWeakEnemy.prefab";
        private const string SlowEnemyPath = "Assets/Prefabs/Enemies/SlowStrongEnemy.prefab";
        private const string RangedEnemyPath = "Assets/Prefabs/Enemies/RangedEnemy.prefab";
        private const string MainScenePath = "Assets/Scenes/Main.unity";
        private const string WaveConfigPath = "Assets/Data/Waves/DefaultWaveConfig.asset";
        private const string FloorMaterialPath = "Assets/Materials/Generated/FloorPlaceholder.mat";
        private const string WallMaterialPath = "Assets/Materials/Generated/WallPlaceholder.mat";
        private const string PlayerSpritePath = "Assets/Art/Generated/PlayerSprite.png";
        private const string EnemyFastSpritePath = "Assets/Art/Generated/EnemyFastSprite.png";
        private const string EnemySlowSpritePath = "Assets/Art/Generated/EnemySlowSprite.png";
        private const string EnemyRangedSpritePath = "Assets/Art/Generated/EnemyRangedSprite.png";
        private const string ProjectileSpritePath = "Assets/Art/Generated/ProjectileSprite.png";

        [MenuItem("Tools/SciFi Rogue Lite/Build Content From ASSETS_GUIDE")]
        public static void BuildFromGuideMenu()
        {
            BuildFromGuideInternal();
        }

        // For batchmode: Unity.exe -batchmode -quit -projectPath <path> -executeMethod SciFiRogueLite.EditorTools.AssetGuideContentBuilder.BuildFromGuideBatchMode
        public static void BuildFromGuideBatchMode()
        {
            BuildFromGuideInternal();
        }

        private static void BuildFromGuideInternal()
        {
            EnsureFolderStructure();
            EnsureTag("Player");
            EnsureLayer("Enemy");
            EnsureLayer("Wall");

            Sprite playerSprite = EnsureSprite(PlayerSpritePath, new Color32(80, 232, 255, 255));
            Sprite fastEnemySprite = EnsureSprite(EnemyFastSpritePath, new Color32(255, 109, 92, 255));
            Sprite slowEnemySprite = EnsureSprite(EnemySlowSpritePath, new Color32(255, 185, 76, 255));
            Sprite rangedEnemySprite = EnsureSprite(EnemyRangedSpritePath, new Color32(130, 196, 255, 255));
            Sprite projectileSprite = EnsureSprite(ProjectileSpritePath, new Color32(255, 236, 112, 255));

            Material floorMaterial = EnsureMaterial(FloorMaterialPath, new Color(0.25f, 0.28f, 0.32f, 1f));
            Material wallMaterial = EnsureMaterial(WallMaterialPath, new Color(0.1f, 0.13f, 0.16f, 1f));

            GameObject playerProjectile = EnsureProjectilePrefab(PlayerProjectilePath, projectileSprite, true);
            GameObject enemyProjectile = EnsureProjectilePrefab(EnemyProjectilePath, projectileSprite, false);
            GameObject weaponPrefab = EnsureWeaponPrefab(WeaponPrefabPath, playerProjectile);
            GameObject playerPrefab = EnsurePlayerPrefab(PlayerPrefabPath, playerSprite, weaponPrefab);

            GameObject fastEnemy = EnsureEnemyPrefab(FastEnemyPath, fastEnemySprite, EnemyArchetype.FastWeak, 30f, 6f, 5f, null);
            GameObject slowEnemy = EnsureEnemyPrefab(SlowEnemyPath, slowEnemySprite, EnemyArchetype.SlowStrong, 100f, 16f, 2.2f, null);
            GameObject rangedEnemy = EnsureEnemyPrefab(RangedEnemyPath, rangedEnemySprite, EnemyArchetype.Ranged, 45f, 8f, 3.5f, enemyProjectile);

            WaveConfig waveConfig = EnsureWaveConfig();
            EnsureBiomeDataAssets(floorMaterial, wallMaterial);
            EnsureMainScene(playerPrefab, fastEnemy, slowEnemy, rangedEnemy, waveConfig);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[AssetGuideContentBuilder] ASSETS_GUIDE content bootstrap completed.");
        }

        private static void EnsureFolderStructure()
        {
            EnsureFolder("Assets/Art");
            EnsureFolder("Assets/Art/Generated");
            EnsureFolder("Assets/Audio");
            EnsureFolder("Assets/Prefabs");
            EnsureFolder("Assets/Prefabs/Enemies");
            EnsureFolder("Assets/Prefabs/Weapons");
            EnsureFolder("Assets/Prefabs/Projectiles");
            EnsureFolder("Assets/Prefabs/VFX");
            EnsureFolder("Assets/Materials");
            EnsureFolder("Assets/Materials/Generated");
            EnsureFolder("Assets/Animations");
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/Data");
            EnsureFolder("Assets/Data/Biomes");
            EnsureFolder("Assets/Data/Waves");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string[] segments = path.Split('/');
            string current = segments[0];
            for (int i = 1; i < segments.Length; i++)
            {
                string next = $"{current}/{segments[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[i]);
                }
                current = next;
            }
        }

        private static Sprite EnsureSprite(string assetPath, Color32 color)
        {
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            var pixels = new Color32[64 * 64];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }
            texture.SetPixels32(pixels);
            texture.Apply();

            byte[] pngBytes = texture.EncodeToPNG();
            System.IO.File.WriteAllBytes(assetPath, pngBytes);
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Material EnsureMaterial(string path, Color color)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                return material;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            material = new Material(shader);
            material.color = color;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject EnsureProjectilePrefab(string path, Sprite sprite, bool friendlyProjectile)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject(friendlyProjectile ? "PlayerProjectile" : "EnemyProjectile");
            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 8;
            renderer.color = friendlyProjectile ? Color.white : new Color(1f, 0.55f, 0.3f, 1f);

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.16f;

            Rigidbody2D body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static GameObject EnsureWeaponPrefab(string path, GameObject projectilePrefab)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                RangedWeapon existingWeapon = existing.GetComponent<RangedWeapon>();
                if (existingWeapon != null && existingWeapon.projectilePrefab == null)
                {
                    existingWeapon.projectilePrefab = projectilePrefab;
                    EditorUtility.SetDirty(existingWeapon);
                }
                return existing;
            }

            GameObject root = new GameObject("BasicBlaster");
            RangedWeapon weapon = root.AddComponent<RangedWeapon>();
            weapon.cooldown = 0.22f;
            weapon.damage = 12f;
            weapon.maxAmmo = 0;
            weapon.projectileSpeed = 18f;
            weapon.projectileCount = 1;
            weapon.spreadAngle = 0f;
            weapon.projectileLifetime = 2.5f;
            weapon.piercing = false;
            weapon.projectilePrefab = projectilePrefab;

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static GameObject EnsurePlayerPrefab(string path, Sprite sprite, GameObject weaponPrefab)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject("Player");
            TrySetTag(root, "Player");

            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.radius = 0.48f;

            HitDetection health = root.AddComponent<HitDetection>();
            health.isPlayer = true;
            health.maxHealth = 160f;
            health.currentHealth = 160f;

            PlayerController controller = root.AddComponent<PlayerController>();
            controller.moveSpeed = 5.5f;
            controller.currentWeapon = 0;

            GameObject weaponInstance = (GameObject)PrefabUtility.InstantiatePrefab(weaponPrefab);
            weaponInstance.name = "PrimaryWeapon";
            weaponInstance.transform.SetParent(root.transform, false);
            weaponInstance.transform.localPosition = Vector3.zero;

            Weapon weaponComponent = weaponInstance.GetComponent<Weapon>();
            controller.weapons = new[] { weaponComponent };

            PrefabUtility.SaveAsPrefabAsset(root, path);

            Object.DestroyImmediate(root);

            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static GameObject EnsureEnemyPrefab(
            string path,
            Sprite sprite,
            EnemyArchetype archetype,
            float health,
            float damage,
            float moveSpeed,
            GameObject projectilePrefab)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path));
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer >= 0)
            {
                root.layer = enemyLayer;
            }

            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;

            Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D collider = root.AddComponent<CircleCollider2D>();
            collider.radius = 0.45f;

            HitDetection hitDetection = root.AddComponent<HitDetection>();
            hitDetection.maxHealth = health;
            hitDetection.currentHealth = health;
            hitDetection.isPlayer = false;

            EnemyAI ai = root.AddComponent<EnemyAI>();
            ai.archetype = archetype;
            ai.maxHealth = health;
            ai.damage = damage;
            ai.moveSpeed = moveSpeed;
            ai.chaseRange = archetype == EnemyArchetype.Ranged ? 12f : 9f;
            ai.attackRange = archetype == EnemyArchetype.Ranged ? 7f : 1.5f;
            ai.attackCooldown = archetype == EnemyArchetype.Ranged ? 1.6f : 1f;
            ai.projectileSpeed = 9f;
            ai.rangedAttackRange = 7f;
            ai.projectilePrefab = projectilePrefab;

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static WaveConfig EnsureWaveConfig()
        {
            WaveConfig existing = AssetDatabase.LoadAssetAtPath<WaveConfig>(WaveConfigPath);
            if (existing != null)
            {
                return existing;
            }

            WaveConfig waveConfig = WaveConfig.CreateDefault();
            AssetDatabase.CreateAsset(waveConfig, WaveConfigPath);
            return waveConfig;
        }

        private static void EnsureBiomeDataAssets(Material floorMaterial, Material wallMaterial)
        {
            CreateOrUpdateBiome("Assets/Data/Biomes/SpaceStationBiome.asset", BiomeType.SpaceStation, floorMaterial, wallMaterial);
            CreateOrUpdateBiome("Assets/Data/Biomes/FrozenStationBiome.asset", BiomeType.FrozenStation, floorMaterial, wallMaterial);
            CreateOrUpdateBiome("Assets/Data/Biomes/ToxicWastesBiome.asset", BiomeType.ToxicWastes, floorMaterial, wallMaterial);
        }

        private static void CreateOrUpdateBiome(string path, BiomeType biomeType, Material floorMaterial, Material wallMaterial)
        {
            BiomeData biome = AssetDatabase.LoadAssetAtPath<BiomeData>(path);
            if (biome == null)
            {
                biome = ScriptableObject.CreateInstance<BiomeData>();
                AssetDatabase.CreateAsset(biome, path);
            }

            biome.biomeType = biomeType;
            biome.displayName = biomeType.GetDisplayName();
            biome.description = $"Auto-generated biome data for {biomeType.GetDisplayName()}";
            biome.floorMaterial = floorMaterial;
            biome.wallMaterial = wallMaterial;
            biome.ambientColor = biomeType.GetAmbientColor();
            biome.accentColor = biomeType.GetAccentColor();
            biome.minEnemiesPerRoom = 2;
            biome.maxEnemiesPerRoom = 5;
            biome.difficultyWeight = biomeType.GetDifficultyWeight();
            biome.maxParticleCount = 45;
            biome.useLODCulling = true;
            biome.biomeEnemies = System.Array.Empty<EnemySpawnEntry>();

            EditorUtility.SetDirty(biome);
        }

        private static void EnsureMainScene(
            GameObject playerPrefab,
            GameObject fastEnemyPrefab,
            GameObject slowEnemyPrefab,
            GameObject rangedEnemyPrefab,
            WaveConfig waveConfig)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraObject = new GameObject("Main Camera");
            TrySetTag(cameraObject, "MainCamera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.backgroundColor = new Color(0.03f, 0.04f, 0.06f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            cameraObject.AddComponent<AudioListener>();

            GameObject playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerInstance.name = "Player";
            playerInstance.transform.position = Vector3.zero;

            CameraFollow cameraFollow = cameraObject.AddComponent<CameraFollow>();
            cameraFollow.target = playerInstance.transform;
            cameraFollow.followSpeed = 6f;

            GameObject managers = new GameObject("GlobalManagers");
            UIManager uiManager = managers.AddComponent<UIManager>();
            WaveManager waveManager = managers.AddComponent<WaveManager>();
            DifficultyManager difficultyManager = managers.AddComponent<DifficultyManager>();
            VFXPool vfxPool = managers.AddComponent<VFXPool>();
            EnemyManager enemyManager = managers.AddComponent<EnemyManager>();
            CombatFeedbackFX combatFeedback = managers.AddComponent<CombatFeedbackFX>();

            GameObject hitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX/HitEffect.prefab");
            GameObject explosionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX/ExplosionEffect.prefab");
            GameObject statusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX/StatusEffect.prefab");

            vfxPool.hitEffectPrefab = hitPrefab;
            vfxPool.explosionEffectPrefab = explosionPrefab;
            vfxPool.statusEffectPrefab = statusPrefab;

            enemyManager.fastWeakPrefab = fastEnemyPrefab;
            enemyManager.slowStrongPrefab = slowEnemyPrefab;
            enemyManager.rangedPrefab = rangedEnemyPrefab;
            enemyManager.maxEnemies = 30;
            enemyManager.minSpawnDistance = 4f;
            enemyManager.maxSpawnDistance = 12f;

            waveManager.waveConfig = waveConfig;
            waveManager.maxWaves = 5;

            GameObject spawnerObject = new GameObject("EnemySpawner");
            EnemySpawner enemySpawner = spawnerObject.AddComponent<EnemySpawner>();
            enemySpawner.enemyPrefabs = new List<GameObject>
            {
                fastEnemyPrefab,
                slowEnemyPrefab,
                rangedEnemyPrefab
            };

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            // Prevent Unity from stripping otherwise unused references in this setup pass.
            _ = uiManager;
            _ = difficultyManager;
            _ = combatFeedback;

            EditorSceneManager.SaveScene(scene, MainScenePath);
            AddSceneToBuildSettings(MainScenePath);
        }

        private static void AddSceneToBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool alreadyPresent = false;
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == scenePath)
                {
                    scenes[i].enabled = true;
                    alreadyPresent = true;
                    break;
                }
            }

            if (!alreadyPresent)
            {
                scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void EnsureTag(string tag)
        {
            SerializedObject tagManager = GetTagManager();
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    return;
                }
            }

            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }

        private static int EnsureLayer(string layerName)
        {
            SerializedObject tagManager = GetTagManager();
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            for (int i = 8; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == layerName)
                {
                    return i;
                }
            }

            for (int i = 8; i < layersProp.arraySize; i++)
            {
                SerializedProperty slot = layersProp.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(slot.stringValue))
                {
                    slot.stringValue = layerName;
                    tagManager.ApplyModifiedProperties();
                    return i;
                }
            }

            Debug.LogWarning($"[AssetGuideContentBuilder] No free layer slot for '{layerName}'.");
            return -1;
        }

        private static SerializedObject GetTagManager()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            return new SerializedObject(assets[0]);
        }

        private static void TrySetTag(GameObject gameObject, string tag)
        {
            try
            {
                gameObject.tag = tag;
            }
            catch (UnityException)
            {
                // Tag assignment can fail if project tags are not yet synced.
            }
        }
    }
}
#endif
