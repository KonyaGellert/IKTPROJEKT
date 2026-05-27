using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Kezeli az összes adatbázis kommunikációt a PHP backend felé.
/// Statikus változókon keresztül elérhetõvé teszi az adatokat minden más script számára.
/// Ezt a scriptet egy "DatabaseManager" nevû üres GameObject-re kell rakni,
/// és a DontDestroyOnLoad miatt a jelenetek között is megmarad.
/// </summary>
public class DatabaseManager : MonoBehaviour
{
    // --- Singleton ---
    public static DatabaseManager Instance { get; private set; }

    // --- PHP URL-ek (módosítsd a saját szervered elérési útjára!) ---
    [Header("Backend URL-ek")]
    public string loadStatsURL = "http://localhost/vampire_game/load_stats.php";
    public string saveStatsURL = "http://localhost/vampire_game/save_stats.php";

    // --- Játékos azonosítója (egyszerûség kedvéért fix, de lehet dinamikus is) ---
    public static int PlayerID = 1;

    // --- Statikus adatok (ezeket olvassák a többi scriptek) ---
    public static int Gold = 0;
    public static int DamageLvl = 1;
    public static int HpLvl = 1;
    public static int AccountLevel = 1;

    // --- Betöltés állapota ---
    public static bool DataLoaded = false;

    void Awake()
    {
        // Singleton minta: csak egy példány létezhet
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Automatikusan betöltjük az adatokat induláskor
        StartCoroutine(LoadStats());
    }

    // ============================================================
    //  BETÖLTÉS
    // ============================================================

    /// <summary>
    /// GET kérést küld a load_stats.php-nek, és a visszakapott JSON-bõl
    /// beállítja a statikus változókat.
    /// </summary>
    public IEnumerator LoadStats()
    {
        DataLoaded = false;
        string url = loadStatsURL + "?player_id=" + PlayerID;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string json = request.downloadHandler.text;
                Debug.Log("[DatabaseManager] Betöltött adat: " + json);

                PlayerStatsData data = JsonUtility.FromJson<PlayerStatsData>(json);

                if (data != null)
                {
                    Gold = data.gold;
                    DamageLvl = data.damage_lvl;
                    HpLvl = data.hp_lvl;
                    AccountLevel = data.account_level;
                    DataLoaded = true;
                    Debug.Log($"[DatabaseManager] Adatok betöltve: Arany={Gold}, DamageLvl={DamageLvl}, HpLvl={HpLvl}, AccountLevel={AccountLevel}");
                }
                else
                {
                    Debug.LogError("[DatabaseManager] JSON parse hiba!");
                }
            }
            else
            {
                Debug.LogError("[DatabaseManager] Betöltési hiba: " + request.error);
                // Ha nincs szerver, alapértékeket használunk
                Gold = 0;
                DamageLvl = 1;
                HpLvl = 1;
                AccountLevel = 1;
                DataLoaded = true;
            }
        }
    }

    // ============================================================
    //  MENTÉS
    // ============================================================

    /// <summary>
    /// POST kérést küld a save_stats.php-nek a jelenlegi statikus értékekkel.
    /// Hívható kívülrõl: DatabaseManager.Instance.SaveStats()
    /// </summary>
    public void SaveStats()
    {
        StartCoroutine(SaveStatsCoroutine());
    }

    private IEnumerator SaveStatsCoroutine()
    {
        WWWForm form = new WWWForm();
        form.AddField("player_id", PlayerID);
        form.AddField("gold", Gold);
        form.AddField("damage_lvl", DamageLvl);
        form.AddField("hp_lvl", HpLvl);
        form.AddField("account_level", AccountLevel);

        using (UnityWebRequest request = UnityWebRequest.Post(saveStatsURL, form))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("[DatabaseManager] Mentés sikeres: " + request.downloadHandler.text);
            }
            else
            {
                Debug.LogError("[DatabaseManager] Mentési hiba: " + request.error);
            }
        }
    }

    // ============================================================
    //  SEGÉD: Arany hozzáadása (halálkor hívjuk)
    // ============================================================

    /// <summary>
    /// A futam végeztével (halálkor) hozzáadja a gyûjtött aranyat a tárolt
    /// értékhez, majd elmenti az adatbázisba.
    /// </summary>
    public void AddGoldAndSave(int amount)
    {
        Gold += amount;
        SaveStats();
        Debug.Log($"[DatabaseManager] +{amount} arany elmentve. Összesen: {Gold}");
    }
}

// ============================================================
//  JSON Adatstruktúra (a PHP válaszához illeszkedik)
// ============================================================
[System.Serializable]
public class PlayerStatsData
{
    public int gold;
    public int damage_lvl;
    public int hp_lvl;
    public int account_level;
}