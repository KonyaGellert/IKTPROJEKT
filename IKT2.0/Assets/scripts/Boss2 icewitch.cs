using System.Collections;
using UnityEngine;

/// <summary>
/// 2. Pálya Boss: JÉGBOSZORKÁNY (IceWitch)
/// Képességei:
///   1. Fázis: Jégtüskék – 5 lövedéket lõ elõre, majd lassítja a játékost
///   2. Fázis (50% HP alatt): Blizzard – folyamatos jégtüske esõ + Jégfal spawnoló
///
/// A lassítás: PlayerMovement.moveSpeed-et ideiglenesen csökkenti.
/// </summary>
public class Boss2_IceWitch : BossBase
{
    [Header("IceWitch – Jégtüske")]
    public GameObject iceSpikePrefab;       // Jégtüske prefab
    public float iceDamage = 18f;
    public float iceSpeed = 6f;
    public float iceSize = 0.35f;

    [Header("Lassítás")]
    public float slowDuration = 2.5f;   // Lassítás idõtartama
    public float slowMultiplier = 0.4f;   // A játékos sebességének ennyi marad

    [Header("Fázis 2 – Blizzard")]
    public float blizzardInterval = 0.4f;   // Ilyen sûrûn lõ 2. fázisban
    private float blizzardTimer = 0f;

    [Header("Jégfal spawnoló (opcionális)")]
    public GameObject iceWallPrefab;        // Kis blokkot spawnol körbe a játékos elé

    protected override void Start()
    {
        base.Start();
        bossName = "Jégboszorkány";
        maxHp = 1200f;
        currentHp = maxHp;
        moveSpeed = 0.9f;              // Lassabb, de távolról veszélyes
        contactDamage = 15f;
        attackCooldown = 2.2f;
    }

    // ============================================================
    //  Update override: Blizzard idõzítõ 2. fázisban
    // ============================================================

    protected override void Update()
    {
        base.Update();

        if (inPhase2 && !isDead)
        {
            blizzardTimer -= Time.deltaTime;
            if (blizzardTimer <= 0f)
            {
                blizzardTimer = blizzardInterval;
                FireSingleIceSpike();
            }
        }
    }

    // ============================================================
    //  Fõ támadás
    // ============================================================

    protected override void PerformAttack()
    {
        if (inPhase2)
            SpawnIceWallArc();      // 2. fázis: Jégfal ív + lassítás
        else
            FireIceFan();           // 1. fázis: 5 irányú jégtüske + lassítás
    }

    // ============================================================
    //  1. Fázis: 5 irányú jégtüske fan + lassítás
    // ============================================================

    private void FireIceFan()
    {
        if (iceSpikePrefab == null || playerTransform == null) return;

        Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;

        float[] angles = { -40f, -20f, 0f, 20f, 40f };
        foreach (float a in angles)
        {
            Vector2 rotated = RotateVector(dir, a);
            SpawnIceProjectile(rotated);
        }

        // Lassítás alkalmazása
        StartCoroutine(SlowPlayer());
    }

    // ============================================================
    //  2. Fázis: Jégfal ív spawnoló a játékos útjában
    // ============================================================

    private void SpawnIceWallArc()
    {
        if (iceWallPrefab == null || playerTransform == null) return;

        Vector2 playerPos = playerTransform.position;
        Vector2 dirToPlayer = ((Vector2)playerPos - (Vector2)transform.position).normalized;

        // Ív elé spawnolunk 5 falat
        for (int i = -2; i <= 2; i++)
        {
            Vector2 perpendicular = new Vector2(-dirToPlayer.y, dirToPlayer.x);
            Vector3 wallPos = (Vector3)playerPos + (Vector3)(perpendicular * i * 1.2f);
            GameObject wall = Instantiate(iceWallPrefab, wallPos, Quaternion.identity);
            Destroy(wall, 3f);   // 3 másodperc után eltûnik
        }

        // Lassítás alkalmazása
        StartCoroutine(SlowPlayer());
    }

    // ============================================================
    //  2. Fázis blizzard: egyedi jégtüske
    // ============================================================

    private void FireSingleIceSpike()
    {
        if (iceSpikePrefab == null || playerTransform == null) return;
        Vector2 dir = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        // Kis eltérés a blizzard hatáshoz
        dir = RotateVector(dir, Random.Range(-30f, 30f));
        SpawnIceProjectile(dir);
    }

    // ============================================================
    //  Jégtüske spawnoló
    // ============================================================

    private void SpawnIceProjectile(Vector2 direction)
    {
        GameObject spike = Instantiate(iceSpikePrefab, transform.position, Quaternion.identity);

        BossProjectile bp = spike.GetComponent<BossProjectile>();
        if (bp == null) bp = spike.AddComponent<BossProjectile>();

        // Meglévõ Projectile script eltávolítása ha van
        Projectile p = spike.GetComponent<Projectile>();
        if (p != null) Destroy(p);

        bp.Initialize(direction, iceSpeed, iceDamage, iceSize);

        // Jég szín
        SpriteRenderer sr = spike.GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(0.5f, 0.9f, 1f);
    }

    // ============================================================
    //  Játékos lassítása
    // ============================================================

    private IEnumerator SlowPlayer()
    {
        PlayerMovement pm = PlayerStats.Instance?.GetComponent<PlayerMovement>();
        if (pm == null) yield break;

        float original = pm.moveSpeed;
        pm.SetMoveSpeed(original * slowMultiplier);

        yield return new WaitForSeconds(slowDuration);

        // Csak visszaállítjuk, ha még lassított állapotban van
        if (pm != null && pm.moveSpeed < original)
            pm.SetMoveSpeed(original);
    }

    // ============================================================
    //  2. fázisba lépés
    // ============================================================

    protected override void OnEnterPhase2()
    {
        Debug.Log("[Boss2_IceWitch] 2. FÁZIS! Blizzard aktiválva!");
        attackCooldown = 1.5f;
        blizzardTimer = blizzardInterval;

        // Vizuális jelzés: kékes fehér szín
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(0.7f, 0.95f, 1f);
    }

    // ============================================================
    //  Vektor forgatás
    // ============================================================

    private Vector2 RotateVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(
            v.x * Mathf.Cos(rad) - v.y * Mathf.Sin(rad),
            v.x * Mathf.Sin(rad) + v.y * Mathf.Cos(rad)
        );
    }
}