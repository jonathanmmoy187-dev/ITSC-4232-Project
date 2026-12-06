using System.Collections.Generic;
using UnityEngine;

//Place these around the map. Every few levels one is picked at random to spawn a boss.
public class BossSpawner : MonoBehaviour
{
    [Header("Bosses")]
    [SerializeField] private List<EnemyController> bossPrefabs = new List<EnemyController>();
    [SerializeField] private Transform bossContainer;

    [Header("Timing")]
    [Min(1)] [SerializeField] private int levelsBetweenBosses = 5;

    [Header("Difficulty")]
    [SerializeField] private float healthGrowthPerLevel = 0.2f;

    //Lets the UI know a boss spawned
    public static event System.Action<EnemyController> OnBossSpawned;

    //All boss spawners in the scene
    private static readonly List<BossSpawner> allSpawners = new List<BossSpawner>();

    private PlayerExperience experience;

    private void OnEnable()
    {
        allSpawners.Add(this);
    }

    private void OnDisable()
    {
        allSpawners.Remove(this);
    }

    private void Start()
    {
        experience = PlayerExperience.Instance;
        if (experience == null)
        {
            Debug.LogWarning("BossSpawner: no PlayerExperience found in the scene.", this);
            return;
        }

        experience.OnLevelUp += HandleLevelUp;
    }

    private void OnDestroy()
    {
        if (experience != null)
            experience.OnLevelUp -= HandleLevelUp;
    }

    private void HandleLevelUp(int newLevel)
    {
        //Only the first spawner picks, so only one boss spawns
        if (allSpawners.Count == 0 || allSpawners[0] != this) return;
        if (newLevel % levelsBetweenBosses != 0) return;

        //Skip spawners with no boss set
        List<BossSpawner> usable = new List<BossSpawner>();
        foreach (BossSpawner spawner in allSpawners)
        {
            if (spawner != null && spawner.HasBoss())
                usable.Add(spawner);
        }

        if (usable.Count == 0)
        {
            Debug.LogWarning("BossSpawner: level " + newLevel + " reached, but no spawner has a Boss Prefab assigned.", this);
            return;
        }

        BossSpawner chosen = usable[Random.Range(0, usable.Count)];
        chosen.SpawnBoss(newLevel);
    }

    private bool HasBoss()
    {
        foreach (EnemyController prefab in bossPrefabs)
            if (prefab != null) return true;
        return false;
    }

    private void SpawnBoss(int level)
    {
        List<EnemyController> valid = new List<EnemyController>();
        foreach (EnemyController prefab in bossPrefabs)
            if (prefab != null) valid.Add(prefab);

        EnemyController bossPrefab = valid[Random.Range(0, valid.Count)];
        EnemyController boss = Instantiate(bossPrefab, transform.position, Quaternion.identity, bossContainer);

        //Bosses get more health as the run goes on
        float healthMultiplier = 1f + (level - 1) * healthGrowthPerLevel;
        boss.ScaleHealth(healthMultiplier);

        OnBossSpawned?.Invoke(boss);
    }

    //Shows the spawn point in the Scene view
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.1f);
        Gizmos.DrawWireSphere(transform.position, 0.75f);
        Gizmos.DrawLine(transform.position + Vector3.left * 0.75f, transform.position + Vector3.right * 0.75f);
        Gizmos.DrawLine(transform.position + Vector3.up * 0.75f, transform.position + Vector3.down * 0.75f);
    }
}
