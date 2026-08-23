using System;

[Serializable]
public class Inventory_Item
{
    public ItemDataSO itemData;
    public int stackSize = 1;

    public Inventory_Item(ItemDataSO itemData)
    {
        this.itemData = itemData;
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
            statToModify.AddModifier(mod.value, itemData.itemName);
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
            statToModify.RemoveModifier(itemData.itemName);
        }
    }

    private EquipmentDataSO EquipmentData()
    {
        if (itemData is EquipmentDataSO equipment)
            return equipment;

        return null;
    }

    public bool CanAddStack() => stackSize < itemData.maxStackSize;
    public int GetRemainingSpace() => itemData.maxStackSize - stackSize;
    public void AddStack() => stackSize++;
    public void RemoveStack()
    {
        if (stackSize > 0)
            stackSize--;
    }
}
