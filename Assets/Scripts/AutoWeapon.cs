using UnityEngine;
using System.Collections;

public class AutoWeapon : MonoBehaviour
{
    [Header("Info (shown in the level-up menu)")]
    [SerializeField] private string weaponName;
    [TextArea(2, 4)]
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;
    
    [Header("References")]
    [SerializeField] private Transform attackPivot;
    [SerializeField] private Animator attackAnimator;
    [SerializeField] private AttackHitbox hitbox;
    [SerializeField] private string attackState = "Attack";

    [Header("Stats")]
    [SerializeField] private float damage = 5f;
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private float range = 6f;

    [Header("Burst")]
    [SerializeField] private int burstCount = 1;
    [SerializeField] private float burstInterval = 0.15f;

    [Header("On-Hit Effects")]
    [SerializeField] private HitEffects hitEffects = new HitEffects();

    public string DisplayName => string.IsNullOrEmpty(weaponName) ? name : weaponName;
    public string Description => description;
    public Sprite Icon => icon;

    public float Damage => damage;
    public float Cooldown => cooldown;
    public float Range => range;

    public void AddDamage(float amount) => damage += amount;
    public void ReduceCooldown(float amount, float minimum) => cooldown = Mathf.Max(minimum, cooldown - amount);
    public void AddRange(float amount) => range += amount;

    private float timer;
    private int attackHash;
    private float attackClipLength;
    private bool isBursting;
    private bool isSetupValid;

    private void Awake() 
    {
        attackHash = Animator.StringToHash(attackState);

        if (attackPivot != null) {
            if (attackAnimator == null) attackAnimator = attackPivot.GetComponentInChildren<Animator>();
            if (hitbox == null) hitbox = attackPivot.GetComponentInChildren<AttackHitbox>();

            attackPivot.SetParent(null);
            attackPivot.localScale = Vector3.one;
            attackPivot.position = transform.position;

            // Keep the projectile hidden until a shot's animation turns it on, even if it
            // was left visible in the prefab. The animation re-enables these when it plays.
            foreach (SpriteRenderer sr in attackPivot.GetComponentsInChildren<SpriteRenderer>())
                sr.enabled = false;
            foreach (Collider2D col in attackPivot.GetComponentsInChildren<Collider2D>())
                col.enabled = false;
        }
        attackClipLength = GetAttackClipLength();
    }

    private void Start()
    {
        // Check the setup once, while the template is still active.
        if (attackPivot == null || attackAnimator == null || hitbox == null)
        {
            Debug.LogWarning("AutoWeapon: assign Attack Pivot, Attack Animator, and Hitbox.", this);
        }
        else if (!attackAnimator.HasState(0, attackHash))
        {
            Debug.LogWarning($"AutoWeapon: no state named '{attackState}' in the projectile's Animator.", this);
        }
        else
        {
            isSetupValid = true;
        }

        // The original pivot is now just a template. Hide it; shots are copies of it.
        if (attackPivot != null)
            attackPivot.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        // The pivot was released from its parent in Awake, so it won't be destroyed
        // along with this weapon automatically. Clean it up (matters when a weapon is removed).
        if (attackPivot != null)
            Destroy(attackPivot.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        if (isBursting) return;

        timer += Time.deltaTime;
        if (timer < cooldown) return;

        EnemyController target = FindClosestEnemy();
        //Will stay ready instead of resetting
        if (target == null) return;

        StartCoroutine(BurstRoutine(target));
        timer = 0f;   
    }

    private IEnumerator BurstRoutine(EnemyController firstTarget) {
        isBursting = true;

        for (int i = 0; i< burstCount; i++) {
            EnemyController target = (i == 0) ? firstTarget : FindClosestEnemy();
            if (target == null) break;

            Fire(target);

            if (i < burstCount -1) {
                yield return new WaitForSeconds(burstInterval);
            }
        }

        isBursting = false;
    }

    private EnemyController FindClosestEnemy() 
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        EnemyController closest = null;
        float closestSqr = range * range;

        foreach (EnemyController enemy in enemies) {
            if (enemy.IsDead) continue;

            float sqr = ((Vector2)enemy.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (sqr <= closestSqr) {
                closestSqr = sqr;
                closest = enemy;
            }
        }
        return closest;
    }

    private void Fire(EnemyController target)
    {
        if (!isSetupValid) return;

        Vector2 dir = (Vector2)target.transform.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Spawn a fresh copy of the template at the weapon, already aimed at the target.
        GameObject shot = Instantiate(attackPivot.gameObject, transform.position, Quaternion.Euler(0f, 0f, angle));
        shot.SetActive(true);

        AttackHitbox shotHitbox = shot.GetComponentInChildren<AttackHitbox>();
        Animator shotAnimator = shot.GetComponentInChildren<Animator>();

        if (shotHitbox == null || shotAnimator == null)
        {
            Destroy(shot);
            return;
        }

        shotHitbox.BeginAttack(damage * PermanentUpgrades.DamageMultiplier, hitEffects);
        shotAnimator.Play(attackHash, 0, 0f);   // start the clip from the first frame

        // Clean the copy up once its animation has finished.
        Destroy(shot, attackClipLength > 0f ? attackClipLength + 0.1f : 3f);
    }

    private float GetAttackClipLength() {
        if (attackAnimator != null && attackAnimator.runtimeAnimatorController != null) {
            foreach (AnimationClip clip in attackAnimator.runtimeAnimatorController.animationClips) {
                if (clip.name == attackState) {
                    return clip.length;
                }
            }
        }
        return 0f;
    }

    // Shows the attack range when the object is selected.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
