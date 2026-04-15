using UnityEngine;
using UnityEngine.SceneManagement;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Generation;

namespace SciFiRogueLite.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Dungeon Generation")]
        [SerializeField] private bool generateDungeon = true;
        [SerializeField] private int dungeonSeed = 0; // 0 = random
        [SerializeField] private int roomCount = 8;

        [Header("Player Settings")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private Vector3 playerSpawnPosition = Vector3.zero;

        [Header("Auto Start")]
        [SerializeField] private bool autoStartWaves = true;
        [SerializeField] private float waveStartDelay = 2f;

        [Header("Visual Fallbacks")]
        [SerializeField] private Color playerColor = Color.green;
        [SerializeField] private Color fastWeakColor = Color.red;
        [SerializeField] private Color slowStrongColor = new Color(0.5f, 0f, 0.5f);
        [SerializeField] private Color rangedColor = Color.yellow;

        public static GameBootstrap Instance { get; private set; }

        private GameObject playerInstance;
        private EnemyManager enemyManager;
        private WaveManager waveManager;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            StartCoroutine(InitializeGame());
        }

        private System.Collections.IEnumerator InitializeGame()
        {
            Debug.Log("[GameBootstrap] Initializing game...");

            yield return null;

            // Generate dungeon first
            if (generateDungeon)
            {
                GenerateDungeon();
            }

            SetupManagers();
            SpawnPlayer();
            EnsureVisuals();
            SetupCamera();

            if (autoStartWaves)
            {
                yield return new WaitForSeconds(waveStartDelay);
                StartWaveSystem();
            }

            Debug.Log("[GameBootstrap] Game initialized! Press PLAY to test.");
        }

        private void GenerateDungeon()
        {
            SimpleDungeonGenerator generator = Object.FindAnyObjectByType<SimpleDungeonGenerator>();
            if (generator == null)
            {
                GameObject genObj = new GameObject("DungeonGenerator");
                generator = genObj.AddComponent<SimpleDungeonGenerator>();
                generator.roomCount = roomCount;
            }

            generator.Generate(dungeonSeed);

            // Update player spawn position from dungeon
            playerSpawnPosition = generator.GetPlayerSpawnPosition();
            Debug.Log($"[GameBootstrap] Dungeon generated. Player spawn: {playerSpawnPosition}");
        }

        private void SetupManagers()
        {
            enemyManager = Object.FindAnyObjectByType<EnemyManager>();
            if (enemyManager == null)
            {
                GameObject managerObj = new GameObject("EnemyManager");
                enemyManager = managerObj.AddComponent<EnemyManager>();
                Debug.Log("[GameBootstrap] Created EnemyManager");
            }

            waveManager = Object.FindAnyObjectByType<WaveManager>();
            if (waveManager == null)
            {
                GameObject waveObj = new GameObject("WaveManager");
                waveManager = waveObj.AddComponent<WaveManager>();
                Debug.Log("[GameBootstrap] Created WaveManager");
            }

            var spawner = Object.FindAnyObjectByType<WaveSpawner>();
            if (spawner == null && waveManager != null)
            {
                spawner = waveManager.gameObject.AddComponent<WaveSpawner>();
                Debug.Log("[GameBootstrap] Created WaveSpawner");
            }

            if (spawner != null && spawner.enemyManager == null)
            {
                spawner.enemyManager = enemyManager;
            }
        }

        private void SpawnPlayer()
        {
            PlayerController existingPlayer = Object.FindAnyObjectByType<PlayerController>();

            if (existingPlayer != null)
            {
                playerInstance = existingPlayer.gameObject;
                Debug.Log($"[GameBootstrap] Player already exists: {playerInstance.name}");
            }
            else if (playerPrefab != null)
            {
                playerInstance = Instantiate(playerPrefab, playerSpawnPosition, Quaternion.identity);
                playerInstance.name = "Player";
                Debug.Log("[GameBootstrap] Spawned player from prefab");
            }
            else
            {
                playerInstance = CreateDefaultPlayer();
                Debug.Log("[GameBootstrap] Created default player (no prefab assigned)");
            }

            if (playerInstance != null)
            {
                playerInstance.tag = "Player";
                EnsurePlayerComponents(playerInstance);
            }
        }

        private GameObject CreateDefaultPlayer()
        {
            GameObject player = new GameObject("Player");
            player.transform.position = playerSpawnPosition;
            player.tag = "Player";

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.linearDamping = 0f; // No drag - smooth movement!

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            player.AddComponent<PlayerController>();

            return player;
        }

        private void EnsurePlayerComponents(GameObject player)
        {
            if (player.GetComponent<SpriteRenderer>() == null)
            {
                SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
                sr.sprite = CreateCircleSprite(playerColor, 64);
                sr.sortingOrder = 10;
            }

            if (player.GetComponent<HitDetection>() == null)
            {
                HitDetection hd = player.AddComponent<HitDetection>();
                hd.maxHealth = 100f;
                hd.currentHealth = 100f;
                hd.isPlayer = true;
            }

            RangedWeapon weapon = player.GetComponent<RangedWeapon>();
            if (weapon == null)
            {
                weapon = player.AddComponent<RangedWeapon>();
                weapon.cooldown = 0.22f;
                weapon.damage = 12f;
                weapon.projectileSpeed = 18f;
                weapon.projectileLifetime = 2.5f;
            }
        }

        private void EnsureVisuals()
        {
            if (enemyManager != null)
            {
                EnsurePrefabVisual(enemyManager.fastWeakPrefab, fastWeakColor, 0.8f);
                EnsurePrefabVisual(enemyManager.slowStrongPrefab, slowStrongColor, 1.2f);
                EnsurePrefabVisual(enemyManager.rangedPrefab, rangedColor, 1f);
            }
        }

        private void EnsurePrefabVisual(GameObject prefab, Color color, float scale)
        {
            if (prefab == null) return;

            var sr = prefab.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
            {
                Debug.Log($"[GameBootstrap] Adding visual to {prefab.name}");
            }
        }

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
            mainCam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);

            if (playerInstance != null)
            {
                mainCam.transform.position = new Vector3(
                    playerInstance.transform.position.x,
                    playerInstance.transform.position.y,
                    -10f
                );
            }
        }

        private void StartWaveSystem()
        {
            if (waveManager != null)
            {
                if (waveManager.waveConfig == null)
                {
                    waveManager.waveConfig = WaveConfig.CreateDefault();
                    Debug.Log("[GameBootstrap] Created default WaveConfig");
                }

                waveManager.StartWaves(1);
                Debug.Log("[GameBootstrap] Started wave system");
            }
            else
            {
                Debug.LogError("[GameBootstrap] No WaveManager found!");
            }
        }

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

        [ContextMenu("Force Restart Game")]
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
