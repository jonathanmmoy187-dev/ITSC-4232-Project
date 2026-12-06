using UnityEngine;
using System;
using System.Collections;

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

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string moveState = "Bat_Fly";
    [SerializeField] private string hurtState = "Bat_Hurt";
    [SerializeField] private string[] deathStates = { "Bat_FlyToFall", "Bat_Fall", "Bat_Death" };

    public float CurrentHealth {get; private set;}
    public bool IsDead => isDead;

    public event Action<EnemyController> OnDied;

    private const float PoisonTickInterval = 0.5f;

    private Rigidbody2D rb;
    private Transform target;
    private bool isDead;
    private bool playingHurt;
    private float hurtUntil;

    // Status effects
    private float poisonDps;
    private float poisonTimeLeft;
    private float poisonTickTimer;
    private float slowMultiplier = 1f;
    private float slowTimeLeft;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        CurrentHealth = maxHealth;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        findTarget();
        ValidateAnimationStates();
    }

    private void Update()
    {
        if (isDead) {
            return;
        }

        UpdateStatusEffects();
        if (isDead) {
            return;
        }

        // After the hurt animation has played, go back to the normal movement animation.
        if (playingHurt && !isDead && Time.time >= hurtUntil)
        {
            playingHurt = false;
            PlayState(moveState);
        }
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
        rb.MovePosition(rb.position + direction * (moveSpeed * slowMultiplier * Time.fixedDeltaTime));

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

    // --------------------------------------------------------------- DAMAGE

    public void ScaleHealth(float multiplier) {
        maxHealth *= Mathf.Max(0.1f, multiplier);
        CurrentHealth = maxHealth;
    }

    //Make enemies faster and hit harder as the run goes on
    public void ScaleSpeed(float multiplier) {
        moveSpeed *= Mathf.Max(0.1f, multiplier);
    }

    public void ScaleDamage(float multiplier) {
        contactDamage *= Mathf.Max(0.1f, multiplier);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        CurrentHealth -= amount;

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        // Survived the hit: play the hurt animation (restarts if hit again).
        if (!string.IsNullOrEmpty(hurtState) && animator != null)
        {
            PlayState(hurtState);
            hurtUntil = Time.time + GetClipLength(hurtState);
            playingHurt = true;
        }
    }

    private void ApplyDamage(float amount, bool showHurt) {
        if (isDead) return;

        CurrentHealth -= amount;

        if (CurrentHealth <= 0f) {
            Die();
            return;
        }

        if (showHurt && !string.IsNullOrEmpty(hurtState) && animator != null) {
            PlayState(hurtState);
            hurtUntil = Time.time + GetClipLength(hurtState);
            playingHurt = true;
        }
    }

    // ------------------------------------------------------ STATUS EFFECTS

    public void ApplyPoison(float damagePerSecond, float duration) {
        if (isDead || damagePerSecond <= 0f || duration <= 0f) {
            return;
        }

        if (poisonTimeLeft <= 0f) {
            poisonTickTimer = 0f;
        }

        //Strongest poison takes effect
        poisonDps = Mathf.Max(poisonDps, damagePerSecond);
        //refresh duration when hit again
        poisonTimeLeft = Mathf.Max(poisonTimeLeft, duration);
        UpdateTint();
    }

    public void ApplySlow(float multiplier, float duration) {
        if (isDead || duration <= 0f) {
            return;
        }

        multiplier = Mathf.Clamp(multiplier, 0.05f, 1f);

        //Strongest poison takes effect
        slowMultiplier = Mathf.Min(slowMultiplier, multiplier);
        //refresh duration when hit again
        slowTimeLeft = Mathf.Max(slowTimeLeft, duration);
        UpdateTint();
    }

    private void UpdateStatusEffects() {
        bool changed = false;

        if (poisonTimeLeft > 0f) {
            poisonTimeLeft -= Time.deltaTime;
            poisonTickTimer += Time.deltaTime;

            if (poisonTickTimer >= PoisonTickInterval) {
                poisonTickTimer -= PoisonTickInterval;
                ApplyDamage(poisonDps * PoisonTickInterval, false);
                if (isDead) {
                    return;
                }
            }
            if ( poisonTimeLeft <= 0f) {
                poisonDps = 0f;
                changed = true;
            }
        }
        if (slowTimeLeft > 0f) {
            slowTimeLeft -= Time.deltaTime;

            if (slowTimeLeft <= 0f) {
                slowMultiplier = 1f;
                changed = true;
            }
        }

        if (changed) {
            UpdateTint();
        }
    }

    //Changes Tint depending on status effects
    private void UpdateTint() {
        if (spriteRenderer == null) return;

        Color tint = Color.white;
        if (slowTimeLeft > 0f) tint *= new Color(0.55f, 0.8f, 1f);
        if (poisonTimeLeft > 0f) tint *= new Color(0.55f, 1f, 0.55f);

        spriteRenderer.color = tint;
    }

    // --------------------------------------------------------------- DEATH

    private void Die()
    {
        isDead = true;
        rb.simulated = false;

        OnDied?.Invoke(this);

        if (xpGemPrefab != null)
            Instantiate(xpGemPrefab, transform.position, Quaternion.identity);

        if (animator != null && deathStates != null && deathStates.Length > 0)
            StartCoroutine(DeathRoutine());
        else
            Destroy(gameObject);
    }

    private IEnumerator DeathRoutine()
    {
        foreach (string state in deathStates)
        {
            if (string.IsNullOrEmpty(state)) continue;
            if (!animator.HasState(0, Animator.StringToHash(state))) continue;

            PlayState(state);
            yield return new WaitForSeconds(GetClipLength(state));
        }

        Destroy(gameObject);
    }

    // ----------------------------------------------------------- ANIMATION

    private void PlayState(string stateName)
    {
        if (animator == null || string.IsNullOrEmpty(stateName)) return;

        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(0, hash)) return;

        animator.Play(hash, 0, 0f);
    }

    private float GetClipLength(string clipName)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == clipName)
                    return clip.length;
            }
        }

        return 0.3f;
    }

    private void ValidateAnimationStates()
    {
        if (animator == null) return;

        CheckState(moveState);
        CheckState(hurtState);

        if (deathStates != null)
        {
            foreach (string state in deathStates)
                CheckState(state);
        }
    }

    private void CheckState(string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return;

        if (!animator.HasState(0, Animator.StringToHash(stateName)))
            Debug.LogWarning($"EnemyController on '{name}': no Animator state named '{stateName}'.", this);
    }
}
