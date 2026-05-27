using UnityEngine;

/// <summary>
/// Alap ellenség (zombi): a játékos felé sétál és érintéssel sebez.
/// Prefab beállítás:
/// - SpriteRenderer
/// - Rigidbody2D (Gravity Scale = 0, Collision Detection = Continuous)
/// - CapsuleCollider2D
/// - Ez a script
/// Tag: "Enemy"   Layer: "Enemy"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    // ============================================================
    //  Statisztikák (EnemySpawner állítja be az idő múlásával)
    // ============================================================

    [Header("Alap statisztikák")]
    public float maxHp = 30f;
    public float moveSpeed = 1.5f;
    public float contactDamage = 10f;
    public float attackCooldown = 0.8f;

    [Header("Jutalom a halálkor")]
    public float xpReward = 5f;
    public int goldDropChance = 30;   // Százalékos esély arany dobásra
    public int goldReward = 1;

    [Header("Drop Prefabok")]
    public GameObject xpPickupPrefab;
    public GameObject goldPickupPrefab;

    // ============================================================
    //  Belső állapot
    // ============================================================

    protected float currentHp;
    private float attackTimer = 0f;
    private Rigidbody2D rb;
    private Transform playerTransform;

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    protected virtual void Start()
    {
        currentHp = maxHp;

        // Játékos referencia (tag alapján)
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    protected virtual void Update()
    {
        if (playerTransform == null) return;

        MoveTowardsPlayer();

        // Támadási időzítő csökkentése
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;
    }

    // ============================================================
    //  Mozgás
    // ============================================================

    protected virtual void MoveTowardsPlayer()
    {
        Vector2 dir = ((Vector2)playerTransform.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * moveSpeed * Time.deltaTime);

        // Sprite tükrözése irány alapján
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.flipX = dir.x < 0f;
    }

    // ============================================================
    //  Játékossal való ütközés (sebzés)
    // ============================================================

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (attackTimer > 0f) return;

        attackTimer = attackCooldown;

        PlayerStats ps = collision.gameObject.GetComponent<PlayerStats>();
        if (ps != null)
            ps.TakeDamage(contactDamage);
    }

    // ============================================================
    //  Sebzés elszenvedése
    // ============================================================

    public virtual void TakeDamage(float amount)
    {
        currentHp -= amount;

        // Villogás effekt (egyszerű)
        StartCoroutine(FlashRed());

        if (currentHp <= 0f)
        {
            Die();
        }
    }

    // ============================================================
    //  Halál
    // ============================================================

    protected virtual void Die()
    {
        // XP kristály dobás
        if (xpPickupPrefab != null)
            Instantiate(xpPickupPrefab, transform.position, Quaternion.identity);

        // Arany dobás (véletlenszerű eséllyel)
        if (goldPickupPrefab != null && Random.Range(0, 100) < goldDropChance)
            Instantiate(goldPickupPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    // ============================================================
    //  Vizuális visszajelzés: piros villanás
    // ============================================================

    private System.Collections.IEnumerator FlashRed()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (sr != null) sr.color = original;
    }

    // ============================================================
    //  HP beállítás (EnemySpawner hívja skálázáshoz)
    // ============================================================

    public void SetStats(float hp, float speed, float dmg, float xp, int gold)
    {
        maxHp = hp;
        currentHp = hp;
        moveSpeed = speed;
        contactDamage = dmg;
        xpReward = xp;
        goldReward = gold;
    }
}