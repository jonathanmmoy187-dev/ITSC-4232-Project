using UnityEngine;

//Gives the player a big stat boost every few levels (10, 20, 30...).
//Put this on the Player.
public class LevelMilestoneBonus : MonoBehaviour
{
    [SerializeField] private int levelsBetweenBoosts = 10;

    [Header("Boost")]
    [SerializeField] private float bonusMaxHealth = 25f;
    [SerializeField] private float damageIncreasePercent = 0.25f;   //+25% to every weapon
    [SerializeField] private float moveSpeedIncreasePercent = 0.10f; //+10% move speed
    [SerializeField] private bool fullHeal = true;

    [Header("Message (optional)")]
    [SerializeField] private string message = "POWER SURGE! Stats increased!";

    private PlayerExperience experience;
    private PlayerController player;

    private void Start()
    {
        experience = GetComponent<PlayerExperience>();
        player = GetComponent<PlayerController>();

        if (experience != null)
            experience.OnLevelUp += HandleLevelUp;
    }

    private void OnDestroy()
    {
        if (experience != null)
            experience.OnLevelUp -= HandleLevelUp;
    }

    private void HandleLevelUp(int newLevel)
    {
        if (levelsBetweenBoosts <= 0 || newLevel % levelsBetweenBoosts != 0) return;

        if (player != null)
        {
            player.AddMaxHealth(bonusMaxHealth, fullHeal);
            player.MultiplyMoveSpeed(1f + moveSpeedIncreasePercent);
        }

        //Every weapon the player is holding, including the starter
        foreach (AutoWeapon weapon in GetComponentsInChildren<AutoWeapon>())
            weapon.AddDamage(weapon.Damage * damageIncreasePercent);

        BossWarningUI warning = FindAnyObjectByType<BossWarningUI>();
        if (warning != null && !string.IsNullOrEmpty(message))
            warning.Show(message);
    }
}
