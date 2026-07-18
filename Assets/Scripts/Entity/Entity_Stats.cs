using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stat_MajorGroup major;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;


    public float GetMaxHealth()
    {
        float baseHp = maxHealth.GetValue();
        float bonusHp = major.vitality.GetValue() * 5;

        return baseHp + bonusHp;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 5f; // 每点敏捷值为你提供5%的闪避率

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 85f; // 闪避率上限为85%

        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap); // 确保闪避率不超过上限

        return finalEvasion;
    }
}
