using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Kezeli a 3 pályaválasztó gombot a főmenüben.
/// Ellenőrzi az Account Level-t és zárolja a 2. és 3. pályát.
///
/// Beállítás:
/// - Minden gombhoz rendelj hozzá egy "StageButton" komponenst
/// - A zároláshoz egy szürke overlay panel vagy lakat ikon javasolt
/// </summary>
public class StageSelector : MonoBehaviour
{
    // ============================================================
    //  Zárolási küszöbértékek
    // ============================================================

    private const int STAGE2_REQUIRED_LEVEL = 10;
    private const int STAGE3_REQUIRED_LEVEL = 35;

    // ============================================================
    //  Inspector referenciák
    // ============================================================

    [Header("Pálya gombok")]
    public Button stage1Button;
    public Button stage2Button;
    public Button stage3Button;

    [Header("Scene nevek (Build Settings-ben kell lenni!)")]
    public string stage1SceneName = "Stage1";
    public string stage2SceneName = "Stage2";
    public string stage3SceneName = "Stage3";

    [Header("Zár szövegek (minden gomb alatti leírás)")]
    public TextMeshProUGUI stage1LockText;
    public TextMeshProUGUI stage2LockText;
    public TextMeshProUGUI stage3LockText;

    [Header("Zár overlay panelok (opcionális, szürke keret)")]
    public GameObject stage2LockOverlay;
    public GameObject stage3LockOverlay;

    [Header("Account szint UI referencia")]
    public TextMeshProUGUI currentLevelText;   // Megmutatja a jelenlegi szintet

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    void Start()
    {
        // Gombok onClick kötése
        if (stage1Button != null)
            stage1Button.onClick.AddListener(() => LoadStage(stage1SceneName));
        if (stage2Button != null)
            stage2Button.onClick.AddListener(() => TryLoadStage(stage2SceneName, STAGE2_REQUIRED_LEVEL));
        if (stage3Button != null)
            stage3Button.onClick.AddListener(() => TryLoadStage(stage3SceneName, STAGE3_REQUIRED_LEVEL));

        // Adatok betöltése után ellenőrzés
        StartCoroutine(WaitAndSetupButtons());
    }

    private IEnumerator WaitAndSetupButtons()
    {
        while (!DatabaseManager.DataLoaded)
            yield return null;

        SetupStageButtons();
    }

    // ============================================================
    //  Gombok állapotának beállítása
    // ============================================================

    public void SetupStageButtons()
    {
        int level = DatabaseManager.AccountLevel;

        if (currentLevelText != null)
            currentLevelText.text = $"⭐ Account Szint: {level}";

        // ---- 1. Pálya: Mindig elérhető ----
        if (stage1Button != null)
            stage1Button.interactable = true;

        if (stage1LockText != null)
            stage1LockText.text = "✅ Nyitva";

        // ---- 2. Pálya ----
        bool stage2Unlocked = (level >= STAGE2_REQUIRED_LEVEL);

        if (stage2Button != null)
            stage2Button.interactable = stage2Unlocked;

        if (stage2LockText != null)
        {
            stage2LockText.text = stage2Unlocked
                ? "✅ Nyitva"
                : $"🔒 Zárolva (Szint {STAGE2_REQUIRED_LEVEL} szükséges, jelenlegi: {level})";
        }

        if (stage2LockOverlay != null)
            stage2LockOverlay.SetActive(!stage2Unlocked);

        // ---- 3. Pálya ----
        bool stage3Unlocked = (level >= STAGE3_REQUIRED_LEVEL);

        if (stage3Button != null)
            stage3Button.interactable = stage3Unlocked;

        if (stage3LockText != null)
        {
            stage3LockText.text = stage3Unlocked
                ? "✅ Nyitva"
                : $"🔒 Zárolva (Szint {STAGE3_REQUIRED_LEVEL} szükséges, jelenlegi: {level})";
        }

        if (stage3LockOverlay != null)
            stage3LockOverlay.SetActive(!stage3Unlocked);

        Debug.Log($"[StageSelector] Szint: {level} | Pálya2: {stage2Unlocked} | Pálya3: {stage3Unlocked}");
    }

    // ============================================================
    //  Pálya betöltés
    // ============================================================

    private void LoadStage(string sceneName)
    {
        // Az idő visszaállítása (ha a halálkor Time.timeScale = 0 volt)
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private void TryLoadStage(string sceneName, int requiredLevel)
    {
        if (DatabaseManager.AccountLevel >= requiredLevel)
        {
            LoadStage(sceneName);
        }
        else
        {
            // Ez elvileg nem kell (a gomb inaktív), de védelemképpen
            Debug.LogWarning($"[StageSelector] A pálya zárolva van! Szükséges szint: {requiredLevel}");
        }
    }

    // ============================================================
    //  Főmenü gomb (visszatérés a főmenübe – in-game halál képernyőről)
    // ============================================================

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}