using UnityEngine;

/// <summary>
/// 玩家墙滑状态，减慢下落速度，允许快降
/// </summary>
public class Player_WallSlideState : PlayerState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        HandleWallSlide();

        if(input.Player.Jump.WasPerformedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);

        // 先判地面，避免落地前误切FallState闪一帧
        if(player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
            if (player.moveInput.x != player.facingDir) player.Flip();
        }
        else if (player.wallDetected == false)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }

    private void HandleWallSlide()
    {
        // 贴墙时水平速度固定为0，避免左右移动导致角色翻转、离开墙壁
        if (player.moveInput.y < 0 && player.groundDetected == false)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y * player.wallSlideSlowMultiplier);
    }

}
