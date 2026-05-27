using UnityEngine;
using TMPro;

public class BossSpawnTrigger : MonoBehaviour
{
    [Header("Boss Prefab")]
    public GameObject bossPrefab;

    [Header("Boss spawn idő (másodperc)")]
    public float spawnTime = 300f;

    [Header("Figyelmeztetés (másodperccel előtte)")]
    public float warningTime = 20f;

    [Header("UI figyelmező szöveg")]
    public TextMeshProUGUI warningText;

    private bool bossSpawned = false;
    private bool warningShown = false;
    private float elapsed = 0f;

    void Update()
    {
        elapsed += Time.deltaTime;

        if (!warningShown && elapsed >= spawnTime - warningTime)
        {
            warningShown = true;
            ShowWarning();
        }

        if (!bossSpawned && elapsed >= spawnTime)
        {
            bossSpawned = true;
            SpawnBoss();
            HideWarning();
        }
    }

    private void SpawnBoss()
    {
        if (bossPrefab == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawnPos = (player != null)
            ? player.transform.position + new Vector3(10f, 0f, 0f)
            : Vector3.zero;

        Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        Debug.Log("[BossSpawnTrigger] Boss megjelent!");
    }

    private void ShowWarning()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(true);
            warningText.text = $"⚠ BOSS KÖZELEDIK! ({warningTime} másodperc múlva)";
        }
    }

    private void HideWarning()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }
}