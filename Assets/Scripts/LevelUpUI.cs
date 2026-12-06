using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    [System.Serializable]
    public class OptionUI
    {
        public Button button;
        public TMP_Text title;
        public TMP_Text description;
        public Image icon;
    }

    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private OptionUI[] options = new OptionUI[3];

    [Header("Weapons")]
    [SerializeField] private List<AutoWeapon> weaponPool = new List<AutoWeapon>();

    [Header("References (found automatically from the Player if left empty)")]
    [SerializeField] private PlayerExperience experience;
    [SerializeField] private WeaponInventory inventory;
    [SerializeField] private WeaponUpgradeOptions upgradeOptions;

    private readonly List<WeaponUpgradeOptions.Choice> currentChoices = new List<WeaponUpgradeOptions.Choice>();
    private int pendingLevelUps;
    private bool isOpen;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void Start()
    {
        if (experience == null) experience = PlayerExperience.Instance;
        if (inventory == null && experience != null) inventory = experience.GetComponent<WeaponInventory>();
        if (upgradeOptions == null) upgradeOptions = GetComponent<WeaponUpgradeOptions>();

        if (experience == null || inventory == null || panel == null)
        {
            Debug.LogWarning("LevelUpUI: needs a Panel, and the Player needs PlayerExperience and WeaponInventory.", this);
            return;
        }

        experience.OnLevelUp += HandleLevelUp;

        for (int i = 0; i < options.Length; i++)
        {
            OptionUI option = options[i];
            if (option == null || option.button == null) continue;

            if (option.title == null)
                option.title = option.button.GetComponentInChildren<TMP_Text>();
            if (option.icon == null)
            {
                Transform iconChild = option.button.transform.Find("Icon");
                if (iconChild != null)
                    option.icon = iconChild.GetComponent<Image>();
            }

            int index = i;   // copy, so each button remembers its own index
            option.button.onClick.AddListener(() => Choose(index));
        }
    }

    private void OnDestroy()
    {
        if (experience != null)
            experience.OnLevelUp -= HandleLevelUp;

        Time.timeScale = 1f;   // never leave the game paused
    }

    private void HandleLevelUp(int newLevel)
    {
        pendingLevelUps++;

        if (!isOpen)
            ShowNext();
    }

    private void ShowNext()
    {
        if (pendingLevelUps <= 0)
        {
            Close();
            return;
        }

        BuildChoices();

        if (currentChoices.Count == 0)
        {
            // Inventory full or nothing left to offer.
            pendingLevelUps = 0;
            Close();
            return;
        }

        pendingLevelUps--;
        isOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0f;   // pause

        for (int i = 0; i < options.Length; i++)
        {
            OptionUI option = options[i];
            if (option == null || option.button == null) continue;

            bool hasChoice = i < currentChoices.Count;
            option.button.gameObject.SetActive(hasChoice);
            if (!hasChoice) continue;

            WeaponUpgradeOptions.Choice choice = currentChoices[i];

            if (option.title != null) option.title.text = choice.Title;
            if (option.description != null) option.description.text = choice.Description;
            if (option.icon != null)
            {
                option.icon.sprite = choice.Icon;
                option.icon.enabled = choice.Icon != null;
            }
        }
    }

     private void BuildChoices()
    {
        currentChoices.Clear();

        // Weapons the player doesn't have yet (none if the inventory is full).
        List<AutoWeapon> candidates = new List<AutoWeapon>();
        if (!inventory.IsFull)
        {
            foreach (AutoWeapon weapon in weaponPool)
            {
                if (weapon != null && !inventory.Has(weapon))
                    candidates.Add(weapon);
            }
        }

        // nothing new gives upgrades instead
        if (candidates.Count == 0)
        {
            if (upgradeOptions != null)
                currentChoices.AddRange(upgradeOptions.BuildChoices(inventory.gameObject, options.Length));
            return;
        }

        // Shuffle take up to 3.
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        int count = Mathf.Min(options.Length, candidates.Count);
        for (int i = 0; i < count; i++)
        {
            AutoWeapon weapon = candidates[i];
            currentChoices.Add(new WeaponUpgradeOptions.Choice
            {
                Title = weapon.DisplayName,
                Description = weapon.Description,
                Icon = weapon.Icon,
                Apply = () => inventory.AddWeapon(weapon)
            });
        }
    }

    private void Choose(int index)
    {
        if (index < 0 || index >= currentChoices.Count) return;

        currentChoices[index].Apply?.Invoke();

        // If several levels were gained at once, show the next menu; otherwise resume.
        if (pendingLevelUps > 0)
            ShowNext();
        else
            Close();
    }

    private void Close()
    {
        isOpen = false;
        panel.SetActive(false);
        Time.timeScale = 1f;   // resume
    }
}