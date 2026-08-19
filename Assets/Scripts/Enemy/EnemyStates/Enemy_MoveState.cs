using UnityEngine;

/// <summary>
/// 敌人巡逻状态，按朝向移动，遇墙/边缘翻转
/// </summary>
public class Enemy_MoveState : Enemy_GroundedState
{
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (enemy.groundDetected == false || enemy.wallDetected)
            enemy.Flip();
    }

    public override void Update()
    {
        base.Update();

        if (stateMachine.currentState != this)
            return;

        enemy.SetVelocity(enemy.GetMoveSpeed() * enemy.facingDir, rb.linearVelocity.y);

        if (enemy.groundDetected == false || enemy.wallDetected)
            stateMachine.ChangeState(enemy.idleState);
    }
}
