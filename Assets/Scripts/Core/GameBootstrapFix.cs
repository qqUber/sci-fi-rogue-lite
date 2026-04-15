using UnityEngine;
using UnityEngine.SceneManagement;
using SciFiRogueLite.Combat;
using SciFiRogueLite.Waves;
using SciFiRogueLite.Generation;

namespace SciFiRogueLite.Core
{
    /// <summary>
    /// FIXED GameBootstrap - ensures enemies spawn with visuals, player respawns on death.
    /// Implements GDD requirements: max 17 enemies, proper prefab assignment.
    /// </summary>
    public class GameBootstrapFix : MonoBehaviour
    {
        // GDD 1.1: Maximum enemies on screen = 17
        private const int MAX_ENEMIES_GDD = 17;
        
        // GDD 2.2: Invulnerability values
        private const float I_FRAMES_DURATION = 0.63f;
        private const float KNOCKBACK_FORCE = 12.5f;
        
        [Header("Dungeon Generation")]
        [SerializeField] private bool generateDungeon = true;
        [SerializeField] private int dungeonSeed = 0;
        [SerializeField] private int roomCount = 8;

        [Header("Auto Start")]
        [SerializeField] private bool autoStartWaves = true;
        [SerializeField] private float waveStartDelay = 2f;

        [Header("Visual Colors")]
        [SerializeField] private Color playerColor = Color.green;
        [SerializeField] private Color fastWeakColor = Color.red;
        [SerializeField] private Color slowStrongColor = new Color(0.5f, 0f, 0.5f);
        [SerializeField] private Color rangedColor = Color.yellow;
        [SerializeField] private Color projectileColor = Color.cyan;

        public static GameBootstrapFix Instance { get; private set; }

        private GameObject playerInstance;
        private EnemyManager enemyManager;
        private WaveManager waveManager;
        private SimpleDungeonGenerator dungeonGenerator;
        private Vector3 lastSpawnPosition;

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
        Debug.Log("[GameBootstrapFix] Initializing game with GDD compliance...");

        yield return null;

        // 1. Generate dungeon
        if (generateDungeon)
        {
            GenerateDungeon();
        }

        // 2. Setup managers with GDD-compliant values
        SetupManagers();

        // 3. Initialize ObjectPools (GDD 12.1)
        InitializePools();

        // 4. Create procedural enemy prefabs
        CreateProceduralEnemyPrefabs();

        // 5. Spawn player
        SpawnPlayer();

        // 6. Setup camera
        SetupCamera();

        // 7. Start waves
        if (autoStartWaves)
        {
            yield return new WaitForSeconds(waveStartDelay);
            StartWaveSystem();
        }

        Debug.Log("[GameBootstrapFix] Game initialized! WASD to move, Mouse to aim, Click to attack, Shift to dash.");
    }

        private void GenerateDungeon()
        {
            dungeonGenerator = Object.FindAnyObjectByType<SimpleDungeonGenerator>();
            if (dungeonGenerator == null)
            {
                GameObject genObj = new GameObject("DungeonGenerator");
                dungeonGenerator = genObj.AddComponent<SimpleDungeonGenerator>();
                dungeonGenerator.roomCount = roomCount;
            }

            dungeonGenerator.Generate(dungeonSeed);
            lastSpawnPosition = dungeonGenerator.GetPlayerSpawnPosition();
            Debug.Log($"[GameBootstrapFix] Dungeon generated. Spawn position: {lastSpawnPosition}");
        }

