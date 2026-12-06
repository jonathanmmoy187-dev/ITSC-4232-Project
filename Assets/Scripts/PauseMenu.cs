using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    [Header("UI")]
    [SerializeField] private GameObject panel;

    [Header("Settings")]
    [SerializeField] private string mainMenuSceneName = "Main_Menu";

    private PlayerController player;
    private bool isPaused;
    private bool playerDead;

    private void Awake() {
        if (panel != null) {
            panel.SetActive(false);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.GetComponent<PlayerController>();

        if (player != null) {
            player.OnDeath += HandleDeath;
        }
    }

    private void OnDestroy() {
        if (player != null) {
            player.OnDeath -= HandleDeath;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;

        if (isPaused) {
            Resume();
        } else {
            Pause();
        }
    }

    public void Pause() {
        if (playerDead || Time.timeScale == 0f || panel == null) return;

        isPaused = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume() {
        if (!isPaused) return;

        isPaused = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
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

    private void HandleDeath()
    {
        playerDead = true;
        Resume();
    }
}
