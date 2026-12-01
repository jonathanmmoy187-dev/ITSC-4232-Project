using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    private float damage;
    private readonly HashSet<EnemyController> alreadyHit = new HashSet<EnemyController>();

    public void BeginAttack(float damageAmount) {
        damage = damageAmount;
        alreadyHit.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other) {
        EnemyController enemy = other.GetComponentInParent<EnemyController>();
        if (enemy == null) return;

        if (!alreadyHit.Add(enemy)) return;

        enemy.TakeDamage(damage);
    }
}
