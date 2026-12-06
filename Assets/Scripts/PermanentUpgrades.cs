using UnityEngine;

//Saves coins and permanent upgrade levels between runs (uses PlayerPrefs).
public static class PermanentUpgrades
{
    public enum Type { Damage, XPGain, MaxHealth, MoveSpeed, PickupRange }

    public const int MaxLevel = 5;
    private const int BaseCost = 10;

    private const string CoinsKey = "Coins";

    // ------------------------------------------------------------- COINS

    public static int Coins => PlayerPrefs.GetInt(CoinsKey, 0);

    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(CoinsKey, Coins + amount);
        PlayerPrefs.Save();
    }

    // ------------------------------------------------------------ LEVELS

    public static int GetLevel(Type type) => PlayerPrefs.GetInt("Upgrade_" + type, 0);

    public static bool IsMaxed(Type type) => GetLevel(type) >= MaxLevel;

    //Cost doubles each level: 10, 20, 40, 80, 160
    public static int GetCost(Type type) => BaseCost * (1 << GetLevel(type));

    public static bool TryBuy(Type type)
    {
        if (IsMaxed(type)) return false;

        int cost = GetCost(type);
        if (Coins < cost) return false;

        PlayerPrefs.SetInt(CoinsKey, Coins - cost);
        PlayerPrefs.SetInt("Upgrade_" + type, GetLevel(type) + 1);
        PlayerPrefs.Save();
        return true;
    }

    //Clears all coins and upgrades (handy for testing)
    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(CoinsKey);
        foreach (Type type in System.Enum.GetValues(typeof(Type)))
            PlayerPrefs.DeleteKey("Upgrade_" + type);
        PlayerPrefs.Save();
    }

    // ----------------------------------------------------------- BONUSES

    public static float DamageMultiplier => 1f + 0.10f * GetLevel(Type.Damage);        //+10% per level
    public static float XPMultiplier => 1f + 0.10f * GetLevel(Type.XPGain);            //+10% per level
    public static float BonusMaxHealth => 10f * GetLevel(Type.MaxHealth);              //+10 HP per level
    public static float MoveSpeedMultiplier => 1f + 0.05f * GetLevel(Type.MoveSpeed); //+5% per level
    public static float PickupRangeMultiplier => 1f + 0.20f * GetLevel(Type.PickupRange); //+20% per level

    // ------------------------------------------------------------ TEXT

    public static string GetName(Type type)
    {
        switch (type)
        {
            case Type.Damage: return "Damage";
            case Type.XPGain: return "XP Gain";
            case Type.MaxHealth: return "Max Health";
            case Type.MoveSpeed: return "Move Speed";
            case Type.PickupRange: return "Pickup Range";
        }
        return type.ToString();
    }

    public static string GetDescription(Type type)
    {
        switch (type)
        {
            case Type.Damage: return "+10% weapon damage";
            case Type.XPGain: return "+10% XP from gems";
            case Type.MaxHealth: return "+10 max health";
            case Type.MoveSpeed: return "+5% move speed";
            case Type.PickupRange: return "+20% pickup range";
        }
        return "";
    }
}
