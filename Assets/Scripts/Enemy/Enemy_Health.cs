using UnityEngine;

/// <summary>
/// 敌人生命值组件，继承 Entity_Health，受伤时触发战斗状态
/// </summary>
public class Enemy_Health : Entity_Health
{
    private Enemy enemy => GetComponent<Enemy>();

    public override void TakeDamage(float damage, Transform damageDealer)
    {
        base.TakeDamage(damage, damageDealer);

        if (isDead)
            return;

        if (damageDealer.GetComponent<Player>() != null)
            enemy.TryEnterBattleState(damageDealer);

    }
}
