using System.Collections;
using System.Collections.Generic;
using SciFiRogueLite.Campaign;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Data;
using SciFiRogueLite.UI;
using SciFiRogueLite.VFX;
using SciFiRogueLite.Waves;
using UnityEngine;

namespace SciFiRogueLite.Bootstrap
{
    public sealed class RuntimeSceneBootstrapper : MonoBehaviour
    {
        private const string BootstrapObjectName = "RuntimeSceneBootstrapper";
        private const float TemplateOffset = 2000f;

        private static bool initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Initialize()
        {
            if (initialized)
            {
                return;
            }

            // If GameBootstrapFix is present, it will handle the setup
            if (Object.FindAnyObjectByType<SciFiRogueLite.Core.GameBootstrapFix>() != null)
            {
                Debug.Log("[RuntimeSceneBootstrapper] GameBootstrapFix found, skipping auto-bootstrap.");
                initialized = true;
                return;
            }

            GameObject bootstrap = new GameObject(BootstrapObjectName);
            DontDestroyOnLoad(bootstrap);
            bootstrap.AddComponent<RuntimeSceneBootstrapper>();
            initialized = true;
        }

        private IEnumerator Start()
        {
            yield return null;
            EnsurePlayableScene();
            yield return null;
            AutoStartWaves();
        }

        private void EnsurePlayableScene()
        {
            PlayerController playerController = Object.FindAnyObjectByType<PlayerController>();
            GameObject playerObject = playerController != null ? playerController.gameObject : CreatePlayerFallback();

            List<GameObject> enemyTemplates = EnsureEnemyTemplates();
            EnsureGlobalManagers(enemyTemplates);
            EnsureEnemySpawner(enemyTemplates);
            EnsureCamera(playerObject.transform);
        }

        private GameObject CreatePlayerFallback()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = Vector3.zero;
            TrySetTag(player, "Player");

            SpriteRenderer renderer = player.AddComponent<SpriteRenderer>();
            renderer.color = new Color(0.35f, 0.95f, 1f, 1f);

            Rigidbody2D body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;

            CircleCollider2D collider = player.AddComponent<CircleCollider2D>();
            collider.radius = 0.5f;

            HitDetection hitDetection = player.AddComponent<HitDetection>();
            hitDetection.isPlayer = true;
            hitDetection.maxHealth = 150f;
            hitDetection.currentHealth = 150f;

            PlayerController controller = player.AddComponent<PlayerController>();
            controller.moveSpeed = 5f;
            controller.currentWeaponIndex = 0;

            WeaponData defaultWeapon = CreateDefaultWeaponData();
            if (defaultWeapon != null)
            {
                controller.AddWeapon(defaultWeapon);
            }

            return player;
        }

        private WeaponData CreateDefaultWeaponData()
        {
            WeaponData data = ScriptableObject.CreateInstance<WeaponData>();
            data.weaponName = "Fallback Blaster";
            data.element = WeaponElement.Physical;
            data.description = "Default weapon created at runtime";
            data.cooldown = 0.25f;
            data.damage = 15f;
            data.maxAmmo = 0;
            data.projectileSpeed = 18f;
            data.projectileCount = 1;
            data.spreadAngle = 0f;
            data.range = 15f;
            data.maxModSlots = 2;
            data.modSlots = new ModSlot[0];
            data.projectilePrefab = CreateProjectileTemplate("PlayerProjectileTemplate", new Color(1f, 0.9f, 0.3f, 1f));
            return data;
        }

        private List<GameObject> EnsureEnemyTemplates()
        {
            EnemyManager manager = Object.FindAnyObjectByType<EnemyManager>();
            var templates = new List<GameObject>();

            if (manager != null)
            {
                if (manager.fastWeakPrefab != null)
                {
                    templates.Add(manager.fastWeakPrefab);
                }
                if (manager.slowStrongPrefab != null)
                {
                    templates.Add(manager.slowStrongPrefab);
                }
                if (manager.rangedPrefab != null)
                {
                    templates.Add(manager.rangedPrefab);
                }
            }

            if (templates.Count >= 3)
            {
                return templates;
            }

            GameObject root = GameObject.Find("RuntimeEnemyTemplates");
            if (root == null)
            {
                root = new GameObject("RuntimeEnemyTemplates");
                DontDestroyOnLoad(root);
                root.transform.position = new Vector3(TemplateOffset, TemplateOffset, 0f);
            }

            GameObject fastWeak = CreateEnemyTemplate(
                root.transform,
                "FastWeakEnemyTemplate",
                EnemyArchetype.FastWeak,
                new Color(1f, 0.4f, 0.3f, 1f),
                30f,
                6f,
                5f);

            GameObject slowStrong = CreateEnemyTemplate(
                root.transform,
                "SlowStrongEnemyTemplate",
                EnemyArchetype.SlowStrong,
                new Color(0.9f, 0.6f, 0.2f, 1f),
                110f,
                14f,
                2.2f);

            GameObject ranged = CreateEnemyTemplate(
                root.transform,
                "RangedEnemyTemplate",
                EnemyArchetype.Ranged,
                new Color(0.5f, 0.8f, 1f, 1f),
                50f,
                8f,
                3.5f);

            templates.Clear();
            templates.Add(fastWeak);
            templates.Add(slowStrong);
            templates.Add(ranged);
            return templates;
        }

