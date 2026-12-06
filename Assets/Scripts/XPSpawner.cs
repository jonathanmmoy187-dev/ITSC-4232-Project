using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

//Spawns a pickup (like BigXP or a HealthPickup) around this spawner once enough time has passed.
//Only spawns on ground tiles. Place it where you want the XP to show up.
public class XPSpawner : MonoBehaviour
{
    [Header("Pickup")]
    [SerializeField] private GameObject pickupPrefab;
    [SerializeField] private Transform container;

    [Header("Timing")]
    //Seconds into the run before the first one spawns
    [SerializeField] private float startTime = 60f;
    //Seconds between spawns after that (0 = only spawn once)
    [SerializeField] private float interval = 30f;
    [Min(1)] [SerializeField] private int maxAlive = 3;

    [Header("Position")]
    [SerializeField] private float minDistance = 0f;
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap blockedTilemap;

    private const int MaxPositionAttempts = 20;

    private readonly List<GameObject> alive = new List<GameObject>();
    private float timer;
    private float nextSpawnTime;
    private bool spawnedOnce;

    private void Start()
    {
        if (pickupPrefab == null || groundTilemap == null)
            Debug.LogWarning("XPSpawner: assign the Pickup Prefab and Ground Tilemap.", this);

        nextSpawnTime = startTime;
    }

    private void Update()
    {
        if (pickupPrefab == null || groundTilemap == null) return;
        if (spawnedOnce && interval <= 0f) return;

        timer += Time.deltaTime;
        if (timer < nextSpawnTime) return;

        nextSpawnTime = timer + interval;

        //Forget pickups that were collected
        alive.RemoveAll(gem => gem == null);
        if (alive.Count >= maxAlive) return;

        if (TryGetSpawnPosition(out Vector2 position))
        {
            alive.Add(Instantiate(pickupPrefab, position, Quaternion.identity, container));
            spawnedOnce = true;
        }
    }

    //Picks a random spot around the spawner that is on the ground and not blocked
    private bool TryGetSpawnPosition(out Vector2 position)
    {
        for (int i = 0; i < MaxPositionAttempts; i++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float distance = Random.Range(minDistance, maxDistance);
            Vector2 candidate = (Vector2)transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            Vector3Int cell = groundTilemap.WorldToCell(candidate);
            if (!groundTilemap.HasTile(cell)) continue;

            if (blockedTilemap != null && blockedTilemap.HasTile(blockedTilemap.WorldToCell(candidate)))
                continue;

            //Snap to the middle of the tile
            position = groundTilemap.GetCellCenterWorld(cell);
            return true;
        }

        position = default;
        return false;
    }

    //Shows the spawn area in the Scene view
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.4f, 1f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, maxDistance);
        if (minDistance > 0f)
            Gizmos.DrawWireSphere(transform.position, minDistance);
    }
}
