using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stat_MajorGroup major;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;

    public float GetPhysicalDamage(out bool isCrit)
    {
        float baseDamage = offense.damage.GetValue();
        float bonusDamage = major.strength.GetValue();
        float totalBaseDamage = baseDamage + bonusDamage; // 基础伤害 + 力量加成

        float baseCritChance = offense.critChance.GetValue(); // 基础暴击几率
        float bonusCritChance = major.agility.GetValue() * 0.3f; // 敏捷提供的暴击几率加成:每点AGI增加0.3%
        float critChance = baseCritChance + bonusCritChance; // 总暴击几率

        float baseCritPower = offense.critPower.GetValue();
        float bonusCritPower = major.strength.GetValue() * 0.5f; // 力量提供的暴击伤害加成:每点STR增加0.5%
        float critPower = (baseCritPower + bonusCritPower) / 100f; // 暴击伤害加成百分比

        isCrit = Random.Range(0, 100) < critChance; // 判断是否暴击
        float finalDamage = isCrit ? totalBaseDamage * critPower : totalBaseDamage; // 暴击伤害计算

        return finalDamage;
    }

    public float GetArmorMitigation(float armorReduction)
    {
        float baseArmor = defense.armor.GetValue();
        float bonusArmor = major.vitality.GetValue(); // 每点体质值为你提供1点护甲
        float totalArmor = baseArmor + bonusArmor;

        float reductionMutliplier = Mathf.Clamp01(1 - armorReduction); // 护甲减免倍率，最大值为1
        float effectiveArmor = totalArmor * reductionMutliplier;

        float mitigation = effectiveArmor / (effectiveArmor + 100f); // 用削减后的有效护甲计算减免百分比
        float mitigationCap = 0.85f; // 最大护甲将被限制在85%

        float finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);

        return finalMitigation;
    }

    public float GetArmorReduction()
    {
        // 总护甲减免作为乘数(例如30/100=0.3f-倍率)
        float finalReduction = offense.armorReduction.GetValue() / 100f;

        return finalReduction;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 0.5f; // 每点敏捷值为你提供0.5%的闪避率

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 80f; // 闪避率上限为80%

        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap); // 确保闪避率不超过上限

        return finalEvasion;
    }

    public float GetMaxHealth()
    {
        float baseMaxHealth = maxHealth.GetValue();
        float bonusMaxHealth = major.vitality.GetValue() * 5;
        float finalMaxHealth = baseMaxHealth + bonusMaxHealth;

        return finalMaxHealth;
    }
}