    private void SetupManagers()
    {
        // EnemyManager with GDD-compliant max enemies
        enemyManager = Object.FindAnyObjectByType<EnemyManager>();
        if (enemyManager == null)
        {
            GameObject managerObj = new GameObject("EnemyManager");
            enemyManager = managerObj.AddComponent<EnemyManager>();
        }
        enemyManager.maxEnemies = MAX_ENEMIES_GDD; // GDD 1.1: max 17 enemies
        Debug.Log($"[GameBootstrapFix] EnemyManager configured: maxEnemies={MAX_ENEMIES_GDD}");

        // WaveManager
        waveManager = Object.FindAnyObjectByType<WaveManager>();
        if (waveManager == null)
        {
            GameObject waveObj = new GameObject("WaveManager");
            waveManager = waveObj.AddComponent<WaveManager>();
        }

        // WaveSpawner
        var spawner = Object.FindAnyObjectByType<WaveSpawner>();
        if (spawner == null)
        {
            spawner = waveManager.gameObject.AddComponent<WaveSpawner>();
        }
        spawner.enemyManager = enemyManager;
    }

    /// <summary>
    /// Initialize ObjectPools for combat (GDD 12.1).
    /// </summary>
    private void InitializePools()
    {
        // Create EnemyPool if not present
        EnemyPool enemyPool = Object.FindAnyObjectByType<EnemyPool>();
        if (enemyPool == null)
        {
            GameObject poolObj = new GameObject("EnemyPool");
            enemyPool = poolObj.AddComponent<EnemyPool>();
            enemyPool.poolSize = MAX_ENEMIES_GDD + 3; // Slightly larger than max enemies
        }

        // Create ProjectilePool if not present
        ProjectilePool projPool = Object.FindAnyObjectByType<ProjectilePool>();
        if (projPool == null)
        {
            GameObject poolObj = new GameObject("ProjectilePool");
            projPool = poolObj.AddComponent<ProjectilePool>();
            projPool.initialPoolSize = 50;
        }

        // Create TimeManager if not present
        TimeManager timeMgr = Object.FindAnyObjectByType<TimeManager>();
        if (timeMgr == null)
        {
            GameObject timeObj = new GameObject("TimeManager");
            timeObj.AddComponent<TimeManager>();
        }

        Debug.Log("[GameBootstrapFix] ObjectPools initialized (GDD 12.1 compliant)");
    }

    /// <summary>
    /// Create procedural enemy prefabs with sprites - NO manual Unity work needed.
    /// Also configures the EnemyPool with prefabs.
    /// </summary>
    private void CreateProceduralEnemyPrefabs()
    {
        if (enemyManager == null) return;

        // Create FastWeak enemy prefab or fix sprite if existing
        if (enemyManager.fastWeakPrefab == null)
        {
            enemyManager.fastWeakPrefab = CreateEnemyPrefab("FastWeakEnemy", fastWeakColor, 0.8f,
                new EnemyStats { moveSpeed = 5f, maxHealth = 30f, damage = 5f, attackRange = 1.5f });
            Debug.Log("[GameBootstrapFix] Created FastWeakEnemy prefab");
        }
        else
        {
            EnsureEnemyPrefabSprite(enemyManager.fastWeakPrefab, fastWeakColor, 0.8f);
            Debug.Log("[GameBootstrapFix] Fixed FastWeakEnemy sprite");
        }

        // Create SlowStrong enemy prefab or fix sprite if existing
        if (enemyManager.slowStrongPrefab == null)
        {
            enemyManager.slowStrongPrefab = CreateEnemyPrefab("SlowStrongEnemy", slowStrongColor, 1.2f,
                new EnemyStats { moveSpeed = 2f, maxHealth = 100f, damage = 20f, attackRange = 1f });
            Debug.Log("[GameBootstrapFix] Created SlowStrongEnemy prefab");
        }
        else
        {
            EnsureEnemyPrefabSprite(enemyManager.slowStrongPrefab, slowStrongColor, 1.2f);
            Debug.Log("[GameBootstrapFix] Fixed SlowStrongEnemy sprite");
        }

        // Create Ranged enemy prefab or fix sprite if existing
        if (enemyManager.rangedPrefab == null)
        {
            enemyManager.rangedPrefab = CreateEnemyPrefab("RangedEnemy", rangedColor, 1f,
                new EnemyStats { moveSpeed = 3f, maxHealth = 40f, damage = 8f, attackRange = 8f });
            Debug.Log("[GameBootstrapFix] Created RangedEnemy prefab");
        }
        else
        {
            EnsureEnemyPrefabSprite(enemyManager.rangedPrefab, rangedColor, 1f);
            Debug.Log("[GameBootstrapFix] Fixed RangedEnemy sprite");
        }

        // Configure EnemyPool with prefabs
        EnemyPool enemyPool = Object.FindAnyObjectByType<EnemyPool>();
        if (enemyPool != null)
        {
            enemyPool.fastWeakPrefab = enemyManager.fastWeakPrefab;
            enemyPool.slowStrongPrefab = enemyManager.slowStrongPrefab;
            enemyPool.rangedPrefab = enemyManager.rangedPrefab;
            enemyPool.Initialize();
            Debug.Log("[GameBootstrapFix] EnemyPool configured and initialized");
        }
    }

