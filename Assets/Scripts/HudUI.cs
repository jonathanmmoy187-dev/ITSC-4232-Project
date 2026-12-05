using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudUI : MonoBehaviour
{
    [Header("Health bar")]
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private TMP_Text healthText;

    [Header("Level / XP bar")]
    [SerializeField] private RectTransform xpFill;
    [SerializeField] private TMP_Text levelText;

    [Header("Weapons (top left)")]
    [SerializeField] private AutoWeapon starterWeapon;
    [SerializeField] private Image[] weaponIcons;

    [Header("Timer (top center)")]
    [SerializeField] private TMP_Text timerText;

    [Header("References (found from the Player if left empty)")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerExperience experience;
    [SerializeField] private WeaponInventory inventory;

    private float elapsed;
    private bool timerRunning = true;
    private int shownSeconds = -1;

    private void Start()
    {
        FindReferences();

        if (player != null)
        {
            player.OnHealthChanged += UpdateHealth;
            player.OnDeath += StopTimer;
            UpdateHealth(player.CurrentHealth, player.MaxHealth);   // initial values
        }

        if (experience != null)
        {
            experience.OnXPChanged += UpdateXP;
            UpdateXP(experience.CurrentXP, experience.XPToNextLevel);
        }

        if (inventory != null)
            inventory.OnInventoryChanged += RefreshWeaponIcons;

        RefreshWeaponIcons();

        if (timerText != null)
            timerText.text = "00:00";
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnHealthChanged -= UpdateHealth;
            player.OnDeath -= StopTimer;
        }

        if (experience != null)
            experience.OnXPChanged -= UpdateXP;

        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshWeaponIcons;
    }

    private void Update()
    {
        if (!timerRunning || timerText == null) return;

        elapsed += Time.deltaTime;   // pauses with the game (e.g. during the level-up menu)

        int total = (int)elapsed;
        if (total == shownSeconds) return;   // only redraw when the second changes

        shownSeconds = total;
        timerText.text = $"{total / 60:00}:{total % 60:00}";
    }

    private void FindReferences()
    {
        if (player != null && experience != null && inventory != null) return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
        {
            Debug.LogWarning("HudUI: no object tagged Player found.", this);
            return;
        }

        if (player == null) player = playerObject.GetComponent<PlayerController>();
        if (experience == null) experience = playerObject.GetComponent<PlayerExperience>();
        if (inventory == null) inventory = playerObject.GetComponent<WeaponInventory>();
    }

    private void UpdateHealth(float current, float max)
    {
        float fraction = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        SetFill(healthFill, fraction);

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    private void UpdateXP(int current, int needed)
    {
        float fraction = needed > 0 ? Mathf.Clamp01(current / (float)needed) : 0f;
        SetFill(xpFill, fraction);

        if (levelText != null && experience != null)
            levelText.text = $"LV {experience.Level}";
    }

    private void RefreshWeaponIcons()
    {
        // Starter weapon first (if assigned), then whatever is in the inventory.
        List<Sprite> icons = new List<Sprite>();

        if (starterWeapon != null)
            icons.Add(starterWeapon.Icon);

        if (inventory != null)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                AutoWeapon weapon = inventory.GetWeaponAt(i);
                icons.Add(weapon != null ? weapon.Icon : null);
            }
        }

        for (int i = 0; i < weaponIcons.Length; i++)
        {
            Image image = weaponIcons[i];
            if (image == null) continue;

            bool hasIcon = i < icons.Count && icons[i] != null;
            image.sprite = hasIcon ? icons[i] : null;
            image.enabled = hasIcon;   // empty slots just show their frame
        }
    }

    private void StopTimer()
    {
        timerRunning = false;
    }

    private static void SetFill(RectTransform fill, float fraction)
    {
        if (fill == null) return;

        Vector3 scale = fill.localScale;
        scale.x = fraction;
        fill.localScale = scale;
    }
}
