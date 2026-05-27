using UnityEngine;

/// <summary>
/// XP kristályok és arany érmék viselkedése.
/// Mágneses mozgással közelít a játékoshoz, ha elég közel van.
///
/// Prefab beállítás:
/// - SpriteRenderer (zöld = XP, sárga = arany)
/// - CircleCollider2D (Is Trigger = true)
/// - Ez a script
/// Tag: "Pickup"
/// </summary>
public class Pickup : MonoBehaviour
{
    public enum PickupType
    {
        XP,
        Gold
    }

    [Header("Típus és érték")]
    public PickupType pickupType = PickupType.XP;
    public float xpValue = 5f;
    public int goldValue = 1;

    [Header("Mágnes beállítások")]
    public float magnetRadius = 5f;    // Ekkora távolságtól kezd mozogni
    public float magnetSpeed = 8f;    // Mágnes mozgás sebesség
    public float pickupRadius = 0.4f;  // Ekkora közelben veszi fel

    [Header("Élettartam")]
    public float lifetime = 30f;       // Ennyi másodperc után eltûnik

    private Transform playerTransform;
    private bool isMagneting = false;
    private float timer = 0f;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        float dist = Vector3.Distance(transform.position, playerTransform.position);

        // Mágnes aktiválódás
        if (dist <= magnetRadius)
            isMagneting = true;

        // Mozgás a játékos felé
        if (isMagneting)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                playerTransform.position,
                magnetSpeed * Time.deltaTime
            );
        }

        // Felvétel, ha elég közel van
        if (dist <= pickupRadius)
        {
            Collect();
        }

        // Élettartam lejárata
        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    // ============================================================
    //  Trigger felvétel (alternatív, ha a collider elég nagy)
    // ============================================================

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    // ============================================================
    //  Felvétel logika
    // ============================================================

    private void Collect()
    {
        PlayerStats ps = PlayerStats.Instance;
        if (ps == null)
        {
            Destroy(gameObject);
            return;
        }

        switch (pickupType)
        {
            case PickupType.XP:
                ps.GainXP(xpValue);
                break;

            case PickupType.Gold:
                ps.AddGold(goldValue);
                break;
        }

        Destroy(gameObject);
    }
}