using UnityEngine;

/// <summary>
/// Lövedék viselkedés. Prefab-ként kell létrehozni egy GameObject-bõl:
/// - Sprite Renderer (lövedék képe)
/// - Rigidbody2D (Gravity Scale = 0)
/// - CircleCollider2D (Is Trigger = true)
/// - Ez a script
/// Layer: "Projectile"
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    // ============================================================
    //  Adatok (AutoWeaponController állítja Initialize-kor)
    // ============================================================

    private Vector2 direction;
    private float speed;
    private float damage;
    private float size;

    private Rigidbody2D rb;

    [Header("Élettartam (másodperc)")]
    public float lifetime = 4f;

    [Header("Ütközéskor részecske (opcionális)")]
    public GameObject hitEffectPrefab;

    private float timer = 0f;

    // ============================================================
    //  Inicializálás (AutoWeaponController hívja)
    // ============================================================

    public void Initialize(Vector2 dir, float spd, float dmg, float sz)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        size = sz;

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        // Méret alkalmazása
        transform.localScale = new Vector3(sz, sz, 1f);

        // Forgatás a repülési irányba
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // ============================================================
    //  Mozgás
    // ============================================================

    void FixedUpdate()
    {
        if (rb == null) return;
        rb.linearVelocity = direction * speed;

        timer += Time.fixedDeltaTime;
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    // ============================================================
    //  Ütközés kezelése
    // ============================================================

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ellenség ütközése
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            SpawnHitEffect();
            Destroy(gameObject);
            return;
        }

        // Boss ütközése
        BossBase boss = other.GetComponent<BossBase>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            SpawnHitEffect();
            Destroy(gameObject);
            return;
        }

        // Fal ütközés (ha van "Wall" tag)
        if (other.CompareTag("Wall"))
        {
            SpawnHitEffect();
            Destroy(gameObject);
        }
    }

    // ============================================================
    //  Hit effekt
    // ============================================================

    private void SpawnHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            GameObject fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 0.5f);
        }
    }
}