using System;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Buff effect", fileName = "Item effect data - Buff")]
public class ItemEffect_Buff : ItemEffect_DataSO
{
    [SerializeField] private BuffEffectData[] buffsToApply;
    [SerializeField] private float duration;
    [SerializeField] private string source = Guid.NewGuid().ToString();

    private Player_Stats playerStats;

    public override bool CanBeUsed()
    {
        if (playerStats == null)
            playerStats = FindAnyObjectByType<Player_Stats>();

        if (playerStats == null)
        {
            Debug.Log("找不到玩家属性组件，无法使用增益!");
            return false;
        }

        if (playerStats.CanApplyBuffOf(source))
        {
            return true;
        }
        else
        {
            Debug.Log("相同的增益效果不能应用两次!");
            return false;
        }
    }

    public override void ExecuteEffect()
    {
        // 防御：即使没走 CanBeUsed() 直接执行，也保证 playerStats 非空
        if (playerStats == null)
            playerStats = FindAnyObjectByType<Player_Stats>();

        playerStats.ApplyBuff(buffsToApply, duration, source);
    }
}
