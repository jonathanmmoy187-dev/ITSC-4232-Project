using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

//Handles winning the run: survive the timer, then beat the final boss.
//Put this on an empty GameObject in the Game scene.
public class RunManager : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float runDuration = 600f;   //10 minutes

    [Header("Final Boss")]
    [SerializeField] private EnemyController finalBossPrefab;
    //Where the boss spawns. If empty, it spawns near the player.
    [SerializeField] private Transform bossSpawnPoint;
    [SerializeField] private float spawnDistanceFromPlayer = 8f;
    [SerializeField] private float bossHealthMultiplier = 5f;
    [SerializeField] private string bossWarningMessage = "THE FINAL BOSS HAS ARRIVED!";
    //Removes the normal enemies when the final boss shows up
    [SerializeField] private bool clearEnemiesOnBoss = true;

    [Header("Victory Screen")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryTimeText;
    [SerializeField] private TMP_Text victoryCoinsText;
    [SerializeField] private int victoryBonusCoins = 100;
    [SerializeField] private float victoryDelay = 1.5f;
    [SerializeField] private string mainMenuSceneName = "Main_Menu";

    [Header("References (found automatically if left empty)")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private BossWarningUI bossWarning;

    public float TimeLeft => Mathf.Max(0f, runDuration - timer);
    public bool BossPhase { get; private set; }

    private float timer;
    private bool runOver;
    private PlayerController player;

    private void Awake()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.GetComponent<PlayerController>();
        if (player != null) player.OnDeath += HandlePlayerDeath;

        if (enemySpawner == null) enemySpawner = FindAnyObjectByType<EnemySpawner>();
        if (bossWarning == null) bossWarning = FindAnyObjectByType<BossWarningUI>();

        if (finalBossPrefab == null)
            Debug.LogWarning("RunManager: assign the Final Boss Prefab.", this);
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDeath -= HandlePlayerDeath;
    }

    private void Update()
    {
        if (runOver || BossPhase) return;

        timer += Time.deltaTime;
        if (timer >= runDuration)
            StartBossPhase();
    }

    private void StartBossPhase()
    {
        BossPhase = true;

        //Stop normal enemies from spawning
        if (enemySpawner != null)
            enemySpawner.enabled = false;

        if (clearEnemiesOnBoss)
        {
            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
                Destroy(enemy.gameObject);
        }

        if (finalBossPrefab == null || player == null) return;

        Vector2 position;
        if (bossSpawnPoint != null)
        {
            position = bossSpawnPoint.position;
        }
        else
        {
            float angle = Random.value * Mathf.PI * 2f;
            position = (Vector2)player.transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spawnDistanceFromPlayer;
        }

        EnemyController boss = Instantiate(finalBossPrefab, position, Quaternion.identity);
        boss.ScaleHealth(bossHealthMultiplier);
        boss.OnDied += HandleBossDied;

        if (bossWarning != null)
            bossWarning.Show(bossWarningMessage);
    }

    private void HandleBossDied(EnemyController boss)
    {
        boss.OnDied -= HandleBossDied;
        if (runOver) return;

        runOver = true;
        StartCoroutine(ShowVictory());
    }

    private void HandlePlayerDeath()
    {
        //Game Over screen handles this, just stop the timer
        runOver = true;
    }

    private IEnumerator ShowVictory()
    {
        float runTime = Time.timeSinceLevelLoad;

        //Give coins right away so they're saved even if the player quits
        int level = PlayerExperience.Instance != null ? PlayerExperience.Instance.Level : 1;
        int coins = victoryBonusCoins + (int)runTime / 10 + level * 5;
        PermanentUpgrades.AddCoins(coins);

        yield return new WaitForSecondsRealtime(victoryDelay);

        if (victoryTimeText != null)
        {
            int total = (int)runTime;
            victoryTimeText.text = $"Time: {total / 60:00}:{total % 60:00}";
        }

        if (victoryCoinsText != null)
            victoryCoinsText.text = $"+{coins} Coins (Total: {PermanentUpgrades.Coins})";

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    //Hook these up to the victory buttons' OnClick
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
