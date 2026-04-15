#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using SciFiRogueLite.Combat;

namespace SciFiRogueLiteEditorTools
{
    public static class PrefabFixer
    {
        [MenuItem("GSD Tools/FIX PREFABS - Add Missing Scripts")]
        public static void FixAllPrefabs()
        {
            Debug.Log("=== FIXING ALL PREFABS ===");

            FixEnemyPrefab("Assets/Prefabs/Enemies/FastWeakEnemy.prefab", EnemyArchetype.FastWeak);
            FixEnemyPrefab("Assets/Prefabs/Enemies/SlowStrongEnemy.prefab", EnemyArchetype.SlowStrong);
            FixEnemyPrefab("Assets/Prefabs/Enemies/RangedEnemy.prefab", EnemyArchetype.Ranged);

            FixProjectilePrefab("Assets/Prefabs/Projectiles/BasicProjectile.prefab");

            FixPlayerPrefab("Assets/Prefabs/Characters/Player.prefab");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("=== ALL PREFABS FIXED ===");
            Debug.Log("Press PLAY to test!");
        }

        private static void FixEnemyPrefab(string path, EnemyArchetype archetype)
        {
            // Create a fresh instance - we'll overwrite the prefab
            string prefabName = System.IO.Path.GetFileNameWithoutExtension(path);
            GameObject instance = new GameObject(prefabName);

            Rigidbody2D rb = instance.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = instance.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            EnemyAI ai = instance.AddComponent<EnemyAI>();
            ai.archetype = archetype;

            switch (archetype)
            {
                case EnemyArchetype.FastWeak:
                    ai.moveSpeed = 5f;
                    ai.maxHealth = 30f;
                    ai.damage = 5f;
                    ai.chaseRange = 10f;
                    ai.attackRange = 1.5f;
                    break;
                case EnemyArchetype.SlowStrong:
                    ai.moveSpeed = 2f;
                    ai.maxHealth = 100f;
                    ai.damage = 20f;
                    ai.chaseRange = 8f;
                    ai.attackRange = 1f;
                    break;
                case EnemyArchetype.Ranged:
                    ai.moveSpeed = 3f;
                    ai.maxHealth = 40f;
                    ai.damage = 8f;
                    ai.chaseRange = 12f;
                    ai.attackRange = 8f;
                    ai.rangedAttackRange = 8f;
                    ai.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Projectiles/BasicProjectile.prefab");
                    break;
            }

            HitDetection hd = instance.AddComponent<HitDetection>();
            hd.maxHealth = ai.maxHealth;
            hd.currentHealth = ai.maxHealth;
            hd.isPlayer = false;

            SpriteRenderer sr = instance.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(GetEnemyColor(archetype), 32);
            sr.sortingOrder = 5;

            instance.transform.localScale = archetype == EnemyArchetype.SlowStrong
                ? new Vector3(1.2f, 1.2f, 1f)
                : archetype == EnemyArchetype.FastWeak
                ? new Vector3(0.8f, 0.8f, 1f)
                : Vector3.one;

            // Save as prefab (creates or overwrites)
            PrefabUtility.SaveAsPrefabAssetAndConnect(instance, path, InteractionMode.UserAction);
            Object.DestroyImmediate(instance);

            Debug.Log($"[OK] Fixed enemy prefab: {path}");
        }

        private static void FixProjectilePrefab(string path)
        {
            GameObject instance = new GameObject("BasicProjectile");
            instance.tag = "Projectile";

            Rigidbody2D rb = instance.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = instance.AddComponent<CircleCollider2D>();
            col.radius = 0.2f;
            col.isTrigger = true;

            Projectile proj = instance.AddComponent<Projectile>();

            SpriteRenderer sr = instance.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.cyan, 16);
            sr.sortingOrder = 10;

            PrefabUtility.SaveAsPrefabAssetAndConnect(instance, path, InteractionMode.UserAction);
            Object.DestroyImmediate(instance);

            Debug.Log($"[OK] Fixed projectile prefab: {path}");
        }

        private static void FixPlayerPrefab(string path)
        {
            GameObject instance = new GameObject("Player");
            instance.tag = "Player";

            Rigidbody2D rb = instance.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = instance.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            PlayerController pc = instance.AddComponent<PlayerController>();

            HitDetection hd = instance.AddComponent<HitDetection>();
            hd.maxHealth = 100f;
            hd.currentHealth = 100f;
            hd.isPlayer = true;

            SpriteRenderer sr = instance.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(Color.green, 32);
            sr.sortingOrder = 10;

            PrefabUtility.SaveAsPrefabAssetAndConnect(instance, path, InteractionMode.UserAction);
            Object.DestroyImmediate(instance);

            Debug.Log($"[OK] Fixed player prefab: {path}");
        }

        private static Color GetEnemyColor(EnemyArchetype archetype)
        {
            switch (archetype)
            {
                case EnemyArchetype.FastWeak: return Color.red;
                case EnemyArchetype.SlowStrong: return new Color(0.5f, 0f, 0.5f);
                case EnemyArchetype.Ranged: return Color.yellow;
                default: return Color.white;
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
    }
}
#endif
