using UnityEngine;
using System.Collections.Generic;
using System;

public class Inventory_Base : MonoBehaviour
{
    public event Action OnInventoryChange;

    public int maxInventorySize = 10;
    public List<Inventory_Item> itemList = new List<Inventory_Item>();

    protected virtual void Awake()
    {

    }

    public void TryUseItem(Inventory_Item itemToUse)
    {
        Inventory_Item consumable = itemList.Find(item => item == itemToUse);

        if (consumable == null)
            return;

        if (consumable.itemData.itemEffect == null)
            return;

        // 先用 CanBeUsed() 判断效果能否使用（如同名 buff 不能叠加），不能用则不消耗物品
        if (consumable.itemData.itemEffect.CanBeUsed() == false)
            return;

        consumable.itemData.itemEffect.ExecuteEffect();

        if (consumable.stackSize > 1)
            consumable.RemoveStack();
        else
            RemoveItem(consumable);
        OnInventoryChange?.Invoke();
    }

    public bool CanAddItem() => itemList.Count < maxInventorySize;
    public Inventory_Item FindStackable(Inventory_Item itemToAdd)
    {
        List<Inventory_Item> stackableItems = itemList.FindAll(item => item.itemData == itemToAdd.itemData);

        foreach (var stackableItem in stackableItems)
        {
            if (stackableItem.CanAddStack())
                return stackableItem;

        }

        return null;
    }

    public bool CanAddItem(Inventory_Item itemToAdd)
    {
        if (itemToAdd == null || itemToAdd.stackSize <= 0)
            return false;

        int maxPerSlot = Mathf.Max(1, itemToAdd.itemData.maxStackSize);
        int totalSpace = 0;

        // 已有同类型槽剩余的可叠空间
        foreach (Inventory_Item slot in itemList)
        {
            if (slot.itemData == itemToAdd.itemData)
                totalSpace += slot.GetRemainingSpace();
        }

        // 加上空槽能装下的总量
        int emptySlots = Mathf.Max(0, maxInventorySize - itemList.Count);
        totalSpace += emptySlots * maxPerSlot;

        return totalSpace >= itemToAdd.stackSize;
    }

    public bool AddItem(Inventory_Item itemToAdd)
    {
        if (!CanAddItem(itemToAdd))
            return false;

        int remainingToAdd = itemToAdd.stackSize;
        int maxPerSlot = Mathf.Max(1, itemToAdd.itemData.maxStackSize);

        // 1) 先填满已有可叠槽
        foreach (Inventory_Item slot in itemList)
        {
            if (remainingToAdd <= 0)
                break;

            if (slot.itemData == itemToAdd.itemData && slot.CanAddStack())
            {
                int toAdd = Mathf.Min(slot.GetRemainingSpace(), remainingToAdd);
                slot.stackSize += toAdd;
                remainingToAdd -= toAdd;
            }
        }

        // 2) 剩余数量拆成新槽
        while (remainingToAdd > 0)
        {
            int stackSize = Mathf.Min(remainingToAdd, maxPerSlot);
            Inventory_Item newItem = new Inventory_Item(itemToAdd.itemData);
            newItem.stackSize = stackSize;
            itemList.Add(newItem);
            remainingToAdd -= stackSize;
        }

        OnInventoryChange?.Invoke();
        return true;
    }

    public Inventory_Item FindItem(ItemDataSO itemData)
    {
        return itemList.Find(item => item.itemData == itemData);
    }

    public void RemoveItem(Inventory_Item item)
    {
        if (item == null || !itemList.Contains(item))
            return;

        item.RemoveStack();

        if (item.stackSize <= 0)
            itemList.Remove(item);

        OnInventoryChange?.Invoke();
    }
}
