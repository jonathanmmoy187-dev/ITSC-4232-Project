using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Shop on the main menu for buying permanent upgrades with coins.
//Put this on the Canvas and set up one row per upgrade.
public class UpgradeShopUI : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public PermanentUpgrades.Type upgrade;
        public TMP_Text nameText;
        public TMP_Text costText;
        public Button buyButton;
    }

    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private Row[] rows;

    private void Start()
    {
        foreach (Row row in rows)
        {
            if (row == null || row.buyButton == null) continue;

            PermanentUpgrades.Type type = row.upgrade;   //copy so each button remembers its own upgrade
            row.buyButton.onClick.AddListener(() => Buy(type));
        }

        Refresh();
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Buy(PermanentUpgrades.Type type)
    {
        if (PermanentUpgrades.TryBuy(type))
            Refresh();
    }

    //Hook up to a Reset button if you want one for testing
    public void ResetProgress()
    {
        PermanentUpgrades.ResetAll();
        Refresh();
    }

    private void Refresh()
    {
        if (coinsText != null)
            coinsText.text = $"Coins: {PermanentUpgrades.Coins}";

        if (rows == null) return;

        foreach (Row row in rows)
        {
            if (row == null) continue;

            int level = PermanentUpgrades.GetLevel(row.upgrade);
            bool maxed = PermanentUpgrades.IsMaxed(row.upgrade);
            int cost = PermanentUpgrades.GetCost(row.upgrade);

            if (row.nameText != null)
                row.nameText.text = $"{PermanentUpgrades.GetName(row.upgrade)} (Lv {level}/{PermanentUpgrades.MaxLevel})\n{PermanentUpgrades.GetDescription(row.upgrade)}";

            if (row.costText != null)
                row.costText.text = maxed ? "MAX" : $"{cost} coins";

            if (row.buyButton != null)
                row.buyButton.interactable = !maxed && PermanentUpgrades.Coins >= cost;
        }
    }
}
