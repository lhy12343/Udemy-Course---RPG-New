using UnityEngine;
using System.Collections.Generic;
using System;

public class Inventory_Base : MonoBehaviour
{
    public event Action OnInventoryChanged;

    public int maxInventorySize = 10;
    public List<Inventory_Item> itemList = new List<Inventory_Item>();

    protected virtual void Awake()
    {

    }

    public bool CanAddItem() => itemList.Count < maxInventorySize;
    public bool CanAddToStack(Inventory_Item itemToAdd)
    {
        List<Inventory_Item> stackableItems = itemList.FindAll(item => item.itemData == itemToAdd.itemData);

        foreach (var stack in stackableItems)
        {
            if (stack.CanAddStack())
                return true;

        }
        
        return false;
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

        OnInventoryChanged?.Invoke();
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

        OnInventoryChanged?.Invoke();
    }
}
