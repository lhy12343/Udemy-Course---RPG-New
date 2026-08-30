using System.Text;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemType;
    [SerializeField] private TextMeshProUGUI itemInfo;

    public void ShowToolTip(bool show, RectTransform targetRect, Inventory_Item itemToShow)
    {
        // 隐藏时调用方传 null（OnPointerExit 等），只隐藏不碰文本，避免空引用
        if (itemToShow == null)
        {
            base.ShowToolTip(false, targetRect);
            return;
        }

        base.ShowToolTip(show, targetRect);

        itemName.text = itemToShow.itemData.itemName;
        itemType.text = itemToShow.itemData.itemType.GetChineseName();
        itemInfo.text = GetItemInfo(itemToShow);
        
    }

    public string GetItemInfo(Inventory_Item item)
    {
        if (item.itemData.itemType == ItemType.Material)
        return "用于制作。";

        if (item.itemData.itemType == ItemType.Consumable)
        return item.itemData.itemEffect.effectDescription;

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("");

        ItemModifier[] modifiers = item.Modifiers;
        if (modifiers == null)
            return sb.ToString();

        foreach (var mod in modifiers)
        {
            string modType = mod.statType.GetChineseName();
            string modValue = mod.value.ToString();
            string suffix = mod.statType.IsPercentageStat() ? "%" : "";
            sb.AppendLine("+ " + modValue + suffix + " " + modType);
        }

        if (item.itemEffect != null)
        {
            sb.AppendLine("");
            sb.AppendLine("独特效果:");
            sb.AppendLine(item.itemEffect.effectDescription);
        }

        return sb.ToString();  
    }

}
