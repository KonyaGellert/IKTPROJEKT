using UnityEngine;

public class StartingSkillGiver : MonoBehaviour
{
    [Header("Húzd ide a kezdõ fegyvert (SkillData):")]
    public SkillData startingSkill;

    void Start()
    {
        if (startingSkill == null)
        {
            Debug.LogWarning("[StartingSkillGiver] Elfelejtetted berakni a fegyvert az Inspectorban!");
            return;
        }

        // Megvárjuk a Start fázist, és a hivatalos úton odaadjuk a fegyvert a játékosnak
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.AddOrUpgradeSkill(startingSkill);
            Debug.Log($"[StartingSkillGiver] SIKER! {startingSkill.skillName} sikeresen aktiválva kezdõfegyverként!");
        }
        else
        {
            Debug.LogError("[StartingSkillGiver] Nem található a PlayerStats a jeleneten!");
        }
    }
}