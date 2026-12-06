using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

//Shows the game over panel when the player dies.
//Put this on the Canvas, not on the panel (the panel starts hidden).
public class GameOverUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text coinsText;

    [Header("Settings")]
    [SerializeField] private float delay = 1.5f;
    [SerializeField] private string mainMenuSceneName = "Main_Menu";
    [SerializeField] private int secondsPerCoin = 10;
    [SerializeField] private int coinsPerLevel = 5;

    [Header("References (found from the Player if left empty)")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerExperience experience;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.GetComponent<PlayerController>();
        }
        if (experience == null) experience = PlayerExperience.Instance;

        if (player == null || panel == null)
        {
            Debug.LogWarning("GameOverUI: needs a Panel and a Player with PlayerController.", this);
            return;
        }

        player.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        StartCoroutine(ShowAfterDelay());
    }

    //Wait so the death animation can play first
    private IEnumerator ShowAfterDelay()
    {
        float survived = Time.timeSinceLevelLoad;

        //Give coins right away so they're saved even if the player quits
        int level = experience != null ? experience.Level : 1;
        int coins = (int)survived / Mathf.Max(1, secondsPerCoin) + level * coinsPerLevel;
        PermanentUpgrades.AddCoins(coins);

        yield return new WaitForSecondsRealtime(delay);

        if (timeText != null)
        {
            int total = (int)survived;
            timeText.text = $"Time Survived: {total / 60:00}:{total % 60:00}";
        }

        if (levelText != null && experience != null)
            levelText.text = $"Level Reached: {experience.Level}";

        if (coinsText != null)
            coinsText.text = $"+{coins} Coins (Total: {PermanentUpgrades.Coins})";

        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    //Hook these up to the buttons' OnClick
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

    public void Quit()
    {
        Application.Quit();
    }
}