        private GameObject CreateEnemyPrefab(string name, Color color, float scale, EnemyStats stats)
        {
            GameObject prefab = new GameObject(name);
            prefab.SetActive(false); // Prefabs should be inactive

            // Transform
            prefab.transform.localScale = new Vector3(scale, scale, 1f);

            // Rigidbody2D
            Rigidbody2D rb = prefab.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Collider
            CircleCollider2D col = prefab.AddComponent<CircleCollider2D>();
            col.radius = 0.28f; // GDD 4.1: Normal Enemy hitbox radius

            // Sprite
            SpriteRenderer sr = prefab.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(color, 32);
        sr.sortingOrder = 5;

        // EnemyAI
        EnemyAI ai = prefab.AddComponent<EnemyAI>();
        ai.moveSpeed = stats.moveSpeed;
        ai.maxHealth = stats.maxHealth;
        ai.damage = stats.damage;
        ai.attackRange = stats.attackRange;

        // HitDetection with GDD values
        HitDetection hd = prefab.AddComponent<HitDetection>();
        hd.maxHealth = stats.maxHealth;
        hd.currentHealth = stats.maxHealth;
        hd.invincibilityFrames = I_FRAMES_DURATION;
        hd.knockbackForce = KNOCKBACK_FORCE;
        hd.isPlayer = false;

        return prefab;
    }

    /// <summary>
    /// Ensure existing prefab has a valid sprite (fixes null sprite references).
    /// </summary>
    private void EnsureEnemyPrefabSprite(GameObject prefab, Color color, float scale)
    {
        if (prefab == null) return;

        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = prefab.AddComponent<SpriteRenderer>();
        }

        if (sr.sprite == null)
        {
            sr.sprite = CreateCircleSprite(color, 32);
        }

        sr.sortingOrder = 5;
        prefab.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void SpawnPlayer()
    {
        PlayerController existingPlayer = Object.FindAnyObjectByType<PlayerController>();

        if (existingPlayer != null)
        {
            playerInstance = existingPlayer.gameObject;
        }
        else
        {
            playerInstance = CreatePlayer();
        }

        playerInstance.tag = "Player";
        playerInstance.transform.position = lastSpawnPosition;

        // Subscribe to player death for respawn
        HitDetection hd = playerInstance.GetComponent<HitDetection>();
        if (hd != null)
        {
            hd.OnDeath += OnPlayerDeath;
        }

        // Configure ProjectilePool with player projectile prefab
        ProjectilePool projPool = Object.FindAnyObjectByType<ProjectilePool>();
        if (projPool != null)
        {
            GameObject playerProjPrefab = CreateProjectilePrefab();
            projPool.SetPlayerProjectilePrefab(playerProjPrefab);
            projPool.Initialize();
            Debug.Log("[GameBootstrapFix] ProjectilePool configured and initialized");
        }

        Debug.Log($"[GameBootstrapFix] Player spawned at {lastSpawnPosition}");
    }

