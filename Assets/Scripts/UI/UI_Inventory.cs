using UnityEngine;
using System.Collections.Generic;

public class UI_Inventory : MonoBehaviour
{
    private UI_ItemSlot[] uiItemSlots;
    private Inventory_Base inventory;



    private void Awake()
    {
        uiItemSlots = GetComponentsInChildren<UI_ItemSlot>();

        inventory = FindAnyObjectByType<Inventory_Base>();
        inventory.OnInventoryChanged += UpdateInventorySlots;

        UpdateInventorySlots(); 
    }

    private void UpdateInventorySlots()
    {
        List<Inventory_Item> itemList = inventory.itemList;

        for (int i = 0; i < uiItemSlots.Length; i++)
        {
            if (i < itemList.Count)
            {
                uiItemSlots[i].UpdateSlot(itemList[i]);
            }
            else
            {
                uiItemSlots[i].UpdateSlot(null);
            }
        }
    }
}
