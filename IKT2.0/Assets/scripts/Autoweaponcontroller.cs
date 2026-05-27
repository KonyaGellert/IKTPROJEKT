using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Kezeli az aktív képességeket / fegyvereket a játékos köré csatolva.
/// Minden aktív képességhez egy külön belső "slot" tüzel/aktiválódik a szintjének megfelelően.
/// A "Player" GameObject gyerekeként lévő üres objektumra, vagy magára a Playerre is kerülhet.
/// </summary>
public class AutoWeaponController : MonoBehaviour
{
    public static AutoWeaponController Instance { get; private set; }

    // ============================================================
    //  Belső struktúra: képesség + tüzelés időzítő
    // ============================================================

    private class ActiveSkillSlot
    {
        public SkillData data;
        public int level;
        public float fireCooldown;   // Jelenlegi visszatöltési idő
        public GameObject auraObject;     // Aura típusú képességekhez
        public float auraDmgTimer;   // Aura sebzési időzítő
    }

    // ============================================================
    //  Lista az aktív slotokról
    // ============================================================

    private List<ActiveSkillSlot> slots = new List<ActiveSkillSlot>();

    // ============================================================
    //  Ellenség réteg (Physics beállításhoz)
    // ============================================================

    [Header("Ellenség Layer Mask (Enemy réteg)")]
    public LayerMask enemyLayerMask;

    void Awake()
    {
        Instance = this;
    }

    // ============================================================
    //  Update: minden slot tüzelési logikája
    // ============================================================

    void Update()
    {
        foreach (ActiveSkillSlot slot in slots)
        {
            switch (slot.data.skillType)
            {
                case SkillType.Projectile:
                    UpdateProjectileSkill(slot);
                    break;

                case SkillType.Aura:
                    UpdateAuraSkill(slot);
                    break;

                case SkillType.Dash:
                    UpdateDashSkill(slot);
                    break;

                case SkillType.Summon:
                    UpdateSummonSkill(slot);
                    break;
            }
        }
    }

    // ============================================================
    //  Képesség hozzáadása (PlayerStats hívja)
    // ============================================================

    public void OnSkillAdded(SkillData skill, int level)
    {
        ActiveSkillSlot newSlot = new ActiveSkillSlot
        {
            data = skill,
            level = level,
            fireCooldown = 0f,
            auraDmgTimer = 0f
        };

        // Aura képességhez azonnal létrehozunk egy vizuális objektumot
        if (skill.skillType == SkillType.Aura)
        {
            CreateAuraVisual(newSlot);
        }

        slots.Add(newSlot);
        Debug.Log($"[AutoWeaponController] Slot hozzáadva: {skill.skillName} Lv{level}");
    }

    // ============================================================
    //  Képesség szintléptetése (PlayerStats hívja)
    // ============================================================

    public void OnSkillLevelUp(SkillData skill, int newLevel)
    {
        foreach (ActiveSkillSlot slot in slots)
        {
            if (slot.data == skill)
            {
                slot.level = newLevel;

                // Aura méretének frissítése szintlépéskor
                if (skill.skillType == SkillType.Aura && slot.auraObject != null)
                {
                    SkillStats stats = skill.GetStatsForLevel(newLevel);
                    float diameter = stats.size * 2f;
                    slot.auraObject.transform.localScale = new Vector3(diameter, diameter, 1f);
                }

                Debug.Log($"[AutoWeaponController] {skill.skillName} → Lv{newLevel}");
                return;
            }
        }
    }

    // ============================================================
    //  PROJECTILE típusú képességek
    // ============================================================

    private void UpdateProjectileSkill(ActiveSkillSlot slot)
    {
        slot.fireCooldown -= Time.deltaTime;

        if (slot.fireCooldown <= 0f)
        {
            // Visszatöltési idő: az alap tüzelési rátából számítva (OP szinten kétszeres sebesség)
            float rateMultiplier = (slot.level == 4) ? 2f : 1f;
            slot.fireCooldown = 1f / (slot.data.fireRate * rateMultiplier);

            FireProjectiles(slot);
        }
    }

    private void FireProjectiles(ActiveSkillSlot slot)
    {
        if (slot.data.projectilePrefab == null) return;

        SkillStats stats = slot.data.GetStatsForLevel(slot.level);
        int count = stats.projectileCount;

        // Kiválasztjuk a legközelebbi ellenségeket (maximum annyit, ahány lövedék van)
        List<Transform> targets = FindNearestEnemies(count);

        for (int i = 0; i < count; i++)
        {
            Vector2 dir = Vector2.up;

            if (targets.Count > 0)
            {
                // Intelligens elosztás: Ha van pl. 3 zombi és 3 lövedék, mindegyik kap egyet.
                // Ha csak 1 zombi van de 3 lövedék, akkor mind a 3 rászáll (i % 1 = 0, azaz mindig az elsőre lő)
                Transform target = targets[i % targets.Count];
                if (target != null)
                {
                    dir = ((Vector2)(target.position - transform.position)).normalized;
                }
            }
            else
            {
                // Ha egyáltalán nincs ellenség a pályán, felfelé lő alapból (vagy amerre szeretnéd)
                dir = Vector2.up;
            }

            // Kilőjük a lövedéket a kiszámolt egyedi irányba
            SpawnProjectile(slot, transform.position, dir, stats);
        }
    }

    private void SpawnProjectile(ActiveSkillSlot slot, Vector3 spawnPos, Vector2 direction, SkillStats stats)
    {
        GameObject proj = Instantiate(slot.data.projectilePrefab, spawnPos, Quaternion.identity);

        Projectile projScript = proj.GetComponent<Projectile>();
        if (projScript != null)
        {
            float finalDamage = stats.damage + (PlayerStats.Instance != null ? PlayerStats.Instance.damage - 10f : 0f);
            finalDamage = Mathf.Max(1f, finalDamage);

            projScript.Initialize(direction, stats.speed, finalDamage, stats.size);
        }
    }

