using UnityEngine;

/// <summary>
/// ScriptableObject: Egy képesség teljes adatát tárolja.
/// Létrehozás: Assets > Create > VampireGame > SkillData
/// Hozz létre 10 darabot belõle (FireOrb, IceShard, LightningBolt, stb.)
/// </summary>
[CreateAssetMenu(fileName = "NewSkill", menuName = "VampireGame/SkillData")]
public class SkillData : ScriptableObject
{
    [Header("Alapadatok")]
    public string skillName = "Skill neve";
    public Sprite icon = null;  // Az ikon sprite-ja
    public SkillType skillType = SkillType.Projectile;

    [Header("Szintenkénti leírások (1–3 normál, 4 = OP)")]
    [TextArea(2, 4)]
    public string descriptionLv1 = "Alap verzió leírása.";
    [TextArea(2, 4)]
    public string descriptionLv2 = "Fejlettebb verzió leírása.";
    [TextArea(2, 4)]
    public string descriptionLv3 = "Maximális (3. szint) leírása.";
    [TextArea(2, 4)]
    public string descriptionLvOP = "OP EVOLÚCIÓ: Rendkívül erõs különleges leírása!";

    [Header("Szintenkénti statisztikák")]
    public SkillStats statsLv1;
    public SkillStats statsLv2;
    public SkillStats statsLv3;
    public SkillStats statsLvOP;   // 4. szint = OP evolúció

    [Header("Projektiladatok (ha Projectile típusú)")]
    public GameObject projectilePrefab = null;  // A lövedék Prefab-ja
    public float fireRate = 1.0f;               // Tüzelési sebesség (másodpercenként)

    [Header("Aura/AOE adatok (ha Aura típusú)")]
    public float auraRadius = 2.0f;             // Aura sugara
    public float auraDamageInterval = 0.5f;     // Másodpercenként kiosztott sebzés

    // ============================================================
    //  Szint alapján visszaadja a megfelelõ statisztikákat
    // ============================================================
    public SkillStats GetStatsForLevel(int level)
    {
        switch (level)
        {
            case 1: return statsLv1;
            case 2: return statsLv2;
            case 3: return statsLv3;
            case 4: return statsLvOP;
            default: return statsLv1;
        }
    }

    // ============================================================
    //  Szint alapján visszaadja a leírást
    // ============================================================
    public string GetDescriptionForLevel(int level)
    {
        switch (level)
        {
            case 1: return descriptionLv1;
            case 2: return descriptionLv2;
            case 3: return descriptionLv3;
            case 4: return "[OP EVOLÚCIÓ]\n" + descriptionLvOP;
            default: return descriptionLv1;
        }
    }
}

// ============================================================
//  Képesség típusa
// ============================================================
public enum SkillType
{
    Projectile,   // Lövedéket lõ ki (pl. FireOrb)
    Aura,         // Körülötte folyamatosan sebez (pl. jégaura)
    Dash,         // Pillanatszerû kikerülés/dash sebzéssel
    Summon        // Valamit idéz maga mellé
}

// ============================================================
//  Szintenkénti statisztika struktúra
// ============================================================
[System.Serializable]
public struct SkillStats
{
    [Tooltip("Sebzés értéke")]
    public float damage;

    [Tooltip("Lövedék/hatás sebessége")]
    public float speed;

    [Tooltip("Lövedék/aura sugara")]
    public float size;

    [Tooltip("Egyszerre repülõ lövedékek száma")]
    public int projectileCount;

    [Tooltip("Extra effekt esélye (0-1)")]
    public float effectChance;
}