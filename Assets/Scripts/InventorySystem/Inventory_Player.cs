using UnityEngine;
using System.Collections.Generic;

public class Inventory_Player : Inventory_Base
{
    private Entity_Stats playerStats;
    public List<Inventory_EquipmentSlot> equipList;

    protected override void Awake()
    {
        base.Awake();
        playerStats = GetComponent<Entity_Stats>();
    }

    public void TryEquipItem(Inventory_Item item)
    {
        Inventory_Item inventoryItem = FindItem(item.itemData);
        if (inventoryItem == null)
            return;

        var matchingSlots = equipList.FindAll(slot => slot.slotType == item.itemData.itemType);

        // 有空的匹配槽 → 直接穿上
        foreach (var slot in matchingSlots)
        {
            if (slot.HasItem() == false)
            {
                EquipItem(inventoryItem, slot);
                return;
            }
        }

        // 没有空槽 → 替换第一个匹配槽的装备
        // 本质是等价交换：新装备出背包（腾1格）→ 旧装备进背包（占1格），净数量不变，
        // 所以不受背包容量限制，满包也能替换
        if (matchingSlots.Count == 0)
            return;

        var slotToReplace = matchingSlots[0];
        var itemToUnequip = slotToReplace.equipedItem;

        // 1) 移除旧装备的属性加成
        itemToUnequip.RemoveModifiers(playerStats);

        // 2) 穿上新装备（加属性 + 移出背包，腾出1个空位）
        EquipItem(inventoryItem, slotToReplace);

        // 3) 旧装备放回背包（此时背包必有空位）
        itemToUnequip.stackSize = Mathf.Max(1, itemToUnequip.stackSize);
        AddItem(itemToUnequip);
    }

    private void EquipItem(Inventory_Item itemToEquip, Inventory_EquipmentSlot slot)
    {
        slot.equipedItem = itemToEquip;
        slot.equipedItem.AddModifiers(playerStats);

        RemoveItem(itemToEquip);
    }

    public void UnequipItem(Inventory_Item itemToUnequip)
    {
        if (itemToUnequip == null)
            return;

        if (CanAddItem() == false)
        {
            Debug.Log(" 没有空间! ");
            return;
        }

        // 找到真正装着这件装备的槽位，而不是无脑操作第一个槽
        Inventory_EquipmentSlot slot = equipList.Find(s => s.equipedItem == itemToUnequip);
        if (slot == null)
            return;

        slot.equipedItem.RemoveModifiers(playerStats);
        slot.equipedItem = null;

        // 装备时 RemoveItem 把 stackSize 减成了 0，放回背包前恢复成 1
        itemToUnequip.stackSize = Mathf.Max(1, itemToUnequip.stackSize);

        AddItem(itemToUnequip);

        // 卸掉加生命上限的装备后，当前血量不能超过新的上限
        GetComponent<Entity_Health>()?.ClampHealthToMax();
    }
}