    // ============================================================
    //  AURA típusú képességek
    // ============================================================

    private void CreateAuraVisual(ActiveSkillSlot slot)
    {
        SkillStats stats = slot.data.GetStatsForLevel(slot.level);

        // Egy sima kör sprite-ot hozunk létre vizuálisan
        GameObject aura = new GameObject($"Aura_{slot.data.skillName}");
        aura.transform.SetParent(transform);
        aura.transform.localPosition = Vector3.zero;

        float diameter = stats.size * 2f;
        aura.transform.localScale = new Vector3(diameter, diameter, 1f);

        SpriteRenderer sr = aura.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite();
        sr.color = new Color(0.3f, 0.7f, 1f, 0.25f);  // Átlátszó kék
        sr.sortingOrder = -1;

        slot.auraObject = aura;
    }

    private void UpdateAuraSkill(ActiveSkillSlot slot)
    {
        SkillStats stats = slot.data.GetStatsForLevel(slot.level);
        slot.auraDmgTimer -= Time.deltaTime;

        if (slot.auraDmgTimer <= 0f)
        {
            slot.auraDmgTimer = slot.data.auraDamageInterval;

            // Ellenségek a körön belül
            Collider2D[] hits = Physics2D.OverlapCircleAll(
                transform.position,
                stats.size,
                enemyLayerMask
            );

            float finalDamage = stats.damage + (PlayerStats.Instance != null ? PlayerStats.Instance.damage - 10f : 0f);
            finalDamage = Mathf.Max(1f, finalDamage);

            foreach (Collider2D hit in hits)
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(finalDamage);
                }

                BossBase boss = hit.GetComponent<BossBase>();
                if (boss != null)
                {
                    boss.TakeDamage(finalDamage);
                }
            }
        }
    }

    // ============================================================
    //  DASH típusú képességek
    // ============================================================

    private void UpdateDashSkill(ActiveSkillSlot slot)
    {
        slot.fireCooldown -= Time.deltaTime;

        if (slot.fireCooldown <= 0f)
        {
            SkillStats stats = slot.data.GetStatsForLevel(slot.level);
            float rateMultiplier = (slot.level == 4) ? 1.5f : 1f;
            slot.fireCooldown = 3f / rateMultiplier;  // 3 másodpercenként dash

            PerformDash(slot, stats);
        }
    }

    private void PerformDash(ActiveSkillSlot slot, SkillStats stats)
    {
        // Dash irány: jelenlegi mozgás irány, vagy jobbra ha áll
        PlayerMovement pm = PlayerStats.Instance?.GetComponent<PlayerMovement>();
        Vector2 dashDir = (pm != null && pm.GetMoveInput().magnitude > 0.1f)
            ? pm.GetMoveInput().normalized
            : Vector2.right;

        Vector3 dashTarget = transform.position + (Vector3)(dashDir * stats.speed);

        // Teleport (egyszerűsített dash)
        transform.position = dashTarget;

        // AOE sebzés a dash végpontján
        float finalDamage = stats.damage + (PlayerStats.Instance != null ? PlayerStats.Instance.damage - 10f : 0f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(dashTarget, stats.size, enemyLayerMask);

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null) enemy.TakeDamage(finalDamage * 2f);

            BossBase boss = hit.GetComponent<BossBase>();
            if (boss != null) boss.TakeDamage(finalDamage * 2f);
        }
    }

    // ============================================================
    //  SUMMON típusú képességek
    // ============================================================

    private void UpdateSummonSkill(ActiveSkillSlot slot)
    {
        slot.fireCooldown -= Time.deltaTime;

        if (slot.fireCooldown <= 0f)
        {
            SkillStats stats = slot.data.GetStatsForLevel(slot.level);
            slot.fireCooldown = 2f;   // 2 másodpercenként aktiválódik

            // 360 fokban szór lövedékeket
            int projCount = stats.projectileCount + 2;
            for (int i = 0; i < projCount; i++)
            {
                float angle = i * (360f / projCount);
                Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                if (slot.data.projectilePrefab != null)
                    SpawnProjectile(slot, transform.position, dir, stats);
            }
        }
    }

    // ============================================================
    //  Több legközelebbi ellenség keresése (Távolság alapján rendezve)
    // ============================================================

    private List<Transform> FindNearestEnemies(int maxCount)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<Transform> nearestEnemies = new List<Transform>();

        // Létrehozunk egy listát a távolságokkal és a Transformokkal együtt
        List<System.Tuple<float, Transform>> enemyDistances = new List<System.Tuple<float, Transform>>();

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;
            float dist = Vector3.Distance(transform.position, e.transform.position);
            enemyDistances.Add(new System.Tuple<float, Transform>(dist, e.transform.transform));
        }

        // Sorba rendezzük az ellenségeket: a legközelebbi lesz a legelső (index 0)
        enemyDistances.Sort((a, b) => a.Item1.CompareTo(b.Item1));

        // Kiválasztjuk a legközelebbi 'maxCount' darabot
        for (int i = 0; i < Mathf.Min(maxCount, enemyDistances.Count); i++)
        {
            nearestEnemies.Add(enemyDistances[i].Item2);
        }

        return nearestEnemies;
    }

    // ============================================================
    //  Segédek
    // ============================================================

    /// <summary>
    /// Egyszerű fehér kör sprite generálása kódból (külső texture nélkül)
    /// </summary>
    private Sprite CreateCircleSprite()
    {
        int size = 64;
        float radius = size / 2f;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - radius;
                float dy = y - radius;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        tex.Apply();

        return Sprite.Create(tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            size);
    }
}