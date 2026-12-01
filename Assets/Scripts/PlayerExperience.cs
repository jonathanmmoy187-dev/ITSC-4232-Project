using System;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public static PlayerExperience Instance { get; private set; }

    [Header("Leveling")]
    [SerializeField] private int xpFirstLevel = 5;
    [SerializeField] private int xpIncreasePerLevel = 8;

    public int level { get; private set; } = 1;
    public int currentXP { get; private set; }
    public int XPToNextLevel { get; private set; }

    public event Action<int, int> OnXPChanged;

    public event Action<int> OnLevelUp;

    private void Awake()
    {
        Instance = this;
        XPToNextLevel = xpFirstLevel;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnXPChanged?.Invoke(currentXP, XPToNextLevel);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        while (currentXP >= XPToNextLevel)
        {
            currentXP -= XPToNextLevel;
            level++;
            XPToNextLevel = xpFirstLevel + (level - 1) * xpIncreasePerLevel;
            OnLevelUp?.Invoke(level);
        }
        OnXPChanged?.Invoke(currentXP, XPToNextLevel);
    }

}
