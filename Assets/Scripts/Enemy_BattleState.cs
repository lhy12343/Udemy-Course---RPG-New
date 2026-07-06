using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform player; // 玩家Transform组件的引用
    private float lastTimeWasInBattle; // 上次进入战斗状态的时间
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        if(player == null) // 如果玩家Transform组件的引用为空
            player = enemy.PlayerDetected().transform; // 获取玩家的Transform组件

        if(ShouldRetreat()) // 如果敌人和玩家之间的距离小于最小撤退距离
            rb.linearVelocity = new Vector2(enemy.retreatVelocity.x * -DirectionToPlayer(), enemy.retreatVelocity.y); // 设置敌人的线性速度为撤退速度乘以方向向量
            enemy.HandleFlip(DirectionToPlayer()); // 调用敌人的翻转方法，传入方向向量作为参数
    }


    public override void Update()
    {
        base.Update();

        if(enemy.PlayerDetected()) // 如果玩家被检测到
            UpdateBattleTimer();

        if(BattleTimeIsOver()) // 如果战斗时间已经结束
            stateMachine.ChangeState(enemy.idleState); // 切换到空闲状态

        if(WithinAttackRange() && enemy.PlayerDetected()) // 如果敌人和玩家之间的距离小于攻击距离且玩家被检测到
            stateMachine.ChangeState(enemy.attackState); // 切换到攻击状态
        else 
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocity.y); // 否则设置移动速度为战斗移动速度乘以方向向量
    }

    private void UpdateBattleTimer() => lastTimeWasInBattle = Time.time; // 更新上次进入战斗状态的时间为当前时间

    private bool BattleTimeIsOver() => Time.time > lastTimeWasInBattle + enemy.battleTimeDuration; // 检查战斗时间是否已经结束

    private bool WithinAttackRange() => DistanceToPlayer() < enemy.attackDistance; // 检查敌人和玩家之间的距离是否小于攻击距离
    private bool ShouldRetreat() => DistanceToPlayer() < enemy.minRetreatDistance; // 检查敌人和玩家之间的距离是否小于最小撤退距离
    private float DistanceToPlayer()
    {
        if(player == null) // 如果玩家Transform组件的引用为空
            return float.MaxValue; // 返回一个非常大的浮点数，表示敌人和玩家之间的距离无穷大

        return Mathf.Abs(player.position.x - enemy.transform.position.x); // 返回敌人和玩家之间的水平距离的绝对值
    }

    private int DirectionToPlayer()
    {
        if(player == null) // 如果玩家Transform组件的引用为空
            return 0; // 返回
        
        return player.position.x > enemy.transform.position.x ? 1 : -1; // 如果玩家在敌人右侧，则返回1，否则返回-1
    }

}
