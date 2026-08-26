using TMPro;
using UnityEngine;

public class UI_StatSlot : MonoBehaviour
{
    private Entity_Stats playerStats;
    private RectTransform rect;
    private UI ui;

    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statName;
    [SerializeField] private TextMeshProUGUI statValue;

    private void OnValidate()
    {
        gameObject.name = "UI_Stat - " + statType.GetChineseName();
        if (statName != null)
            statName.text = statType.GetChineseName();
    }

    private void Awake()
    {
        ui = GetComponentInParent<UI>();
        rect = GetComponent<RectTransform>();
        playerStats = FindAnyObjectByType<Entity_Stats>();
    }

    public void UpdateStatValue()
    {
        if (playerStats == null)
            return;

        if (statValue != null)
            statValue.text = GetStatValue().ToString("0.#") + (statType.IsPercentageStat() ? "%" : "");
    }

    private float GetStatValue()
    {
        switch (statType)
        {
            case StatType.Damage:
                return playerStats.GetBaseDamage();
            case StatType.CritChance:
                return playerStats.GetCritChance();
            case StatType.CritPower:
                return playerStats.GetCritPower();
            case StatType.ElementalDamage:
                return playerStats.GetElementalDamage(out _);
            default:
                Stat stat = playerStats.GetStatByType(statType);
                return stat != null ? stat.GetValue() : 0;
        }
    }
}
