using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float invincibilityTime = 0.5f;

    [Header("Visuals")]
    [SerializeField] private Transform visualRoot;
    //Tick if character faces right by default
    [SerializeField] private bool facesRightByDefault = true;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [Tooltip("Exact name of the idle state in your Animator Controller.")]
    [SerializeField] private string idleState = "Idle";
    [Tooltip("Exact name of the walk/run state in your Animator Controller.")]
    [SerializeField] private string walkState = "Walk";
    [SerializeField] private float crossFadeTime = 0.1f;

    //Used for terrain collisions and path buffs
    [Header("Terrain")]
    [SerializeField] private Tilemap walkableTilemap;
    [SerializeField] private Tilemap blockedTilemap;
    [SerializeField] private Tilemap buffedTilemap;
    [SerializeField] private float roadSpeedMult = 1.5f;
    [SerializeField] private Vector2 feetOffset = new Vector2(0f, -0.3f);

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public Vector2 MoveDirection { get; private set; }
    public Vector2 LastFacing { get; private set; } = Vector2.right; // handy for aimed weapons later

    public event Action<float, float> OnHealthChanged; 
    public event Action OnDeath;

    private Rigidbody2D rb;
    private float invincibleUntil;
    private bool isDead;
    private int currentStateHash;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;                 
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (visualRoot == null)
            visualRoot = animator != null ? animator.transform : transform;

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
        bool isMoving = MoveDirection.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            LastFacing = MoveDirection;

            if (Mathf.Abs(MoveDirection.x) > 0.01f)
                FaceDirection(MoveDirection.x > 0f);
        }

        PlayState(isMoving ? walkState : idleState);
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        Vector2 step = MoveDirection * (moveSpeed * GetRoadSpeed(rb.position) * Time.fixedDeltaTime);
        Vector2 newPos = rb.position;

        // Test X and Y separately so the player slides along the shoreline
        // instead of getting stuck when moving diagonally into water.
        if (CanStandAt(newPos + new Vector2(step.x, 0f)))
            newPos.x += step.x;

        if (CanStandAt(newPos + new Vector2(0f, step.y)))
            newPos.y += step.y;

        rb.MovePosition(newPos);
    }

    private bool CanStandAt(Vector2 worldPos)
    {
        Vector2 point = worldPos + feetOffset;

        if (walkableTilemap != null && !walkableTilemap.HasTile(walkableTilemap.WorldToCell(point)))
            return false;

        if (blockedTilemap != null && blockedTilemap.HasTile(blockedTilemap.WorldToCell(point)))
            return false;

        return true;
    }

    private void FaceDirection(bool facingRight)
    {
        if (visualRoot == null) return;

        // Negate X scale to mirror the whole rig keeping its size.
        float sign = (facingRight == facesRightByDefault) ? 1f : -1f;
        Vector3 scale = visualRoot.localScale;
        scale.x = Mathf.Abs(scale.x) * sign;
        visualRoot.localScale = scale;
    }

    private void PlayState(string stateName)
    {
        if (animator == null || string.IsNullOrEmpty(stateName)) return;

        int hash = Animator.StringToHash(stateName);
        if (hash == currentStateHash) return;           // already playing it
        if (!animator.HasState(0, hash)) return;        // state name not found, then skip

        animator.CrossFade(hash, crossFadeTime);
        currentStateHash = hash;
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

        return Vector2.ClampMagnitude(input, 1f);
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
        OnDeath?.Invoke();
        //ToDo: Add game over screen
    }

    private float GetRoadSpeed(Vector2 worldPos)
    {
        if (buffedTilemap != null && buffedTilemap.HasTile(buffedTilemap.WorldToCell(worldPos + feetOffset)))
        {
            return roadSpeedMult;
        }
        return 1f;

    }
}
