using UnityEngine;

public class UI_PlayerStats : MonoBehaviour
{
    private UI_StatSlot[] uiStatSlots;
    private Inventory_Player inventory;
    private Player_Stats playerStats;

    private void Awake()
    {
        uiStatSlots = GetComponentsInChildren<UI_StatSlot>();

        inventory = FindAnyObjectByType<Inventory_Player>();
        if (inventory != null)
            inventory.OnInventoryChange += UpdateStatsUI;

        playerStats = FindAnyObjectByType<Player_Stats>();
        if (playerStats != null)
            playerStats.OnStatsChanged += UpdateStatsUI;
    }

    private void OnDestroy()
    {
        if (inventory != null)
            inventory.OnInventoryChange -= UpdateStatsUI;
        if (playerStats != null)
            playerStats.OnStatsChanged -= UpdateStatsUI;
    }

    private void Start()
    {
        UpdateStatsUI();
    }

    private void UpdateStatsUI()
    {
        foreach (var statSlot in uiStatSlots)
        {
            statSlot.UpdateStatValue();
        }
    }
}
