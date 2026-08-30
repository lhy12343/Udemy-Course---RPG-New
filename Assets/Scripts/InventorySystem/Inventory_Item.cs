using System;
using UnityEngine;

[Serializable]
public class Inventory_Item
{
    private string itemId; // 每个实例的唯一ID，用于区分同名装备的加成来源

    public ItemDataSO itemData;
    public int stackSize = 1;

    public ItemModifier[] modifiers { get; private set; }

    public Inventory_Item(ItemDataSO itemData)
    {
        this.itemData = itemData;
        
        itemId = (itemData != null ? itemData.itemName : "unknown") + " - " + Guid.NewGuid();
    }

    // 加成来源：实例唯一（如 幸运之戒f0a1b2c3...），同名装备也能各算各的、各删各的。
    // 场景反序列化的物品不经过构造函数、itemId 为空，退回物品名。
    public string ModifierSource()
    {
        if (itemData == null)
            return "unknown";
        return string.IsNullOrEmpty(itemId) ? itemData.itemName : itemId;
    }

    public void AddModifiers(Entity_Stats playerStats)
    {
        // 场景序列化的物品不经过构造函数，modifiers 是 null，这里现取
        ItemModifier[] mods = EquipmentData()?.modifiers;
        if (mods == null)
            return;

        foreach (var mod in mods)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            if (statToModify == null)   // 未实现的属性类型：跳过，避免空引用崩溃
                continue;
            statToModify.AddModifier(mod.value, ModifierSource());
        }
    }

    public void RemoveModifiers(Entity_Stats playerStats)
    {
        ItemModifier[] mods = EquipmentData()?.modifiers;
        if (mods == null)
            return;

        foreach (var mod in mods)
        {
            Stat statToModify = playerStats.GetStatByType(mod.statType);
            if (statToModify == null)
                continue;
            statToModify.RemoveModifier(ModifierSource());
        }
    }

    public ItemEffect_DataSO itemEffect => itemData ? itemData.itemEffect : null;

    public void AddItemEffect(Player player) => itemEffect?.Subscribe(player);
    public void RemoveItemEffect() => itemEffect?.Unsubscribe();

    private EquipmentDataSO EquipmentData()
    {
        if (itemData is EquipmentDataSO equipment)
            return equipment;

        return null;
    }

    // 装备词条（供 UI 展示用）；非装备物品返回 null
    public ItemModifier[] Modifiers => EquipmentData()?.modifiers;

    public bool CanAddStack() => stackSize < itemData.maxStackSize;
    public int GetRemainingSpace() => itemData.maxStackSize - stackSize;
    public void AddStack() => stackSize++;
    public void RemoveStack()
    {
        if (stackSize > 0)
            stackSize--;
    }
}
