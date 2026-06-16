using UnityEngine;

public class Player_WallSlideState : EntityState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        HandleWallSlide(); // 调用处理墙壁滑行的方法


        if(player.groundDetected) // 先判地面，避免落地前误切FallState闪一帧
        {
            stateMachine.ChangeState(player.idleState);
            if (player.moveInput.x != player.facingDir) player.Flip();
        }
        else if (player.wallDetected == false) // 确实无墙且未落地才切下落
        {
            stateMachine.ChangeState(player.fallState);
        }
    }

    private void HandleWallSlide() // 处理墙壁滑行的方法
    {
        if (player.moveInput.y < 0 && player.groundDetected == false) // 如果玩家的垂直输入小于0且未检测到地面
            player.SetVelocity(player.moveInput.x,rb.linearVelocity.y); // 将玩家的水平速度设置为输入的x值，并保持垂直速度不变
        else 
            player.SetVelocity(player.moveInput.x, rb.linearVelocity.y * player.wallSlideSlowMultiplier); // 否则，将玩家的水平速度设置为输入的x值，并将垂直速度乘以墙壁滑行速度乘数以实现滑行效果
    }

}
