using UnityEngine;

public class Enemy_IdleState : Enemy_GroundedState
{
    public Enemy_IdleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        stateTimer = enemy.idleTime; // 设置状态计时器为敌人的待机时间
    }
    
    public override void Update()
    {
        base.Update();

        if (stateTimer < 0) // 如果状态计时器小于0
        {
            stateMachine.ChangeState(enemy.moveState); // 状态计时器小于等于0时，切换为移动状态
        }
    }
}
