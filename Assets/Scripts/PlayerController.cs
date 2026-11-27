using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invincibilityTime = 0.5f;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer SpriteRenderer;

    public float CurrentHealth {get; private set;}
    public float MaxHealth => maxHealth;
    public Vector2 MoveDirection {get; private set;}
    public Vector2 LastFacing { get; private set;} = Vector2.right;

    private Rigidbody2D rb;
    private float invincibleUntil;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidInterpolation2D.Interpolate;

        if (SpriteRenderer == null) {
            spriteRenderer = GetCOmponentInChildren<SpriteRenderer>();
        }

        CurrentHealth = maxHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;

        MoveDirection = ReadInput();

        if (MoveDirection.sqrMagnitude > 0.01f) {
            LastFacing = MoveDirection;

            if (spriteRenderer != null && Mathf.Abs(MoveDirection.x) > 0.01f) {
                spriteRenderer.flipX = MoveDirection.x < 0f;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        rb.MovePosition(rb.position + MoveDirection *(moveSpeed * Time.fixedDeltaTime));
    }

    private Vector2 ReadInput()
    {
        Vector2 input = Vector2.zero;

        var kb = Keyboard.current;
        if (kb != null) {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
        }
    }

    public void TakeDamage(float amount) 
    {
        if (isDead || Time.time < invincibleUntil) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        invincibleUntil = Time.time + invincibilityTime;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0f) {
            Die();
        }
    }

    public void Heal(float amount) 
    {
        if (isDead) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die() 
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        onDeath?.Invoke();
        //ToDo: Add game over screen
    }
}