        private GameObject CreateEnemyTemplate(
            Transform parent,
            string name,
            EnemyArchetype archetype,
            Color color,
            float health,
            float damage,
            float speed)
        {
            Transform existing = parent.Find(name);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject enemy = new GameObject(name);
            enemy.transform.SetParent(parent, false);
            enemy.transform.position = parent.position;

            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer >= 0)
            {
                enemy.layer = enemyLayer;
            }

            SpriteRenderer renderer = enemy.AddComponent<SpriteRenderer>();
            renderer.color = color;

            Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;

            CircleCollider2D collider = enemy.AddComponent<CircleCollider2D>();
            collider.radius = 0.45f;

            HitDetection hitDetection = enemy.AddComponent<HitDetection>();
            hitDetection.maxHealth = health;
            hitDetection.currentHealth = health;
            hitDetection.isPlayer = false;

            EnemyAI ai = enemy.AddComponent<EnemyAI>();
            ai.archetype = archetype;
            ai.maxHealth = health;
            ai.damage = damage;
            ai.moveSpeed = speed;
            ai.attackCooldown = 1f;

            if (archetype == EnemyArchetype.Ranged)
            {
                ai.rangedAttackRange = 8f;
                ai.projectileSpeed = 10f;
                ai.projectilePrefab = null;
            }

            return enemy;
        }

        private void EnsureGlobalManagers(List<GameObject> enemyTemplates)
        {
            GameObject managersRoot = GameObject.Find("GlobalManagers");
            if (managersRoot == null)
            {
                managersRoot = new GameObject("GlobalManagers");
            }

            DontDestroyOnLoad(managersRoot);

            UIManager uiManager = managersRoot.GetComponent<UIManager>();
            if (uiManager == null)
            {
                managersRoot.AddComponent<UIManager>();
            }

            DifficultyManager difficultyManager = managersRoot.GetComponent<DifficultyManager>();
            if (difficultyManager == null)
            {
                managersRoot.AddComponent<DifficultyManager>();
            }

            VFXPool vfxPool = managersRoot.GetComponent<VFXPool>();
            if (vfxPool == null)
            {
                managersRoot.AddComponent<VFXPool>();
            }

            CombatFeedbackFX feedbackFX = managersRoot.GetComponent<CombatFeedbackFX>();
            if (feedbackFX == null)
            {
                managersRoot.AddComponent<CombatFeedbackFX>();
            }

            EnemyManager enemyManager = managersRoot.GetComponent<EnemyManager>();
            if (enemyManager == null)
            {
                enemyManager = managersRoot.AddComponent<EnemyManager>();
            }

            if (enemyTemplates.Count >= 3)
            {
                enemyManager.fastWeakPrefab = enemyTemplates[0];
                enemyManager.slowStrongPrefab = enemyTemplates[1];
                enemyManager.rangedPrefab = enemyTemplates[2];
            }

            WaveManager waveManager = managersRoot.GetComponent<WaveManager>();
            if (waveManager == null)
            {
                waveManager = managersRoot.AddComponent<WaveManager>();
            }

            if (waveManager.waveConfig == null)
            {
                waveManager.waveConfig = WaveConfig.CreateDefault();
            }
        }

        private void EnsureEnemySpawner(List<GameObject> enemyTemplates)
        {
            EnemySpawner spawner = Object.FindAnyObjectByType<EnemySpawner>();
            if (spawner == null)
            {
                GameObject spawnerObject = new GameObject("EnemySpawner");
                spawner = spawnerObject.AddComponent<EnemySpawner>();
            }

            if (spawner.enemyPrefabs == null)
            {
                spawner.enemyPrefabs = new List<GameObject>();
            }

            spawner.enemyPrefabs.Clear();
            spawner.enemyPrefabs.AddRange(enemyTemplates);
        }

        private void EnsureCamera(Transform playerTransform)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                mainCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 6f;
            mainCamera.transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, -10f);

            CameraFollow follow = mainCamera.GetComponent<CameraFollow>();
            if (follow == null)
            {
                follow = mainCamera.gameObject.AddComponent<CameraFollow>();
            }

            follow.target = playerTransform;
            follow.followSpeed = 6f;
            follow.deadZoneX = 0.4f;
            follow.deadZoneY = 0.35f;
        }

        private void AutoStartWaves()
        {
            WaveManager waveManager = Object.FindAnyObjectByType<WaveManager>();
            if (waveManager == null)
            {
                return;
            }

            if (waveManager.State == WaveState.Inactive || waveManager.State == WaveState.Completed)
            {
                waveManager.StartWaves(1);
            }
        }

        private GameObject CreateProjectileTemplate(string name, Color color)
        {
            GameObject existing = GameObject.Find(name);
            if (existing != null)
            {
                return existing;
            }

            GameObject projectile = new GameObject(name);
            projectile.transform.position = new Vector3(TemplateOffset, TemplateOffset, 0f);
            DontDestroyOnLoad(projectile);

            SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
            renderer.color = color;
            renderer.sortingOrder = 5;

            CircleCollider2D collider = projectile.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.15f;

            Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.bodyType = RigidbodyType2D.Kinematic;

            return projectile;
        }

        private static void TrySetTag(GameObject gameObject, string tag)
        {
            try
            {
                gameObject.tag = tag;
            }
            catch (UnityException)
            {
                // The tag may not exist yet. Fallback lookups are handled in gameplay scripts.
            }
        }
    }
}
