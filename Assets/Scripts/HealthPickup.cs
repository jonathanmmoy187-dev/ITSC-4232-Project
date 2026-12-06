using UnityEngine;

//Heals the player when they walk over it. Flies to the player when they get close, like the XP gems.
public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount = 25f;
    [SerializeField] private float magnetRange = 2f;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float collectDistance = 0.4f;
    //Leave it on the ground if the player already has full health
    [SerializeField] private bool onlyWhenHurt = true;

    private PlayerController player;
    private bool attracted;
    private bool collected;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (collected || player == null) return;
        if (onlyWhenHurt && player.CurrentHealth >= player.MaxHealth) return;

        Vector3 target = player.transform.position;
        float distance = Vector2.Distance(transform.position, target);

        if (!attracted && distance <= magnetRange)
            attracted = true;

        if (!attracted) return;

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (distance <= collectDistance)
        {
            collected = true;
            player.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
