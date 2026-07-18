using UnityEngine;

/// <summary>
/// 敌人生命值组件，继承 Entity_Health，受伤时触发战斗状态
/// </summary>
public class Enemy_Health : Entity_Health
{
    private Enemy enemy;

    protected override void Awake()
    {
        base.Awake();
        enemy = GetComponent<Enemy>();
    }

    public override bool TakeDamage(float damage, Transform damageDealer)
    {
        if (base.TakeDamage(damage, damageDealer) == false)
            return false;

        if (damageDealer.GetComponent<Player>() != null)
            enemy.TryEnterBattleState(damageDealer);

        return true;

    }
}
