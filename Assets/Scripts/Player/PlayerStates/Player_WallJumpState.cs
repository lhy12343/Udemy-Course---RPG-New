using UnityEngine;

/// <summary>
/// 玩家墙跳状态，施加远离墙壁的力
/// </summary>
public class Player_WallJumpState : PlayerState
{
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.wallJumpForce.x * -player.facingDir, player.wallJumpForce.y);
    }

    public override void Update()
    {
        base.Update();

        if (player.wallDetected)
            stateMachine.ChangeState(player.wallSlideState);

        else if (rb.linearVelocity.y < 0)
            stateMachine.ChangeState(player.fallState);
    }
}
