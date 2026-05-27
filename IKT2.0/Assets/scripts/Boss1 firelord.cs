using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Boss1_FireLord : BossBase
{
    [Header("UI Referenciák")]
    public GameObject bossHpPanel;
    public Slider bossHpSlider;
    public TextMeshProUGUI bossNameText;

    [Header("FireLord – Támadások")]
    public GameObject fireballPrefab;
    public float fireballDamage = 20f;
    public float fireballSpeed = 5f;
    public float fireballSize = 0.4f;
    public float phase2SpeedMultiplier = 1.6f;

    private float originalMoveSpeed;
    private Coroutine flashCoroutine;
    private Color bossOriginalColor; // Itt tároljuk el az eredeti színt

    protected override void Start()
    {
        base.Start();
        bossName = "Tûzúr";
        maxHp = 800f;
        currentHp = maxHp;
        moveSpeed = 1.3f;
        contactDamage = 20f;
        attackCooldown = 1.8f;
        originalMoveSpeed = moveSpeed;

        // Eredeti szín elmentése induláskor
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) bossOriginalColor = sr.color;
        else bossOriginalColor = Color.white;

        if (bossNameText != null) bossNameText.text = bossName;
        if (bossHpPanel != null) bossHpPanel.SetActive(false);
    }

    // --- UI Kezelés ---
    public void ShowUI(bool show)
    {
        if (bossHpPanel != null) bossHpPanel.SetActive(show);
    }

    public void UpdateUI()
    {
        if (bossHpSlider != null) bossHpSlider.value = currentHp / maxHp;
    }

    // --- Sebzés és Színváltás (Javított) ---
    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount);
        UpdateUI();

        // Elõzõ villanás leállítása, hogy ne akadjon össze
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;                  // Pirosra vált
            yield return new WaitForSeconds(0.1f); // 0.1 másodpercig marad piros
            sr.color = bossOriginalColor;          // VISSZAÁLLÍTÁS AZ EREDETIRE
        }
        flashCoroutine = null;
    }

    protected override void Die()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        ShowUI(false);
        base.Die();
    }

    // --- Támadások ---
    protected override void PerformAttack()
    {
        if (inPhase2) FireNova(); else FireSpread();
    }

    protected override void OnEnterPhase2()
    {
        moveSpeed = originalMoveSpeed * phase2SpeedMultiplier;
        attackCooldown = 1.0f;
        StartCoroutine(Phase2FlashEffect());
    }

    private void FireSpread()
    {
        if (fireballPrefab == null || playerTransform == null) return;
        Vector2 dirToPlayer = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        float[] angles = { -20f, 0f, 20f };
        foreach (float angle in angles) SpawnFireball(RotateVector(dirToPlayer, angle));
    }

    private void FireNova()
    {
        if (fireballPrefab == null) return;
        for (int i = 0; i < 8; i++)
        {
            float angle = i * (360f / 8f);
            SpawnFireball(new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)));
        }
    }

    private void SpawnFireball(Vector2 direction)
    {
        GameObject fb = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
        Projectile oldProj = fb.GetComponent<Projectile>();
        if (oldProj != null) Destroy(oldProj);
        BossProjectile bp = fb.GetComponent<BossProjectile>();
        if (bp == null) bp = fb.AddComponent<BossProjectile>();
        bp.Initialize(direction, fireballSpeed, fireballDamage, fireballSize);
        fb.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    private IEnumerator Phase2FlashEffect()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;
        for (int i = 0; i < 6; i++)
        {
            sr.color = Color.yellow; yield return new WaitForSeconds(0.15f);
            sr.color = Color.red; yield return new WaitForSeconds(0.15f);
        }
        sr.color = bossOriginalColor; // Visszaállás az eredetire
    }

    private Vector2 RotateVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(v.x * Mathf.Cos(rad) - v.y * Mathf.Sin(rad), v.x * Mathf.Sin(rad) + v.y * Mathf.Cos(rad));
    }
}