using UnityEngine;

/// <summary>
/// 玩家地面状态基类，处理跳跃、下落和攻击状态转换
/// </summary>
public class Player_GroundedState : PlayerState
{
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if(rb.linearVelocity.y < -0.5f && !player.groundDetected)
        {
            stateMachine.ChangeState(player.fallState);
        }


        if (input.Player.Jump.WasPerformedThisFrame())
        {
            stateMachine.ChangeState(player.jumpState);
        }

        if(input.Player.Attack.WasPerformedThisFrame())
        {
            stateMachine.ChangeState(player.basicAttackState);
        }
    }

}
