using UnityEngine;

/// 敌人地面状态基类，检测到玩家时切换到战斗状态
public class Enemy_GroundedState : EnemyState
{
    public Enemy_GroundedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if(enemy.PlayerDetected())
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }

}
