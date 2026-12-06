using System;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public static PlayerExperience Instance { get; private set; }

    [Header("Leveling")]
    [SerializeField] private int xpFirstLevel = 5;
    [SerializeField] private int xpIncreasePerLevel = 8;

    public int Level { get; private set; } = 1;
    public int CurrentXP { get; private set; }
    public int XPToNextLevel { get; private set; }

    public event Action<int, int> OnXPChanged;

    public event Action<int> OnLevelUp;

    private float xpRemainder;

    private void Awake()
    {
        Instance = this;
        XPToNextLevel = xpFirstLevel;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnXPChanged?.Invoke(CurrentXP, XPToNextLevel);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void AddXP(int amount)
    {
        //Permanent XP bonus
        float boosted = amount * PermanentUpgrades.XPMultiplier + xpRemainder;
        amount = Mathf.FloorToInt(boosted);
        xpRemainder = boosted - amount;

        CurrentXP += amount;

        while (CurrentXP >= XPToNextLevel)
        {
            CurrentXP -= XPToNextLevel;
            Level++;
            XPToNextLevel = xpFirstLevel + (Level - 1) * xpIncreasePerLevel;
            OnLevelUp?.Invoke(Level);
        }
        OnXPChanged?.Invoke(CurrentXP, XPToNextLevel);
    }

}
