using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Folyamatosan spawnolja az ellenségeket a kamera körül.
/// Idõvel egyre erõsebb ellenségeket hoz létre.
/// Egy "EnemySpawner" nevû üres GameObject-re kell rakni a pályán.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    // ============================================================
    //  Inspector beállítások
    // ============================================================

    [Header("Ellenség prefabok")]
    public List<GameObject> enemyPrefabs = new List<GameObject>();   // Különbözõ ellenség típusok

    [Header("Spawn távolság")]
    public float minSpawnDistance = 10f;  // Kamera szélétõl legalább ennyire
    public float maxSpawnDistance = 14f;  // Maximum ennyi távolságra

    [Header("Spawn sebesség")]
    public float baseSpawnInterval = 1.5f;  // Másodpercek között (csökken idõvel)
    public float minSpawnInterval = 0.3f;  // Minimum intervallum

    [Header("Egyszerre spawnolt ellenségek száma")]
    public int baseSpawnCount = 1;     // Alapban egyszerre ennyi
    public int maxSpawnCount = 6;     // Maximum ennyi egyszerre

    [Header("Nehézség skálázás")]
    public float difficultyRampTime = 60f;   // Ennyi másodpercenként nehezedik
    public float hpScalePerRamp = 1.3f;  // HP szorzó ramponként
    public float speedScalePerRamp = 1.1f;  // Sebesség szorzó ramponként
    public float dmgScalePerRamp = 1.15f; // Sebzés szorzó ramponként

    [Header("Maximális ellenségek száma a pályán")]
    public int maxEnemiesOnScreen = 80;

    // ============================================================
    //  Belsõ állapot
    // ============================================================

    private float elapsedTime = 0f;
    private float spawnTimer = 0f;
    private int difficultyRamp = 0;    // Hányszor rampolt fel a nehézség
    private Camera mainCamera;
    private Transform playerTransform;

    // ============================================================
    //  Unity Lifecycle
    // ============================================================

    void Start()
    {
        mainCamera = Camera.main;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;

        spawnTimer = baseSpawnInterval;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        spawnTimer -= Time.deltaTime;

        // Nehézség frissítése
        int newRamp = Mathf.FloorToInt(elapsedTime / difficultyRampTime);
        if (newRamp > difficultyRamp)
        {
            difficultyRamp = newRamp;
            Debug.Log($"[EnemySpawner] Nehézség szint: {difficultyRamp}");
        }

        // Spawn idõzítõ
        if (spawnTimer <= 0f)
        {
            float interval = Mathf.Max(
                minSpawnInterval,
                baseSpawnInterval - difficultyRamp * 0.1f
            );
            spawnTimer = interval;

            SpawnWave();
        }
    }

    // ============================================================
    //  Hullám spawnoló
    // ============================================================

    private void SpawnWave()
    {
        if (playerTransform == null) return;
        if (enemyPrefabs.Count == 0) return;

        // Jelenlegi ellenségek száma
        int currentCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (currentCount >= maxEnemiesOnScreen) return;

        int count = Mathf.Min(
            baseSpawnCount + difficultyRamp / 2,
            maxSpawnCount
        );
        count = Mathf.Min(count, maxEnemiesOnScreen - currentCount);

        for (int i = 0; i < count; i++)
        {
            SpawnSingleEnemy();
        }
    }

    private void SpawnSingleEnemy()
    {
        // Véletlenszerû spawn pozíció a kamera szélein kívül
        Vector3 spawnPos = GetSpawnPosition();

        // Véletlenszerû ellenség típus
        int prefabIndex = Random.Range(0, enemyPrefabs.Count);
        GameObject enemyObj = Instantiate(enemyPrefabs[prefabIndex], spawnPos, Quaternion.identity);

        // Statisztika skálázás a nehézség alapján
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        if (enemy != null)
        {
            float hpMult = Mathf.Pow(hpScalePerRamp, difficultyRamp);
            float speedMult = Mathf.Pow(speedScalePerRamp, difficultyRamp);
            float dmgMult = Mathf.Pow(dmgScalePerRamp, difficultyRamp);

            float newHp = enemy.maxHp * hpMult;
            float newSpeed = enemy.moveSpeed * speedMult;
            float newDmg = enemy.contactDamage * dmgMult;
            float newXp = enemy.xpReward * (1f + difficultyRamp * 0.2f);
            int newGold = enemy.goldReward + difficultyRamp;

            enemy.SetStats(newHp, newSpeed, newDmg, newXp, newGold);
        }
    }

    // ============================================================
    //  Spawn pozíció számítása (kamera széle körül)
    // ============================================================

    private Vector3 GetSpawnPosition()
    {
        Vector3 center = (playerTransform != null) ? playerTransform.position : Vector3.zero;

        // Véletlenszerû irány
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float dist = Random.Range(minSpawnDistance, maxSpawnDistance);

        Vector3 offset = new Vector3(
            Mathf.Cos(angle) * dist,
            Mathf.Sin(angle) * dist,
            0f
        );

        return center + offset;
    }

    // ============================================================
    //  Eltelt idõ lekérdezése (UI vagy más rendszerek számára)
    // ============================================================

    public float GetElapsedTime()
    {
        return elapsedTime;
    }

    public int GetDifficultyRamp()
    {
        return difficultyRamp;
    }
}