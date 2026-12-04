using UnityEngine;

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

    public string DisplayName => string.IsNullOrEmpty(weaponName) ? name : weaponName;
    public string Description => description;
    public Sprite Icon => icon;

    private float timer;
    private int attackHash;

    private void Awake() 
    {
        attackHash = Animator.StringToHash(attackState);

        if (attackPivot != null) {
            if (attackAnimator == null) attackAnimator = attackPivot.GetComponentInChildren<Animator>();
            if (hitbox == null) hitbox = attackPivot.GetComponentInChildren<AttackHitbox>();

            attackPivot.SetParent(null);
            attackPivot.localScale = Vector3.one;
        }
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
        timer += Time.deltaTime;
        if (timer < cooldown) return;

        EnemyController target = FindClosestEnemy();
        //Will stay ready instead of resetting
        if (target == null) return;

        Fire(target);
        timer = 0f;   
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
        if (attackPivot == null || attackAnimator == null || hitbox == null) {
            Debug.LogWarning("AutoWeapon: assign Attack Pivot, Attack Animator, and Hitbox.", this);
            return;
        }

        if (!attackAnimator.HasState(0, attackHash)) {
            Debug.LogWarning($"AutoWeapon: no state named '{attackState}' in the projectile's Animator.", this);
            return;
        }

        // Start at the player and aim at the target.
        attackPivot.position = transform.position;

        Vector2 dir = (Vector2)target.transform.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        attackPivot.rotation = Quaternion.Euler(0f, 0f, angle);

        hitbox.BeginAttack(damage);
        attackAnimator.Play(attackHash, 0, 0f);   // restart the clip from the first frame
    }
}
