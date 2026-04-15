using UnityEngine;
using UnityEngine.SceneManagement;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Generation;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// Fully programmatic game bootstrapper - NO manual prefab assignment.
    /// Uses AssetLoader for all assets, creates procedural fallbacks if needed.
    /// </summary>
    public class ProceduralBootstrap : MonoBehaviour
    {
        public static ProceduralBootstrap Instance { get; private set; }

        [Header("Generation Settings")]
        [SerializeField] private bool generateDungeon = true;
        [SerializeField] private int dungeonSeed = 0;
        [SerializeField] private int roomCount = 8;

        [Header("Game Settings")]
        [SerializeField] private bool autoStartWaves = true;
        [SerializeField] private float waveStartDelay = 2f;

        // Runtime references
        private GameObject playerInstance;
        private EnemyManager enemyManager;
        private WaveManager waveManager;
        private SimpleDungeonGenerator dungeonGenerator;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Preload assets
            AssetLoader.PreloadAssets();
        }

        private void Start()
        {
            StartCoroutine(InitializeGame());
        }

        private System.Collections.IEnumerator InitializeGame()
        {
            Debug.Log("╔════════════════════════════════════════╗");
            Debug.Log("║  PROCEDURAL BOOTSTRAP - Starting...    ║");
            Debug.Log("╚════════════════════════════════════════╝");

            yield return null;

            // 1. Generate world
            if (generateDungeon)
            {
                GenerateWorld();
            }

            // 2. Setup managers
            SetupManagers();

            // 3. Spawn player
            SpawnPlayer();

            // 4. Setup camera
            SetupCamera();

            // 5. Start waves
            if (autoStartWaves)
            {
                yield return new WaitForSeconds(waveStartDelay);
                StartWaveSystem();
            }

            Debug.Log("╔════════════════════════════════════════╗");
            Debug.Log("║  GAME READY!                           ║");
            Debug.Log("║  Controls: WASD + Mouse Aim + Click    ║");
            Debug.Log("╚════════════════════════════════════════╝");
        }

        #region World Generation

        private void GenerateWorld()
        {
            Debug.Log("[ProceduralBootstrap] Generating world...");

            // Find or create generator
            dungeonGenerator = Object.FindAnyObjectByType<SimpleDungeonGenerator>();
            if (dungeonGenerator == null)
            {
                GameObject genObj = new GameObject("DungeonGenerator");
                dungeonGenerator = genObj.AddComponent<SimpleDungeonGenerator>();
            }

            dungeonGenerator.roomCount = roomCount;
            dungeonGenerator.Generate(dungeonSeed);
        }

        #endregion

        #region Manager Setup

        private void SetupManagers()
        {
            // EnemyManager
            enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            if (enemyManager == null)
            {
                GameObject managerObj = new GameObject("EnemyManager");
                enemyManager = managerObj.AddComponent<EnemyManager>();
                Debug.Log("[ProceduralBootstrap] Created EnemyManager");
            }

            // Assign prefabs using AssetLoader
            AssignEnemyPrefabs();

            // WaveManager
            waveManager = Object.FindAnyObjectByType<WaveManager>();
            if (waveManager == null)
            {
                GameObject waveObj = new GameObject("WaveManager");
                waveManager = waveObj.AddComponent<WaveManager>();
                Debug.Log("[ProceduralBootstrap] Created WaveManager");
            }

            // Ensure WaveSpawner
            WaveSpawner spawner = waveManager.GetComponent<WaveSpawner>();
            if (spawner == null)
            {
                spawner = waveManager.gameObject.AddComponent<WaveSpawner>();
            }
            spawner.enemyManager = enemyManager;
        }

        private void AssignEnemyPrefabs()
        {
            if (enemyManager == null) return;

            // Use AssetLoader - no manual assignment needed!
            enemyManager.fastWeakPrefab = AssetLoader.GetEnemyPrefab("FastWeak");
            enemyManager.slowStrongPrefab = AssetLoader.GetEnemyPrefab("SlowStrong");
            enemyManager.rangedPrefab = AssetLoader.GetEnemyPrefab("Ranged");

            Debug.Log("[ProceduralBootstrap] Assigned enemy prefabs via AssetLoader");
        }

        #endregion

        #region Player Spawn

        private void SpawnPlayer()
        {
            Vector3 spawnPos = Vector3.zero;

            // Get spawn position from dungeon
            if (dungeonGenerator != null)
            {
                spawnPos = dungeonGenerator.GetPlayerSpawnPosition();
            }

            // Try to load player prefab
            GameObject playerPrefab = AssetLoader.GetPlayerPrefab();

            if (playerPrefab != null)
            {
                playerInstance = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
                playerInstance.name = "Player";
                Debug.Log($"[ProceduralBootstrap] Spawned player at {spawnPos}");
            }
            else
            {
                // Create player from scratch
                playerInstance = CreatePlayerFromScratch(spawnPos);
                Debug.Log("[ProceduralBootstrap] Created player from scratch");
            }

            playerInstance.tag = "Player";
            EnsurePlayerComponents(playerInstance);
        }

        private GameObject CreatePlayerFromScratch(Vector3 position)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = position;
            player.tag = "Player";

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 0f;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            return player;
        }

        private void EnsurePlayerComponents(GameObject player)
        {
            // SpriteRenderer
            if (player.GetComponent<SpriteRenderer>() == null)
            {
                SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
                sr.sprite = CreateCircleSprite(Color.green, 32);
                sr.sortingOrder = 10;
            }

            // HitDetection
            if (player.GetComponent<HitDetection>() == null)
            {
                HitDetection hd = player.AddComponent<HitDetection>();
                hd.maxHealth = 100f;
                hd.currentHealth = 100f;
                hd.isPlayer = true;
            }

            // PlayerController
            if (player.GetComponent<PlayerController>() == null)
            {
                player.AddComponent<PlayerController>();
            }

            // RangedWeapon (simple weapon)
            if (player.GetComponent<RangedWeapon>() == null)
            {
                RangedWeapon weapon = player.AddComponent<RangedWeapon>();
                weapon.cooldown = 0.22f;
                weapon.damage = 12f;
                weapon.projectileSpeed = 18f;
                weapon.projectileLifetime = 2.5f;
                weapon.projectilePrefab = AssetLoader.GetProjectilePrefab();
            }
        }

        #endregion

        #region Camera Setup

        private void SetupCamera()
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }

            mainCam.orthographic = true;
            mainCam.orthographicSize = 10f;
            mainCam.backgroundColor = new Color(0.02f, 0.02f, 0.05f);

            // Position camera over player
            if (playerInstance != null)
            {
                mainCam.transform.position = new Vector3(
                    playerInstance.transform.position.x,
                    playerInstance.transform.position.y,
                    -10f
                );
            }

            // Add CameraFollow
            CameraFollow cf = mainCam.GetComponent<CameraFollow>();
            if (cf == null)
            {
                cf = mainCam.gameObject.AddComponent<CameraFollow>();
            }
            if (playerInstance != null)
            {
                cf.target = playerInstance.transform;
            }
        }

        #endregion

        #region Wave System

        private void StartWaveSystem()
        {
            if (waveManager != null)
            {
                if (waveManager.waveConfig == null)
                {
                    waveManager.waveConfig = WaveConfig.CreateDefault();
                }
                waveManager.StartWaves(1);
                Debug.Log("[ProceduralBootstrap] Started wave system");
            }
        }

        #endregion

        #region Utilities

        private Sprite CreateCircleSprite(Color color, int size)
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

        [ContextMenu("Restart Game")]
        public void RestartGame()
        {
            AssetLoader.ClearCache();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        #endregion
    }
}
