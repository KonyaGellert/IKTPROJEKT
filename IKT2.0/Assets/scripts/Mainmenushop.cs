using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Főmenü / Lobby bolt kezelése.
/// Fejlesztések vásárlása: HP és Sebzés szintek.
/// Minden vásárolt fejlesztés +1 Account Level-t ad!
///
/// Beállítás:
/// - "MainMenuShop" nevű üres GameObject-re kerül a Főmenü jelenetben
/// - Rendeld hozzá az UI elemeket az Inspectorban
/// </summary>
public class MainMenuShop : MonoBehaviour
{
    // ============================================================
    //  Fejlesztés árak
    // ============================================================

    [Header("Fejlesztések árai (szintenkénti növekedés)")]
    public int baseHpUpgradeCost = 20;    // Az 1. vásárlásnál ennyibe kerül
    public int baseDamageUpgradeCost = 25;    // Az 1. vásárlásnál ennyibe kerül
    public int costIncreasePerLevel = 10;    // Minden szintnél ennyivel drágul

    // ============================================================
    //  UI Referenciák
    // ============================================================

    [Header("Jelenlegi statisztikák UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI accountLevelText;
    public TextMeshProUGUI hpLevelText;
    public TextMeshProUGUI damageLevelText;

    [Header("HP Fejlesztés UI")]
    public Button buyHpButton;
    public TextMeshProUGUI hpUpgradeCostText;
    public TextMeshProUGUI hpUpgradeDescText;

    [Header("Sebzés Fejlesztés UI")]
    public Button buyDamageButton;
    public TextMeshProUGUI damageUpgradeCostText;
    public TextMeshProUGUI damageUpgradeDescText;

    [Header("Visszajelzés UI")]
    public TextMeshProUGUI feedbackText;      // Átmeneti üzenetek (pl. "Nincs elég arany!")
    public float feedbackDuration = 2f;

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    void Start()
    {
        // Gombok kötése
        if (buyHpButton != null)
            buyHpButton.onClick.AddListener(BuyHpUpgrade);
        if (buyDamageButton != null)
            buyDamageButton.onClick.AddListener(BuyDamageUpgrade);

        // Adatok betöltése után UI frissítés
        StartCoroutine(WaitAndUpdateUI());
    }

    private IEnumerator WaitAndUpdateUI()
    {
        // Megvárjuk, amíg a DatabaseManager betölti az adatokat
        while (!DatabaseManager.DataLoaded)
            yield return null;

        RefreshUI();
    }

    // ============================================================
    //  HP Fejlesztés vásárlása
    // ============================================================

    public void BuyHpUpgrade()
    {
        int cost = CalculateCost(DatabaseManager.HpLvl, baseHpUpgradeCost);

        if (DatabaseManager.Gold < cost)
        {
            ShowFeedback("❌ Nincs elég arany!");
            return;
        }

        // Levonás és szint növelés
        DatabaseManager.Gold -= cost;
        DatabaseManager.HpLvl += 1;
        DatabaseManager.AccountLevel += 1;  // MINDEN fejlesztés +1 account szint!

        // Mentés
        DatabaseManager.Instance?.SaveStats();

        // UI frissítés
        RefreshUI();

        ShowFeedback($"✅ HP fejlesztve! (+{20 + (DatabaseManager.HpLvl - 1) * 5} Max HP) | Account Szint: {DatabaseManager.AccountLevel}");
        Debug.Log($"[MainMenuShop] HP fejlesztve. HpLvl={DatabaseManager.HpLvl}, AccountLevel={DatabaseManager.AccountLevel}");
    }

    // ============================================================
    //  Sebzés Fejlesztés vásárlása
    // ============================================================

    public void BuyDamageUpgrade()
    {
        int cost = CalculateCost(DatabaseManager.DamageLvl, baseDamageUpgradeCost);

        if (DatabaseManager.Gold < cost)
        {
            ShowFeedback("❌ Nincs elég arany!");
            return;
        }

        // Levonás és szint növelés
        DatabaseManager.Gold -= cost;
        DatabaseManager.DamageLvl += 1;
        DatabaseManager.AccountLevel += 1;  // MINDEN fejlesztés +1 account szint!

        // Mentés
        DatabaseManager.Instance?.SaveStats();

        // UI frissítés
        RefreshUI();

        ShowFeedback($"✅ Sebzés fejlesztve! (+{5} Sebzés) | Account Szint: {DatabaseManager.AccountLevel}");
        Debug.Log($"[MainMenuShop] Damage fejlesztve. DamageLvl={DatabaseManager.DamageLvl}, AccountLevel={DatabaseManager.AccountLevel}");
    }

    // ============================================================
    //  Ár számítása (szintfüggő növekedés)
    // ============================================================

    private int CalculateCost(int currentLevel, int basePrice)
    {
        // Minden meglévő szint után costIncreasePerLevel-lel drágul
        return basePrice + (currentLevel - 1) * costIncreasePerLevel;
    }

    // ============================================================
    //  UI Frissítés
    // ============================================================

    public void RefreshUI()
    {
        // Statisztikák
        if (goldText != null)
            goldText.text = $"💰 Arany: {DatabaseManager.Gold}";

        if (accountLevelText != null)
            accountLevelText.text = $"⭐ Account Szint: {DatabaseManager.AccountLevel}";

        if (hpLevelText != null)
            hpLevelText.text = $"❤ HP Szint: {DatabaseManager.HpLvl}";

        if (damageLevelText != null)
            damageLevelText.text = $"⚔ Sebzés Szint: {DatabaseManager.DamageLvl}";

        // HP fejlesztés ára és leírása
        int hpCost = CalculateCost(DatabaseManager.HpLvl, baseHpUpgradeCost);
        int newHpBns = (DatabaseManager.HpLvl) * 20;   // A következő szint bónusza

        if (hpUpgradeCostText != null)
            hpUpgradeCostText.text = $"Ár: {hpCost} 💰";

        if (hpUpgradeDescText != null)
            hpUpgradeDescText.text = $"Max HP: +20 (Összesen: {100 + newHpBns})";

        if (buyHpButton != null)
            buyHpButton.interactable = (DatabaseManager.Gold >= hpCost);

        // Sebzés fejlesztés ára és leírása
        int dmgCost = CalculateCost(DatabaseManager.DamageLvl, baseDamageUpgradeCost);
        int newDmgBns = (DatabaseManager.DamageLvl) * 5;

        if (damageUpgradeCostText != null)
            damageUpgradeCostText.text = $"Ár: {dmgCost} 💰";

        if (damageUpgradeDescText != null)
            damageUpgradeDescText.text = $"Sebzés: +5 (Összesen: {10 + newDmgBns})";

        if (buyDamageButton != null)
            buyDamageButton.interactable = (DatabaseManager.Gold >= dmgCost);
    }

    // ============================================================
    //  Visszajelzés üzenet (átmeneti)
    // ============================================================

    private Coroutine feedbackCoroutine;

    private void ShowFeedback(string message)
    {
        if (feedbackText == null) return;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(ShowFeedbackCoroutine(message));
    }

    private IEnumerator ShowFeedbackCoroutine(string message)
    {
        feedbackText.gameObject.SetActive(true);
        feedbackText.text = message;
        yield return new WaitForSeconds(feedbackDuration);
        feedbackText.gameObject.SetActive(false);
    }
}