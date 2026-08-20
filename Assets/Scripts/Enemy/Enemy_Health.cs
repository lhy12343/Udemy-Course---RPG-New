using UnityEngine;

/// 敌人生命值组件，继承 Entity_Health，受伤时触发战斗状态
public class Enemy_Health : Entity_Health
{
    private Enemy enemy;

    protected override void Awake()
    {
        base.Awake();
        enemy = GetComponent<Enemy>();
    }

    public override bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if(canTakeDamage == false)
        {
            return false;
        }

        bool wasHit = base.TakeDamage(damage, elementalDamage, element, damageDealer);
        if (wasHit == false)
            return false;

        // 玩家本体直接命中，或玩家技能对象（回响/碎片/飞剑）命中，都触发敌人进入战斗状态
        Player playerDealer = GetDealerPlayer(damageDealer);
        if (playerDealer != null)
            enemy.TryEnterBattleState(playerDealer.transform);

        return true;

    }

    /// 从伤害来源解析"归属玩家"：本体是 Player，或技能对象记录的所有者
    private Player GetDealerPlayer(Transform damageDealer)
    {
        Player playerDealer = damageDealer.GetComponent<Player>();
        if (playerDealer != null)
            return playerDealer;

        SkillObject_Base skillObject = damageDealer.GetComponent<SkillObject_Base>();
        return skillObject != null ? skillObject.owner : null;
    }
}
