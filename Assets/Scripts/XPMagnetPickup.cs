using UnityEngine;

//When the player picks this up, every XP gem on the map flies to them.
public class XPMagnetPickup : MonoBehaviour
{
    [SerializeField] private float magnetRange = 2f;
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float collectDistance = 0.4f;

    private Transform player;
    private bool attracted;
    private bool collected;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    private void Update()
    {
        if (collected || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (!attracted && distance <= magnetRange * PermanentUpgrades.PickupRangeMultiplier)
            attracted = true;

        if (!attracted) return;

        transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        if (distance <= collectDistance)
        {
            collected = true;

            //Pull in every gem on the map
            foreach (XPGem gem in FindObjectsByType<XPGem>(FindObjectsSortMode.None))
                gem.Attract();

            Destroy(gameObject);
        }
    }
}
