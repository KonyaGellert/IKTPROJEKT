using UnityEngine;
using TMPro;

/// <summary>
/// Fix zsákmánytárgyak a pályán (pl. egy növény, fa, hordó).
/// Jobb klikkel (egér felett lévő objektum + jobb egérgomb) szedhető fel.
/// 
/// FONTOS SZABÁLY: A Start()-ban NEM írjuk felül a SpriteRenderer-t!
/// A GameObject megtartja az Editorban beállított saját sprite-ját (növény, hordó, stb.)
///
/// Az Item értéke (arany) a felszedéskor jóváíródik.
/// </summary>
public class Loot : MonoBehaviour
{
    [Header("Zsákmány értéke")]
    public int goldValue = 5;

    [Header("Lebegő szöveg prefab (opcionális)")]
    public GameObject floatingTextPrefab;   // Egy Canvas/WorldSpace szöveg prefab

    [Header("Hover UI (opcionális)")]
    public GameObject tooltipPanel;         // Megjelenítünk egy rövid leírást hover-kor
    public TextMeshProUGUI tooltipText;

    // ============================================================
    //  Belső állapot
    // ============================================================

    private bool isMouseOver = false;

    // ============================================================
    //  FONTOS: Start()-ban NEM módosítjuk a SpriteRenderer-t!
    // ============================================================

    void Start()
    {
        // Szándékosan üres: a GameObject megtartja az Editorban beállított sprite-ját.
        // NE írj ide: GetComponent<SpriteRenderer>().sprite = valamiIcon;

        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    // ============================================================
    //  Egér hover detektálás (OnMouseOver / OnMouseExit)
    // ============================================================

    void OnMouseOver()
    {
        isMouseOver = true;

        // Tooltip megjelenítése
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(true);
            if (tooltipText != null)
                tooltipText.text = $"[Jobb klikk]\nFelszed: +{goldValue} Arany";
        }

        // Jobb klikk ellenőrzés
        if (Input.GetMouseButtonDown(1))
        {
            Pickup();
        }
    }

    void OnMouseExit()
    {
        isMouseOver = false;

        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);
    }

    // ============================================================
    //  ALTERNATÍV: Touch/távirányítós interakcióhoz (opcionális)
    // ============================================================

    void Update()
    {
        // Ha valami más beviteli módot is szeretnél (pl. közeledés + gomb),
        // ide jöhet az implementáció.
        // Ez a metódus szándékosan üres az alap implementációban.
    }

    // ============================================================
    //  Felszedés logika
    // ============================================================

    private void Pickup()
    {
        PlayerStats ps = PlayerStats.Instance;
        if (ps != null)
        {
            ps.AddGold(goldValue);
            Debug.Log($"[Loot] Zsákmány felvéve! +{goldValue} arany");
        }

        // Lebegő szöveg megjelenítése
        if (floatingTextPrefab != null)
        {
            GameObject floatObj = Instantiate(floatingTextPrefab, transform.position + Vector3.up, Quaternion.identity);
            TextMeshPro ft = floatObj.GetComponent<TextMeshPro>();
            if (ft != null)
                ft.text = $"+{goldValue}💰";
            Destroy(floatObj, 1.2f);
        }

        // Tooltip elrejtése
        if (tooltipPanel != null)
            tooltipPanel.SetActive(false);

        // Objektum törlése
        Destroy(gameObject);
    }
}