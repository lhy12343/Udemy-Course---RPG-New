using UnityEngine;
using System.Collections.Generic;

public class UI_Inventory : MonoBehaviour
{
    private Inventory_Player inventory;
    private UI_ItemSlot[] uiItemSlots;
    private UI_EquipSlot[] uiEquipSlots;

    [SerializeField] private Transform uiItemSlotParent;
    [SerializeField] private Transform uiEquipSlotParent;




    private void Awake()
    {
        // UI_EquipSlot 继承自 UI_ItemSlot，会被 GetComponentsInChildren 连带收集进来，
        // 必须过滤掉，否则 UpdateInventorySlots 会把装备槽当成物品槽刷新（物品多时会覆盖装备槽显示）
        var allSlots = GetComponentsInChildren<UI_ItemSlot>();
        var filteredSlots = new List<UI_ItemSlot>();
        foreach (var slot in allSlots)
        {
            if (slot is UI_EquipSlot == false)
                filteredSlots.Add(slot);
        }
        uiItemSlots = filteredSlots.ToArray();

        uiEquipSlots = uiEquipSlotParent.GetComponentsInChildren<UI_EquipSlot>();

        inventory = FindAnyObjectByType<Inventory_Player>();
        inventory.OnInventoryChanged += UpdateUI;

        UpdateUI();
    }

    private void UpdateUI()
    {
        UpdateInventorySlots();
        UpdateEquipmentSlots();
    }

    private void UpdateEquipmentSlots()
    {
        List<Inventory_EquipmentSlot> playerEquipList = inventory.equipList;

        for (int i = 0; i < uiEquipSlots.Length; i++)
        {
            var playerEquipSlot = playerEquipList[i];

            if (playerEquipSlot.HasItem() == false)
                uiEquipSlots[i].UpdateSlot(null);
            else 
               uiEquipSlots[i].UpdateSlot(playerEquipSlot.equipedItem);
        }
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
