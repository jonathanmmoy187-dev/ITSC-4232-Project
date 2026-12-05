using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public class AttackHitbox : MonoBehaviour
{
    private float damage;
    private HitEffects effects;
    private readonly HashSet<EnemyController> alreadyHit = new HashSet<EnemyController>();

    public void BeginAttack(float damageAmount, HitEffects hitEffects) {
        damage = damageAmount;
        effects = hitEffects;
        alreadyHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy == null) return;

        if (!alreadyHit.Add(enemy)) return;

        enemy.TakeDamage(damage);
        effects?.ApplyTo(enemy);
    }
}
