using UnityEngine;

/// <summary>
/// 玩家跳跃状态，施加向上速度，下降时切换到下落
/// </summary>
public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        // 落地检测：上升阶段不承认落地，避免起跳后射线仍命中地面被误判
        if (rb.linearVelocity.y <= 0 && player.groundDetected)
        {
            if (player.moveInput.x != 0 && !player.wallDetected)
                stateMachine.ChangeState(player.moveState);
            else
                stateMachine.ChangeState(player.idleState);
            return;
        }

        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState) // 避免跳跃攻击下落时被切走
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
