using UnityEngine;

public class Enemy_GroundedState : EnemyState
{
    public Enemy_GroundedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if(enemy.PlayerDetection() == true) // 如果检测到玩家
        {
            stateMachine.ChangeState(enemy.battleState); // 切换到战斗状态.
        }
    }

}
