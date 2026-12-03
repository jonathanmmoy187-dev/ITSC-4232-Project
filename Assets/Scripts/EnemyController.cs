using UnityEngine;
using System;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float maxHealth = 10f;
    [SerializeField] private float contactDamage = 5f;

    [Header("Drop")]
    [SerializeField] private XPGem xpGemPrefab;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    public float CurrentHealth {get; private set;}

    public event Action<EnemyController> OnDied;

    private Rigidbody2D rb;
    private Transform target;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        CurrentHealth = maxHealth;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        findTarget();
    }

    // Update is called once per frame
    //Check if dead and reset target acquisition on frame update
    private void FixedUpdate()
    {
        if (isDead) return;

        // If the player isn't found yet (or was destroyed), try again.
        if (target == null)
        {
            findTarget();
            if (target == null) return;
        }

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.MovePosition(rb.position + direction * (moveSpeed * Time.fixedDeltaTime));

        // Face the player (assumes sprite faces right by default)
        if (spriteRenderer != null && Mathf.Abs(direction.x) > 0.01f)
            spriteRenderer.flipX = direction.x < 0f;
    }

    private void findTarget() 
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player"); 

        if (player != null) {
            target = player.transform;
        }
    }

    //How damage and collision events are handled
    private void OnCollisionStay2D(Collision2D collision) 
    {
        if (isDead) return;

        if (collision.gameObject.TryGetComponent(out PlayerController player)) {
            player.TakeDamage(contactDamage);
        }
    }

    public void TakeDamage(float amount) 
    {
        if (isDead) return;

        CurrentHealth -= amount;

        if (CurrentHealth <= 0f) {
            Die();
        }
    }

    private void Die() 
    {
        isDead = true;
        OnDied?.Invoke(this);
        
        if (xpGemPrefab != null) {
            Instantiate(xpGemPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
