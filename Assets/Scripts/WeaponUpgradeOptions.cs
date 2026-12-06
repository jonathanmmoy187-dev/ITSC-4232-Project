using UnityEngine;
using System.Collections.Generic;
using System;

public class WeaponUpgradeOptions : MonoBehaviour
{
    public enum UpgradeType { Damage, Cooldown, Range }

    public class Choice {
        public string Title;
        public string Description;
        public Sprite Icon;
        public Action Apply;
    }

    [Header("Which Upgrades to Offer")]
    [SerializeField] private bool offerDamage = true;
    [SerializeField] private bool offerCooldown = true;
    [SerializeField] private bool offerRange = false;

    [Header("Amounts")]
    [SerializeField] private float damageIncrease = 1f;
    [SerializeField] private float cooldownDecrease = 0.1f;
    [SerializeField] private float minCooldown = 0.2f;
    [SerializeField] private float rangeIncrease = 1f;

    public List<Choice> BuildChoices(GameObject player, int count) {
        List<Choice> all = new List<Choice>();
        if (player == null) return all;

        AutoWeapon[] held = player.GetComponentsInChildren<AutoWeapon>();

        foreach (AutoWeapon weapon in held) {
            if (offerDamage) {
                all.Add(MakeChoice(weapon, UpgradeType.Damage));
            }
            if (offerCooldown && weapon.Cooldown > minCooldown + 0.001f) {
                all.Add(MakeChoice(weapon, UpgradeType.Cooldown));
            }
            if (offerRange) {
                all.Add(MakeChoice(weapon, UpgradeType.Range));
            }
        }

        for (int i = all.Count -1; i> 0; i--) {
            int j = UnityEngine.Random.Range(0, i + 1);
            (all[i], all[j]) = (all[j], all[i]);
        }

        if (all.Count > count) {
            all.RemoveRange(count, all.Count - count);
        }
        return all;
    }

    private Choice MakeChoice(AutoWeapon weapon, UpgradeType type) {
        Choice choice = new Choice { Icon = weapon.Icon };

        switch (type)
        {
            case UpgradeType.Damage:
                choice.Title = $"{weapon.DisplayName}: +{damageIncrease} Damage";
                choice.Description = $"Damage {weapon.Damage} -> {weapon.Damage + damageIncrease}";
                choice.Apply = () => weapon.AddDamage(damageIncrease);
                break;

            case UpgradeType.Cooldown:
                float newCooldown = Mathf.Max(minCooldown, weapon.Cooldown - cooldownDecrease);
                choice.Title = $"{weapon.DisplayName}: Faster Attacks";
                choice.Description = $"Cooldown {weapon.Cooldown:0.##}s -> {newCooldown:0.##}s";
                choice.Apply = () => weapon.ReduceCooldown(cooldownDecrease, minCooldown);
                break;

            case UpgradeType.Range:
                choice.Title = $"{weapon.DisplayName}: +{rangeIncrease} Range";
                choice.Description = $"Range {weapon.Range} -> {weapon.Range + rangeIncrease}";
                choice.Apply = () => weapon.AddRange(rangeIncrease);
                break;
        }

        return choice;
    }
}
