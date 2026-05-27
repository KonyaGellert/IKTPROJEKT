using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Kezeli az in-game szintlépési panel megjelenítését.
/// Véletlenszerűen ajánl fel 3 képességet a poolból,
/// figyelembe véve a jelenlegi szintet és a max 5 képesség limitet.
///
/// Beállítás a Unity Editorban:
/// - Hozz létre egy Canvas gyerekét: "LevelUpPanel" (alapból inaktív)
/// - A panelen legyen 3 "SkillCard" gomb, mindegyiken Image és 2 TextMeshPro
/// - Rendeld hozzá ezt a scriptet egy "LevelUpManager" GameObject-hez
/// </summary>
public class LevelUpManager : MonoBehaviour
{
    public static LevelUpManager Instance { get; private set; }

    // ============================================================
    //  Inspector referenciák
    // ============================================================

    [Header("Az összes elérhető képesség (10 db SkillData SO)")]
    public List<SkillData> allSkills = new List<SkillData>();

    [Header("Level-Up UI Panel")]
    public GameObject levelUpPanel;       // A szintlépés panel (Canvas gyereke)

    [Header("A 3 kártyagomb komponensei")]
    public Button[] cardButtons = new Button[3];          // 3 gomb
    public Image[] cardIcons = new Image[3];           // Ikonok
    public TextMeshProUGUI[] cardNameTexts = new TextMeshProUGUI[3]; // Nevek
    public TextMeshProUGUI[] cardDescTexts = new TextMeshProUGUI[3]; // Leírások
    public TextMeshProUGUI[] cardLevelTexts = new TextMeshProUGUI[3]; // Szint kijelzők

    // ============================================================
    //  Belső állapot
    // ============================================================

    // A jelenleg felkínált 3 képesség
    private SkillData[] offeredSkills = new SkillData[3];

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    void Awake()
    {
        Instance = this;

        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);
    }

    // ============================================================
    //  Panel megjelenítése (PlayerStats hívja szintlépéskor)
    // ============================================================

    public void ShowLevelUpPanel()
    {
        // Időmegállítás
        Time.timeScale = 0f;

        // 3 véletlenszerű opció összeállítása
        List<SkillData> options = GetRandomOptions(3);

        if (options.Count == 0)
        {
            // Ha nincs mit ajánlani (teli tár és mind OP), azonnal folytatjuk
            Debug.LogWarning("[LevelUpManager] Nincs ajánlható képesség, automatikus folytatás.");
            Time.timeScale = 1f;
            return;
        }

        // Panel aktívvá tétele
        if (levelUpPanel != null)
            levelUpPanel.SetActive(true);

        // Kártyák beállítása
        for (int i = 0; i < 3; i++)
        {
            if (i < options.Count)
            {
                offeredSkills[i] = options[i];
                SetupCard(i, options[i]);
                cardButtons[i].gameObject.SetActive(true);
            }
            else
            {
                // Ha kevesebb mint 3 opció van, a fölösleges gombok rejtve maradnak
                cardButtons[i].gameObject.SetActive(false);
            }
        }
    }

    // ============================================================
    //  Kártya gomb klikk kezelők (Inspector-ban is beköthetők, de kódból is kezeljük)
    // ============================================================

    public void OnCardSelected(int cardIndex)
    {
        if (cardIndex < 0 || cardIndex >= offeredSkills.Length) return;
        if (offeredSkills[cardIndex] == null) return;

        Debug.Log($"[LevelUpManager] Választott képesség: {offeredSkills[cardIndex].skillName}");

        // Képesség hozzáadása / szintléptetése a játékosnál
        PlayerStats.Instance?.AddOrUpgradeSkill(offeredSkills[cardIndex]);

        // Panel elrejtése, idő visszaindítása
        HideLevelUpPanel();
    }

    public void HideLevelUpPanel()
    {
        if (levelUpPanel != null)
            levelUpPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // ============================================================
    //  Véletlenszerű opciók kiszámítása
    // ============================================================

    /// <summary>
    /// Összegyűjti a lehetséges ajánlható képességeket:
    /// - Ha a képesség már megvan és nincs OP szinten → felkínálható (szintlépés)
    /// - Ha a képesség nincs meg és van szabad hely (< 5) → felkínálható (új képesség)
    /// - Ha a képesség OP szinten van → NEM kínálható fel
    /// - Ha a tár tele van (5 aktív) → csak meglévő képességek szintlépése ajánlható
    /// </summary>
    private List<SkillData> GetRandomOptions(int count)
    {
        PlayerStats ps = PlayerStats.Instance;
        if (ps == null) return new List<SkillData>();

        bool hasSlotFree = ps.activeSkills.Count < PlayerStats.MAX_SKILLS;

        List<SkillData> candidates = new List<SkillData>();

        foreach (SkillData skill in allSkills)
        {
            if (skill == null) continue;

            if (ps.activeSkills.ContainsKey(skill))
            {
                // Már megvan: csak akkor ajánljuk, ha nem OP szinten van
                if (ps.activeSkills[skill] < 4)
                {
                    candidates.Add(skill);
                }
            }
            else
            {
                // Nincs még meg: csak akkor ajánljuk, ha van szabad hely
                if (hasSlotFree)
                {
                    candidates.Add(skill);
                }
            }
        }

        // Véletlenszerűen kiválasztunk 'count' darabot
        List<SkillData> result = new List<SkillData>();
        List<SkillData> pool = new List<SkillData>(candidates);

        int pickCount = Mathf.Min(count, pool.Count);
        for (int i = 0; i < pickCount; i++)
        {
            int idx = Random.Range(0, pool.Count);
            result.Add(pool[idx]);
            pool.RemoveAt(idx);
        }

        return result;
    }

    // ============================================================
    //  Kártya UI beállítása
    // ============================================================

    private void SetupCard(int index, SkillData skill)
    {
        PlayerStats ps = PlayerStats.Instance;

        // Meglévő szint (0 ha nincs meg)
        int currentLevel = 0;
        if (ps != null && ps.activeSkills.ContainsKey(skill))
            currentLevel = ps.activeSkills[skill];

        // Következő szint, amit a kártya ad
        int nextLevel = currentLevel + 1;

        // Ikon
        if (cardIcons[index] != null && skill.icon != null)
            cardIcons[index].sprite = skill.icon;

        // Név
        if (cardNameTexts[index] != null)
        {
            string prefix = (nextLevel == 4) ? "⭐ OP: " : "";
            cardNameTexts[index].text = prefix + skill.skillName;
        }

        // Leírás
        if (cardDescTexts[index] != null)
            cardDescTexts[index].text = skill.GetDescriptionForLevel(nextLevel);

        // Szint kijelző
        if (cardLevelTexts[index] != null)
        {
            if (currentLevel == 0)
                cardLevelTexts[index].text = "ÚJ!";
            else if (nextLevel == 4)
                cardLevelTexts[index].text = "MAX → OP!";
            else
                cardLevelTexts[index].text = $"Szint: {currentLevel} → {nextLevel}";
        }

        // Gomb onClick beállítása (lambda a helyes index rögzítéséhez)
        int capturedIndex = index;
        cardButtons[index].onClick.RemoveAllListeners();
        cardButtons[index].onClick.AddListener(() => OnCardSelected(capturedIndex));
    }
}