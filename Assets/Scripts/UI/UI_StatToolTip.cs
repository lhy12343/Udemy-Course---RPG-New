using TMPro;
using UnityEngine;

public class UI_StatToolTip : UI_ToolTip
{
    private Player_Stats playerStats;
    private TextMeshProUGUI statToolTipText;

    protected override void Awake()
    {
        base.Awake();
        playerStats = FindAnyObjectByType<Player_Stats>();
        statToolTipText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void ShowToolTip(bool show, RectTransform targetRect, StatType statType)
    {
        base.ShowToolTip(show, targetRect);
        statToolTipText.text = GetStatTextByType(statType);
    }

    public string GetStatTextByType(StatType type)
    {
        switch (type)
        {
            // 主要属性
            case StatType.Strength:
                return "每点提升1点物理伤害。\n每点提升0.5%暴击伤害。";
            case StatType.Agility:
                return "每点提升0.3%暴击率。\n每点提升0.5%闪避率。";
            case StatType.Intelligence:
                return "每点提升0.5%元素抗性。\n每点增加1点元素伤害。\n(所有元素伤害都为0时,该加成不生效)";
            case StatType.Vitality:
                return "每点提升5点最大生命。\n每点提升1点护甲。";

            // 物理伤害
            case StatType.Damage:
                return "决定你攻击造成的物理伤害。";
            case StatType.CritChance:
                return "攻击造成暴击的几率。";
            case StatType.CritPower:
                return "暴击时提升的伤害比例。";
            case StatType.ArmorReduction:
                return "攻击无视目标护甲的百分比。";
            case StatType.AttackSpeed:
                return "决定你攻击的速度。";

            // 防御
            case StatType.MaxHealth:
                return "决定你总共拥有多少生命值。";
            case StatType.HealthRegen:
                return "每秒回复的生命值。";
            case StatType.Armor:
                return "减少受到的物理伤害。\n(上限85%)\n当前伤害减免: " + (playerStats.GetArmorMitigation(0) * 100f).ToString("0.#") + "%";
            case StatType.Evasion:
                return "闪避攻击的几率。\n(上限80%)";

            // 元素
            case StatType.FireDamage:
                return "火焰属性伤害。";
            case StatType.IceDamage:
                return "冰霜属性伤害。";
            case StatType.LightningDamage:
                return "闪电属性伤害。";
            case StatType.ElementalDamage:
                return "三种元素中伤害最高的元素伤害(其余元素减半,并附加智力加成)。";
            case StatType.FireResistance:
                return "减少受到的火焰伤害(上限75%)。";
            case StatType.IceResistance:
                return "减少受到的冰霜伤害(上限75%)。";
            case StatType.LightningResistance:
                return "减少受到的闪电伤害(上限75%)。";

            default:
                return "";
        }
    }
}
