using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// When the player levels up, pauses the game and shows up to 3 random weapons
/// (that the player doesn't own yet) to choose from. Picking one adds it to the
/// WeaponInventory and resumes the game.
///
/// If the inventory is full, or there are no unowned weapons left in the pool,
/// no menu is shown and the game keeps running.
///
/// Setup: put this on the Canvas (NOT on the panel itself, because the panel
/// gets switched off and this script must stay active).
/// </summary>
public class LevelUpUI : MonoBehaviour
{
    [System.Serializable]
    public class OptionUI
    {
        public Button button;
        [Tooltip("Optional. If empty, the first text inside the button is used.")]
        public TMP_Text title;
        [Tooltip("Optional.")]
        public TMP_Text description;
        [Tooltip("Optional.")]
        public Image icon;
    }

    [Header("UI")]
    [Tooltip("The panel that holds the buttons. It is hidden until a level-up happens.")]
    [SerializeField] private GameObject panel;
    [Tooltip("The 3 choice buttons.")]
    [SerializeField] private OptionUI[] options = new OptionUI[3];

    [Header("Weapons")]
    [Tooltip("Every weapon prefab that can be offered (not including the starter fireball).")]
    [SerializeField] private List<AutoWeapon> weaponPool = new List<AutoWeapon>();

    [Header("References (found automatically from the Player if left empty)")]
    [SerializeField] private PlayerExperience experience;
    [SerializeField] private WeaponInventory inventory;

    private readonly List<AutoWeapon> currentChoices = new List<AutoWeapon>();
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

            AutoWeapon weapon = currentChoices[i];

            if (option.title != null) option.title.text = weapon.DisplayName;
            if (option.description != null) option.description.text = weapon.Description;
            if (option.icon != null)
            {
                option.icon.sprite = weapon.Icon;
                option.icon.enabled = weapon.Icon != null;
            }
        }
    }

    private void BuildChoices()
    {
        currentChoices.Clear();

        if (inventory.IsFull) return;

        // Weapons the player doesn't have yet.
        List<AutoWeapon> candidates = new List<AutoWeapon>();
        foreach (AutoWeapon weapon in weaponPool)
        {
            if (weapon != null && !inventory.Has(weapon))
                candidates.Add(weapon);
        }

        // Shuffle (Fisher-Yates), then take up to 3.
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        int count = Mathf.Min(options.Length, candidates.Count);
        for (int i = 0; i < count; i++)
            currentChoices.Add(candidates[i]);
    }

    private void Choose(int index)
    {
        if (index < 0 || index >= currentChoices.Count) return;

        inventory.AddWeapon(currentChoices[index]);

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