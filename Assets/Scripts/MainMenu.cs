using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";

    //Play Game
    public void PlayGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
    //Quit Game
    public void QuitGame() {
        Application.Quit();
    }
}
