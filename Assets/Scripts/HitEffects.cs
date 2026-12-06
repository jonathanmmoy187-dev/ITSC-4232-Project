using UnityEngine;

[System.Serializable]
public class HitEffects
{
    [Header("Poison (DOT)")]
    public float poisonDamagePerSecond = 0f;
    public float poisonDuration = 0f;

    [Header("Slow")]
    //Range for the slow amount
    [Range(0.05f, 1f)]
    public float slowMultiplier = 0.4f;
    public float slowDuration = 0f;

    public void ApplyTo(EnemyController enemy) {
        if (enemy == null) {
            return;
        }
        if (poisonDuration > 0f && poisonDamagePerSecond > 0f) {
            enemy.ApplyPoison(poisonDamagePerSecond, poisonDuration);
        }
        if (slowDuration > 0f && slowMultiplier < 1f) {
            enemy.ApplySlow(slowMultiplier, slowDuration);
        }
    }
}
