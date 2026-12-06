using TMPro;
using UnityEngine;

//Flashes a warning on screen when a boss spawns.
//Put this on the Canvas and drag in a TMP text.
public class BossWarningUI : MonoBehaviour
{
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private string message = "A BOSS HAS APPEARED!";
    [SerializeField] private float showTime = 3f;
    [SerializeField] private float flashSpeed = 6f;

    private float hideAt;

    private void Awake()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        BossSpawner.OnBossSpawned += HandleBossSpawned;
    }

    private void OnDisable()
    {
        BossSpawner.OnBossSpawned -= HandleBossSpawned;
    }

    private void HandleBossSpawned(EnemyController boss)
    {
        Show(message);
    }

    //Lets other scripts show their own message (final boss, stat boost)
    public void Show(string text)
    {
        if (warningText == null) return;

        //If a message is already showing (e.g. boss + stat boost on the same level), show both
        bool alreadyShowing = warningText.gameObject.activeSelf && Time.unscaledTime < hideAt;
        warningText.text = alreadyShowing ? warningText.text + "\n" + text : text;
        warningText.gameObject.SetActive(true);
        hideAt = Time.unscaledTime + showTime;
    }

    private void Update()
    {
        if (warningText == null || !warningText.gameObject.activeSelf) return;

        //Realtime so it still counts down if the level-up menu pauses the game
        if (Time.unscaledTime >= hideAt)
        {
            warningText.gameObject.SetActive(false);
            return;
        }

        //Flash the text
        Color c = warningText.color;
        c.a = 0.4f + 0.6f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * flashSpeed));
        warningText.color = c;
    }
}
