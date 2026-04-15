#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using SciFiRogueLite.Combat;
using Object = UnityEngine.Object;

namespace SciFiRogueLiteEditorTools
{
    public static class PrefabCreator
    {
        [MenuItem("GSD Tools/Create Missing Prefabs")]
        public static void CreateMissingPrefabs()
        {
            Debug.Log("[PrefabCreator] Starting prefab creation...");

            CreateDirectories();
            CreateEnemyPrefabs();
            CreateWeaponPrefabs();
            CreateProjectilePrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[PrefabCreator] Prefab creation COMPLETE!");
            Debug.Log("[PrefabCreator] Assign prefabs to EnemyManager in the Inspector.");
        }

        private static void CreateDirectories()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Enemies"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Enemies");

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Weapons"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Weapons");

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Projectiles"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Projectiles");

            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Characters"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Characters");
        }

        private static void CreateEnemyPrefabs()
        {
            if (!AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FastWeakEnemy.prefab"))
            {
                CreateEnemyPrefab("FastWeakEnemy", EnemyArchetype.FastWeak,
                    new Color(1f, 0.3f, 0.3f),
                    health: 30f, damage: 5f, speed: 5f);
            }

            if (!AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SlowStrongEnemy.prefab"))
            {
                CreateEnemyPrefab("SlowStrongEnemy", EnemyArchetype.SlowStrong,
                    new Color(1f, 0.6f, 0.2f),
                    health: 100f, damage: 20f, speed: 2f);
            }

            if (!AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/RangedEnemy.prefab"))
            {
                CreateEnemyPrefab("RangedEnemy", EnemyArchetype.Ranged,
                    new Color(0.7f, 0.4f, 1f),
                    health: 40f, damage: 8f, speed: 3f);
            }
        }

        private static void CreateEnemyPrefab(string name, EnemyArchetype archetype, Color color, float health, float damage, float speed)
        {
            GameObject enemy = new GameObject(name);

            SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
            sr.color = color;
            sr.sortingOrder = 5;

            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.radius = 0.45f;

            HitDetection hd = enemy.AddComponent<HitDetection>();
            hd.maxHealth = health;
            hd.currentHealth = health;
            hd.isPlayer = false;
            hd.invincibilityFrames = 0.3f;

            EnemyAI ai = enemy.AddComponent<EnemyAI>();
            ai.archetype = archetype;
            ai.maxHealth = health;
            ai.damage = damage;
            ai.moveSpeed = speed;
            ai.attackCooldown = 1.5f;
            ai.chaseRange = 10f;
            ai.attackRange = archetype == EnemyArchetype.Ranged ? 8f : 1.5f;

            string path = $"Assets/Prefabs/Enemies/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(enemy, path);
            Object.DestroyImmediate(enemy);

            Debug.Log($"[PrefabCreator] Created {name} prefab at {path}");
        }

        private static void CreateWeaponPrefabs()
        {
            if (!AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Weapons/BasicBlaster.prefab"))
            {
                CreateWeaponPrefab("BasicBlaster",
                    cooldown: 0.22f,
                    damage: 12f,
                    projectileSpeed: 18f,
                    projectileLifetime: 2.5f);
            }
        }

        private static void CreateWeaponPrefab(string name, float cooldown, float damage, float projectileSpeed, float projectileLifetime)
        {
            GameObject weapon = new GameObject(name);

            RangedWeapon rw = weapon.AddComponent<RangedWeapon>();
            rw.cooldown = cooldown;
            rw.damage = damage;
            rw.projectileSpeed = projectileSpeed;
            rw.projectileLifetime = projectileLifetime;
            rw.projectileCount = 1;
            rw.spreadAngle = 0f;
            rw.maxAmmo = 0;

            string path = $"Assets/Prefabs/Weapons/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(weapon, path);
            Object.DestroyImmediate(weapon);

            Debug.Log($"[PrefabCreator] Created {name} weapon prefab at {path}");
        }

        private static void CreateProjectilePrefab()
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectiles/BasicProjectile.prefab"))
                return;

            GameObject projectile = new GameObject("BasicProjectile");

            SpriteRenderer sr = projectile.AddComponent<SpriteRenderer>();
            sr.color = Color.yellow;
            sr.sortingOrder = 15;

            Rigidbody2D rb = projectile.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = projectile.AddComponent<CircleCollider2D>();
            col.radius = 0.15f;
            col.isTrigger = true;

            Projectile proj = projectile.AddComponent<Projectile>();
            proj.Initialize(Vector2.right, 18f, 12f, 2.5f, false);

            string path = "Assets/Prefabs/Projectiles/BasicProjectile.prefab";
            PrefabUtility.SaveAsPrefabAsset(projectile, path);
            Object.DestroyImmediate(projectile);

            Debug.Log($"[PrefabCreator] Created BasicProjectile prefab at {path}");
        }

        [MenuItem("GSD Tools/Assign Prefabs to Managers")]
        public static void AssignPrefabsToManagers()
        {
            Debug.Log("[PrefabCreator] Assigning prefabs to managers...");

            EnemyManager em = Object.FindAnyObjectByType<EnemyManager>();
            if (em == null)
            {
                Debug.LogWarning("[PrefabCreator] No EnemyManager found in scene!");
                return;
            }

            GameObject fastWeak = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FastWeakEnemy.prefab");
            GameObject slowStrong = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/SlowStrongEnemy.prefab");
            GameObject ranged = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/RangedEnemy.prefab");

            if (fastWeak != null)
            {
                em.fastWeakPrefab = fastWeak;
                Debug.Log($"[PrefabCreator] Assigned FastWeakEnemy to EnemyManager");
            }

            if (slowStrong != null)
            {
                em.slowStrongPrefab = slowStrong;
                Debug.Log($"[PrefabCreator] Assigned SlowStrongEnemy to EnemyManager");
            }

            if (ranged != null)
            {
                em.rangedPrefab = ranged;
                Debug.Log($"[PrefabCreator] Assigned RangedEnemy to EnemyManager");
            }

            EditorUtility.SetDirty(em);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("[PrefabCreator] Prefab assignment complete!");
        }
    }
}
#endif
