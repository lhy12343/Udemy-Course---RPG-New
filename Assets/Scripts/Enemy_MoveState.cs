using UnityEngine;

public class Enemy_MoveState : Enemy_GroundedState
{
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (enemy.groundDetected == false || enemy.wallDetected) // 如果没有检测到地面或者检测到墙壁
            enemy.Flip();
    }

    public override void Update()
    {
        base.Update();

        enemy.SetVelocity(enemy.moveSpeed * enemy.facingDir, rb.linearVelocity.y); // 设置移动速度.

        if (enemy.groundDetected == false || enemy.wallDetected) // 如果没有检测到地面或者检测到墙壁
            stateMachine.ChangeState(enemy.idleState); // 切换到待机状态.
    }
}
