using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public EnemyController prefab;
        [Min(0f)] public float unlockTime = 0f;
        [Min(0f)] public float weight = 1f;
    }

    [Header("Enemies")]
    [SerializeField] private List<SpawnEntry> enemies = new List<SpawnEntry>();
    [SerializeField] private Transform enemyContainer;

    [Header("Spawn rate")]
    [SerializeField] private float startInterval = 1.5f;
    [SerializeField] private float minInterval = 0.3f;
    [SerializeField] private float rampDuration = 300f;
    [SerializeField] private int maxAlive = 150;

    [Header("Spawn position")]
    [SerializeField] private float spawnMargin = 2f;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap blockedTilemap;

    [Header("Difficulty")]
    [SerializeField] private float healthGrowthPerLevel = 0.2f;
    [SerializeField] private float speedGrowthPerLevel = 0.03f;
    [SerializeField] private float damageGrowthPerLevel = 0.1f;

    public float ElapsedTime { get; private set; }
    public int AliveCount { get; private set; }

    private const int MaxPositionAttempts = 10;

    private Camera cam;
    private float spawnTimer;

    private void Start()
    {
        cam = Camera.main;

        if (cam == null)
            Debug.LogWarning("EnemySpawner: no camera tagged MainCamera found.", this);
    }

    private void Update()
    {
        if (cam == null) return;

        ElapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        float interval = CurrentInterval();

        // A while loop so a long frame can't cause the spawner to fall behind.
        int spawnsThisFrame = 0;
        while (spawnTimer >= interval && spawnsThisFrame < 5)
        {
            spawnTimer -= interval;
            spawnsThisFrame++;
            TrySpawn();
        }

        // Don't build up a huge backlog while at the enemy cap.
        spawnTimer = Mathf.Min(spawnTimer, interval);
    }

    private float CurrentInterval()
    {
        float t = rampDuration > 0f ? Mathf.Clamp01(ElapsedTime / rampDuration) : 1f;
        return Mathf.Max(0.02f, Mathf.Lerp(startInterval, minInterval, t));
    }

    private void TrySpawn()
    {
        if (AliveCount >= maxAlive) return;

        EnemyController prefab = PickEnemy();
        if (prefab == null) return;

        if (!TryGetSpawnPosition(out Vector2 position)) return;

        EnemyController enemy = Instantiate(prefab, position, Quaternion.identity, enemyContainer);
        //Makes enemies have more health as run goes on
        float healthMultiplier = 1f;
        if (PlayerExperience.Instance != null)
            healthMultiplier += (PlayerExperience.Instance.Level - 1) * healthGrowthPerLevel;
        enemy.ScaleHealth(healthMultiplier);

        //Speed and damage also go up with level
        int levelsGained = PlayerExperience.Instance != null ? PlayerExperience.Instance.Level - 1 : 0;
        enemy.ScaleSpeed(1f + levelsGained * speedGrowthPerLevel);
        enemy.ScaleDamage(1f + levelsGained * damageGrowthPerLevel);

        AliveCount++;
        enemy.OnDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyController enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        AliveCount = Mathf.Max(0, AliveCount - 1);
    }

    // Picks one of the unlocked enemy types, favoring higher weights.
    private EnemyController PickEnemy()
    {
        float totalWeight = 0f;
        foreach (SpawnEntry entry in enemies)
        {
            if (IsAvailable(entry))
                totalWeight += entry.weight;
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.value * totalWeight;
        EnemyController last = null;

        foreach (SpawnEntry entry in enemies)
        {
            if (!IsAvailable(entry)) continue;

            last = entry.prefab;
            roll -= entry.weight;
            if (roll <= 0f)
                return entry.prefab;
        }

        return last;
    }

    private bool IsAvailable(SpawnEntry entry)
    {
        return entry != null && entry.prefab != null && entry.weight > 0f && ElapsedTime >= entry.unlockTime;
    }

    // Finds a point on a ring just outside the camera view, retrying if the point
    // isn't on valid ground (when tilemaps are assigned).
    private bool TryGetSpawnPosition(out Vector2 position)
    {
        Vector2 center = cam.transform.position;
        float radius = GetSpawnRadius();

        for (int i = 0; i < MaxPositionAttempts; i++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            Vector2 candidate = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            if (groundTilemap != null && !groundTilemap.HasTile(groundTilemap.WorldToCell(candidate)))
                continue;

            if (blockedTilemap != null && blockedTilemap.HasTile(blockedTilemap.WorldToCell(candidate)))
                continue;

            position = candidate;
            return true;
        }

        position = default;
        return false;   // no valid spot this time, skip this spawn
    }

    // Distance from the camera center to just past the corner of the screen,
    // so a spawn point on the ring is always off-screen.
    private float GetSpawnRadius()
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        return Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight) + spawnMargin;
    }

    // Shows the spawn ring in the Scene view when this object is selected.
    private void OnDrawGizmosSelected()
    {
        Camera c = cam != null ? cam : Camera.main;
        if (c == null) return;

        float halfHeight = c.orthographicSize;
        float halfWidth = halfHeight * c.aspect;
        float radius = Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight) + spawnMargin;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(c.transform.position, radius);
    }
}