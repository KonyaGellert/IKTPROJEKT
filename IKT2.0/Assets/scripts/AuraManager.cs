using UnityEngine;

public class AuraManager : MonoBehaviour
{
    public GameObject auraVisual; // Húzd ide az AuraVisual objektumot
    public SkillData currentSkill; // A betöltött képesség adata

    public void ActivateAura(SkillData skill)
    {
        currentSkill = skill;

        // Bekapcsoljuk a vizuális kör megjelenését
        auraVisual.SetActive(true);

        // Beállítjuk a méretet az adat alapján
        float size = skill.auraRadius;
        auraVisual.transform.localScale = new Vector3(size, size, 1);
    }

    public void DeactivateAura()
    {
        auraVisual.SetActive(false);
    }
}