using System.Collections;
using UnityEngine;

/// <summary>
/// 3. Pálya Boss: VIHARKIRÁLY (StormKing) – A legnehezebb
/// Képességei:
///   1. Fázis: Villámcsapás – a játékos pozíciójára célzott AOE figyelmeztetéssel
///             + Vihar Lökés – a játékost ellöki
///   2. Fázis (50% HP alatt): Teleport a játékos mögé + Villámnova (12 irányba)
///                             + Megidéz 4 extra ellenséget
/// </summary>
public class Boss3_StormKing : BossBase
{
    [Header("StormKing – Villámcsapás")]
    public GameObject lightningStrikePrefab;  // AOE figyelmeztetõ + sebzés prefab
    public GameObject lightningBoltPrefab;    // Lövedék prefab
    public float lightningDamage = 30f;
    public float strikeRadius = 1.5f;
    public float strikeWarningTime = 1.2f; // Figyelmeztetés ideje

    [Header("Vihar Lökés")]
    public float knockbackForce = 12f;

    [Header("Fázis 2 – Teleport + Nova")]
    public float teleportCooldown = 5f;
    private float teleportTimer = 0f;

    [Header("Ellenség spawnoló (2. fázis)")]
    public GameObject summonEnemyPrefab;     // Kisebb ellenség amit megidéz
    public int summonCount = 4;

    protected override void Start()
    {
        base.Start();
        bossName = "Viharkirály";
        maxHp = 2500f;
        currentHp = maxHp;
        moveSpeed = 1.6f;
        contactDamage = 30f;
        attackCooldown = 2.5f;
        teleportTimer = teleportCooldown;
    }

    // ============================================================
    //  Update override: Teleport idõzítõ
    // ============================================================

    protected override void Update()
    {
        base.Update();

        if (inPhase2 && !isDead)
        {
            teleportTimer -= Time.deltaTime;
            if (teleportTimer <= 0f)
            {
                teleportTimer = teleportCooldown;
                StartCoroutine(TeleportBehindPlayer());
            }
        }
    }

    // ============================================================
    //  Fõ támadás
    // ============================================================

    protected override void PerformAttack()
    {
        if (inPhase2)
        {
            // 2. fázis: Villámcsapás + esetleges szummon
            StartCoroutine(LightningStrikeAttack());
            if (Random.value < 0.4f)   // 40% esély szummonra
                SummonMinions();
        }
        else
        {
            // 1. fázis: Villámcsapás VAGY Vihar Lökés (felváltva)
            if (Random.value < 0.6f)
                StartCoroutine(LightningStrikeAttack());
            else
                PerformKnockback();
        }
    }

    // ============================================================
    //  Villámcsapás AOE (figyelmeztetéssel)
    // ============================================================

    private IEnumerator LightningStrikeAttack()
    {
        if (playerTransform == null) yield break;

        // Célpont a játékos jelenlegi pozíciója
        Vector3 targetPos = playerTransform.position;

        // Figyelmeztetõ kör spawnoló (sárga / villogó)
        GameObject warning = null;
        if (lightningStrikePrefab != null)
        {
            warning = Instantiate(lightningStrikePrefab, targetPos, Quaternion.identity);
            // A prefab egy kis kör sprite, ami villog
            SpriteRenderer warSr = warning.GetComponent<SpriteRenderer>();
            if (warSr != null) warSr.color = new Color(1f, 1f, 0f, 0.6f);
            warning.transform.localScale = Vector3.one * strikeRadius * 2f;
        }

        // Várakozás (játékosnak ideje kitérni)
        yield return new WaitForSeconds(strikeWarningTime);

        // Figyelmezõ eltávolítása
        if (warning != null) Destroy(warning);

        // Sebzés a megjelölt területen
        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, strikeRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerStats ps = hit.GetComponent<PlayerStats>();
                if (ps != null) ps.TakeDamage(lightningDamage);
            }
        }

        // Vizuális effekt: sárga villogás a területen
        if (lightningStrikePrefab != null)
        {
            GameObject flash = Instantiate(lightningStrikePrefab, targetPos, Quaternion.identity);
            SpriteRenderer flashSr = flash.GetComponent<SpriteRenderer>();
            if (flashSr != null) flashSr.color = Color.yellow;
            flash.transform.localScale = Vector3.one * strikeRadius * 2f;
            Destroy(flash, 0.3f);
        }
    }

    // ============================================================
    //  Vihar Lökés – ellöki a játékost
    // ============================================================

    private void PerformKnockback()
    {
        if (playerTransform == null) return;

        Rigidbody2D playerRb = playerTransform.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;

        Vector2 knockDir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        playerRb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);

        Debug.Log("[Boss3_StormKing] VIHAR LÖKÉS! Játékos ellökve.");
    }

    // ============================================================
    //  2. Fázis: Teleport a játékos mögé + Villámnova
    // ============================================================

    private IEnumerator TeleportBehindPlayer()
    {
        if (playerTransform == null) yield break;

        // Villogás
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            for (int i = 0; i < 4; i++)
            {
                sr.enabled = false;
                yield return new WaitForSeconds(0.1f);
                sr.enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
        }

        // Teleport a játékos mögé (mozgásirány ellentétébe)
        PlayerMovement pm = playerTransform.GetComponent<PlayerMovement>();
        Vector2 behindDir = (pm != null && pm.GetMoveInput().magnitude > 0.1f)
            ? -pm.GetMoveInput().normalized
            : Random.insideUnitCircle.normalized;

        transform.position = (Vector2)playerTransform.position + behindDir * 2f;

        // Azonnali Villámnova
        FireLightningNova();
    }

    // ============================================================
    //  Villámnova: 12 irányba lövedék
    // ============================================================

    private void FireLightningNova()
    {
        if (lightningBoltPrefab == null) return;

        int count = 12;
        for (int i = 0; i < count; i++)
        {
            float angle = i * (360f / count);
            Vector2 dir = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

            GameObject bolt = Instantiate(lightningBoltPrefab, transform.position, Quaternion.identity);

            BossProjectile bp = bolt.GetComponent<BossProjectile>();
            if (bp == null) bp = bolt.AddComponent<BossProjectile>();

            Projectile p = bolt.GetComponent<Projectile>();
            if (p != null) Destroy(p);

            bp.Initialize(dir, 8f, lightningDamage * 0.7f, 0.3f);

            // Sárga szín
            SpriteRenderer sr = bolt.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.yellow;
        }

        Debug.Log("[Boss3_StormKing] VILLÁMNOVA!");
    }

    // ============================================================
    //  Kisebb ellenségek megidézése (2. fázis)
    // ============================================================

    private void SummonMinions()
    {
        if (summonEnemyPrefab == null) return;

        for (int i = 0; i < summonCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * 3f;
            Vector3 spawnPos = transform.position + (Vector3)offset;
            Instantiate(summonEnemyPrefab, spawnPos, Quaternion.identity);
        }

        Debug.Log($"[Boss3_StormKing] {summonCount} minion megidézve!");
    }

    // ============================================================
    //  2. fázisba lépés
    // ============================================================

    protected override void OnEnterPhase2()
    {
        Debug.Log("[Boss3_StormKing] 2. FÁZIS! Teleport + Villámnova aktiválva!");
        attackCooldown = 1.8f;
        moveSpeed *= 1.4f;
        teleportTimer = teleportCooldown;

        // Szín: elektromos kék-fehér
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(0.6f, 0.8f, 1f);
    }
}