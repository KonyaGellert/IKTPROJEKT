using System.Collections;
using UnityEngine;

public abstract class BossBase : MonoBehaviour
{
    [Header("Boss Alapok")]
    public string bossName = "Boss";
    public float maxHp = 2000f;
    public float moveSpeed = 1.2f;
    public float contactDamage = 25f;
    public float attackCooldown = 2f;

    [Header("XP és Arany jutalom")]
    public float xpReward = 500f;
    public int goldReward = 50;
    public GameObject xpPickupPrefab;
    public GameObject goldPickupPrefab;

    protected float currentHp;
    protected float attackTimer = 0f;
    protected Transform playerTransform;
    protected Rigidbody2D rb;
    protected bool isDead = false;
    protected bool inPhase2 = false;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null) { rb.gravityScale = 0f; rb.freezeRotation = true; }
    }

    protected virtual void Start()
    {
        currentHp = maxHp;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    protected virtual void Update()
    {
        if (isDead || playerTransform == null) return;
        attackTimer -= Time.deltaTime;

        if (!inPhase2 && currentHp / maxHp <= 0.5f)
        {
            inPhase2 = true;
            OnEnterPhase2();
        }

        MoveTowardsPlayer();
        if (attackTimer <= 0f) { attackTimer = attackCooldown; PerformAttack(); }
    }

    // Ezeket a leszármazott osztályban kell megvalósítani (override)
    protected abstract void PerformAttack();
    protected abstract void OnEnterPhase2();

    protected virtual void MoveTowardsPlayer()
    {
        if (rb == null || playerTransform == null) return;
        Vector2 dir = ((Vector2)playerTransform.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * moveSpeed * Time.deltaTime);
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHp = Mathf.Max(0f, currentHp - amount);
        if (currentHp <= 0f) Die();
    }

    protected virtual void Die()
    {
        isDead = true;
        Destroy(gameObject, 0.2f);
    }
}