    private GameObject CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";

        // Rigidbody2D
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 0f;

        // Collider - GDD 4.1: Player hitbox 0.32
        CircleCollider2D col = player.AddComponent<CircleCollider2D>();
        col.radius = 0.32f;

        // Sprite
        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(playerColor, 64);
        sr.sortingOrder = 10;

        // PlayerController
        player.AddComponent<PlayerController>();

        // HitDetection with GDD values
        HitDetection hd = player.AddComponent<HitDetection>();
        hd.maxHealth = 100f;
        hd.currentHealth = 100f;
        hd.invincibilityFrames = I_FRAMES_DURATION;
        hd.knockbackForce = KNOCKBACK_FORCE;
        hd.isPlayer = true;

        // PlayerDash - GDD 9.2: 0.2s invulnerability during dash
        PlayerDash dash = player.AddComponent<PlayerDash>();
        dash.dashSpeed = 25f;
        dash.dashDuration = 0.2f;
        dash.dashCooldown = 0.5f;

        // RangedWeapon with procedural projectile
        RangedWeapon weapon = player.AddComponent<RangedWeapon>();
        weapon.cooldown = 0.25f;
        weapon.damage = 15f;
        weapon.projectileSpeed = 18f;
        weapon.projectileLifetime = 2.5f;
        weapon.projectilePrefab = CreateProjectilePrefab();

        Debug.Log("[GameBootstrapFix] Created player with PlayerDash component");
        return player;
    }

        private GameObject CreateProjectilePrefab()
        {
            GameObject proj = new GameObject("PlayerProjectile");
            proj.tag = "Projectile";
            proj.SetActive(false);

            // Rigidbody2D
            Rigidbody2D rb = proj.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Collider - GDD 4.1: Player Projectile hitbox 0.16
            CircleCollider2D col = proj.AddComponent<CircleCollider2D>();
            col.radius = 0.16f;
            col.isTrigger = true;

            // Sprite
            SpriteRenderer sr = proj.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite(projectileColor, 16);
            sr.sortingOrder = 15;

            // Projectile component
            proj.AddComponent<Projectile>();

            return proj;
        }

        private void OnPlayerDeath()
        {
            Debug.Log("[GameBootstrapFix] Player died - respawning in 1 second...");
            StartCoroutine(RespawnPlayer());
        }

        private System.Collections.IEnumerator RespawnPlayer()
        {
            yield return new WaitForSeconds(1f);

            // Reset player position and health
            if (playerInstance != null)
            {
                playerInstance.transform.position = lastSpawnPosition;
                HitDetection hd = playerInstance.GetComponent<HitDetection>();
                if (hd != null)
                {
                    hd.currentHealth = hd.maxHealth;
                    hd.enabled = true;
                }
                SpriteRenderer sr = playerInstance.GetComponent<SpriteRenderer>();
                if (sr != null) sr.enabled = true;
                
                Debug.Log("[GameBootstrapFix] Player respawned!");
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
        mainCam.orthographicSize = 12f; // Larger view to see more dungeon
        mainCam.backgroundColor = new Color(0.05f, 0.05f, 0.1f); // Slightly brighter background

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
            // Check if waves already started (avoid double-start)
            if (waveManager.State != Waves.WaveState.Inactive && 
                waveManager.State != Waves.WaveState.Completed)
            {
                Debug.Log($"[GameBootstrapFix] Waves already active (State={waveManager.State}), skipping start");
                return;
            }

            if (waveManager.waveConfig == null)
            {
                waveManager.waveConfig = WaveConfig.CreateDefault();
            }
            waveManager.StartWaves(1);
            Debug.Log("[GameBootstrapFix] Wave system started");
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

        private struct EnemyStats
        {
            public float moveSpeed;
            public float maxHealth;
            public float damage;
            public float attackRange;
        }
    }
}
