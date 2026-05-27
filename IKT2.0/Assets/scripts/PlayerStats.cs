using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Kezeli a játékos összes in-game statisztikáját:
/// HP, XP, szintlépés, aranygyûjtés, aktív képességek listája.
/// A "Player" GameObject-re kell rakni.
/// </summary>
public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    // ============================================================
    //  Alap statisztikák (Lobby bónuszok elõtt)
    // ============================================================
    [Header("Alap HP és Sebzés")]
    public float baseMaxHp = 100f;
    public float baseDamage = 10f;

    [Header("HP szintenkénti bónusz")]
    public float hpBonusPerLevel = 20f;   // Minden HP fejlesztés ennyivel növeli a max HP-t
    public float damageBonusPerLevel = 5f;    // Minden Damage fejlesztés ennyivel növeli a sebzést

    // ============================================================
    //  Számított értékek (lobbybónuszok után)
    // ============================================================
    [HideInInspector] public float maxHp;
    [HideInInspector] public float currentHp;
    [HideInInspector] public float damage;

    // ============================================================
    //  XP és szint rendszer
    // ============================================================
    [Header("XP Rendszer")]
    public float currentXP = 0f;
    public float xpToNextLevel = 50f;     // Mennyi XP kell az elsõ szintlépéshez
    public float xpScaling = 1.4f;    // Szintlépésenként szorozva (exponenciális nehezedés)
    public int playerGameLevel = 1;       // A PÁLYÁN elért szint (nem Account Level!)

    // ============================================================
    //  Arany (futam alatt gyûjtött)
    // ============================================================
    [HideInInspector] public int sessionGold = 0;

    // ============================================================
    //  Aktív képességek (max 5)
    // ============================================================
    public const int MAX_SKILLS = 5;

    // Kulcs: SkillData referencia, Érték: jelenlegi szint (1-4)
    public Dictionary<SkillData, int> activeSkills = new Dictionary<SkillData, int>();

    // ============================================================
    //  UI referenciák
    // ============================================================
    [Header("UI Elemek")]
    public Slider hpBar;
    public Slider xpBar;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI levelText;

    // ============================================================
    //  Halál kezelése
    // ============================================================
    [Header("Halál UI")]
    public GameObject deathPanel;        // A halál képernyõ panel

    private bool isDead = false;

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Lobby bónuszok alkalmazása az adatbázisból betöltött értékek alapján
        ApplyLobbyBonuses();

        currentHp = maxHp;
        sessionGold = 0;

        UpdateUI();
    }

    // ============================================================
    //  Lobby bónuszok alkalmazása
    // ============================================================

    /// <summary>
    /// A DatabaseManager statikus értékei alapján beállítja a valódi max HP-t
    /// és sebzés értéket, hozzáadva a szintenkénti bónuszokat.
    /// </summary>
    void ApplyLobbyBonuses()
    {
        int hpLevel = DatabaseManager.HpLvl;
        int dmgLevel = DatabaseManager.DamageLvl;

        // Az 1. szint az alap, tehát (szint - 1) * bónusz
        maxHp = baseMaxHp + (hpLevel - 1) * hpBonusPerLevel;
        damage = baseDamage + (dmgLevel - 1) * damageBonusPerLevel;

        Debug.Log($"[PlayerStats] Lobby bónuszok alkalmazva: MaxHP={maxHp}, Damage={damage}");
    }

    // ============================================================
    //  XP és szintlépés
    // ============================================================

    public void GainXP(float amount)
    {
        if (isDead) return;

        currentXP += amount;

        // Szintlépés ciklus (több XP esetén több szintlépés is lehetséges egyszerre)
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            xpToNextLevel *= xpScaling;
            playerGameLevel++;

            Debug.Log($"[PlayerStats] SZINTLÉPÉS! Játék szint: {playerGameLevel}");
            LevelUpManager.Instance?.ShowLevelUpPanel();
        }

        UpdateUI();
    }

    // ============================================================
    //  Sebzés elszenvedése
    // ============================================================

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHp -= amount;
        currentHp = Mathf.Clamp(currentHp, 0f, maxHp);

        Debug.Log($"[PlayerStats] Sebzés: -{amount}, HP: {currentHp}/{maxHp}");

        // Halál kezelése
        if (currentHp <= 0f)
        {
            Die();
        }

        UpdateUI();
    }

    // ============================================================
    //  Gyógyulás
    // ============================================================

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHp = Mathf.Clamp(currentHp + amount, 0f, maxHp);
        UpdateUI();
    }

    // ============================================================
    //  Arany felvétele
    // ============================================================

    public void AddGold(int amount)
    {
        sessionGold += amount;
        UpdateUI();
    }

    // ============================================================
    //  Képesség hozzáadása / szintléptetése
    // ============================================================

    /// <summary>
    /// A LevelUpManager hívja, amikor a játékos választ egy képességet.
    /// Ha már megvan a képesség, szintet lép. Ha új és van hely, hozzáadja.
    /// Ha az OP szinten van, nem csinál semmit.
    /// </summary>
    public void AddOrUpgradeSkill(SkillData skill)
    {
        if (activeSkills.ContainsKey(skill))
        {
            int currentLevel = activeSkills[skill];

            if (currentLevel < 4)
            {
                activeSkills[skill]++;
                Debug.Log($"[PlayerStats] {skill.skillName} szintje {activeSkills[skill]}-re nõtt!");

                // Értesítjük az AutoWeaponController-t, hogy frissítse a képességet
                AutoWeaponController.Instance?.OnSkillLevelUp(skill, activeSkills[skill]);
            }
            else
            {
                Debug.Log($"[PlayerStats] {skill.skillName} már OP szinten van!");
            }
        }
        else
        {
            // Új képesség hozzáadása, ha van hely
            if (activeSkills.Count < MAX_SKILLS)
            {
                activeSkills.Add(skill, 1);
                Debug.Log($"[PlayerStats] Új képesség hozzáadva: {skill.skillName} (1. szint)");

                // Értesítjük az AutoWeaponController-t az új képességrõl
                AutoWeaponController.Instance?.OnSkillAdded(skill, 1);
            }
            else
            {
                Debug.LogWarning($"[PlayerStats] Nem adható hozzá {skill.skillName}: a képesség tár tele van! (max {MAX_SKILLS})");
            }
        }
    }

    // ============================================================
    //  Halál
    // ============================================================

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("[PlayerStats] A játékos meghalt!");

        // Futam aranyát elmentjük az adatbázisba
        DatabaseManager.Instance?.AddGoldAndSave(sessionGold);

        // Idõ leállítása
        Time.timeScale = 0f;

        // Halál panel megjelenítése
        if (deathPanel != null)
            deathPanel.SetActive(true);
    }

    // ============================================================
    //  UI Frissítés
    // ============================================================

    void UpdateUI()
    {
        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = currentHp;
        }

        if (xpBar != null)
        {
            xpBar.maxValue = xpToNextLevel;
            xpBar.value = currentXP;
        }

        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(currentHp)} / {Mathf.CeilToInt(maxHp)}";

        if (goldText != null)
            goldText.text = $"Arany: {sessionGold}";

        if (levelText != null)
            levelText.text = $"Szint: {playerGameLevel}";
    }
}