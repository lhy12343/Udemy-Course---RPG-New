using System.Collections.Generic;

/// <summary>
/// 枚举中文名映射。所有 UI 显示属性/物品类型时统一走这里，避免散落英文 ToString()。
/// </summary>
public static class EnumLocalization
{
    private static readonly Dictionary<StatType, string> statTypeNames = new Dictionary<StatType, string>
    {
        { StatType.MaxHealth, "最大生命" },
        { StatType.HealthRegen, "生命回复" },
        { StatType.Strength, "力量" },
        { StatType.Agility, "敏捷" },
        { StatType.Intelligence, "智力" },
        { StatType.Vitality, "活力" },
        { StatType.AttackSpeed, "攻击速度" },
        { StatType.Damage, "伤害" },
        { StatType.CritChance, "暴击率" },
        { StatType.CritPower, "暴击伤害" },
        { StatType.ArmorReduction, "护甲穿透" },
        { StatType.FireDamage, "火焰伤害" },
        { StatType.IceDamage, "冰霜伤害" },
        { StatType.LightningDamage, "闪电伤害" },
        { StatType.Armor, "护甲" },
        { StatType.Evasion, "闪避" },
        { StatType.IceResistance, "冰霜抗性" },
        { StatType.FireResistance, "火焰抗性" },
        { StatType.LightningResistance, "闪电抗性" },
        { StatType.ElementalDamage, "元素伤害" }
    };

    private static readonly Dictionary<ItemType, string> itemTypeNames = new Dictionary<ItemType, string>
    {
        { ItemType.Material, "材料" },
        { ItemType.Weapon, "武器" },
        { ItemType.Armor, "护甲" },
        { ItemType.Trinket, "饰品" },
    };

    // 以百分比显示（数值后面加 %）的属性
    private static readonly HashSet<StatType> percentageStats = new HashSet<StatType>
    {
        StatType.AttackSpeed,
        StatType.CritChance,
        StatType.CritPower,
        StatType.ArmorReduction,
        StatType.IceResistance,
        StatType.FireResistance,
        StatType.LightningResistance,
    };

    public static string GetChineseName(this StatType type) =>
        statTypeNames.TryGetValue(type, out var name) ? name : type.ToString();

    public static string GetChineseName(this ItemType type) =>
        itemTypeNames.TryGetValue(type, out var name) ? name : type.ToString();

    public static bool IsPercentageStat(this StatType type) => percentageStats.Contains(type);
}
