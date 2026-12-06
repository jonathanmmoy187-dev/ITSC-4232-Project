using UnityEngine;

public class XPGem : MonoBehaviour
{
    [SerializeField] private int xpValue = 1;
    [SerializeField] private float magnetRange = 2.5f;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float collectDistance = 0.4f;

    private bool attracted;
    private bool collected;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    //Used by the XP magnet to pull this gem in from anywhere
    public void Attract()
    {
        attracted = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (collected) return;

        PlayerExperience player = PlayerExperience.Instance;
        if (player == null) return;

        Vector3 target = player.transform.position;
        float distance = Vector2.Distance(transform.position, target);

        if (!attracted && distance <= magnetRange * PermanentUpgrades.PickupRangeMultiplier) {
            attracted = true;
        }

        if (!attracted) return;

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (distance <= collectDistance) {
            collected = true;
            player.AddXP(xpValue);
            Destroy(gameObject);
        }
    }
}
