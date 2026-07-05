using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform player; // 玩家Transform组件的引用
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        if(player == null) // 如果玩家Transform组件的引用为空
            player = enemy.PlayerDetection().transform; // 获取玩家的Transform组件
    }


    public override void Update()
    {
        base.Update();

        if(WithinAttackRange()) // 如果敌人和玩家之间的距离小于攻击距离
            stateMachine.ChangeState(enemy.attackState); // 切换到攻击状态
        else 
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocity.y); // 否则设置移动速度为战斗移动速度乘以方向向量
    }
    private bool WithinAttackRange()
    {
        return DistanceToPlayer() < enemy.attackDistance;  // 如果敌人和玩家之间的距离小于攻击距离，则返回真
    }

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
