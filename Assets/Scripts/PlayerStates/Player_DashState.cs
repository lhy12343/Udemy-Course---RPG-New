using UnityEngine;

public class Player_DashState : PlayerState
{
    private float originalGravityScale; // 定义一个私有的浮点数变量来存储原始的重力缩放值
    private int dashDir; // 创建一个整数变量，用于存储 dash 方向
    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        dashDir = player.moveInput.x != 0 ? ((int)player.moveInput.x) : player.facingDir; // 获取 dash 输入方向
        stateTimer = player.dashDuration;

        originalGravityScale = rb.gravityScale; // 存储原始的重力缩放值
        rb.gravityScale = 0; // 暂时禁用重力
    }
    
    public override void Update()
    {
        base.Update();
        CancelDashIfNeeded(); // 检查到墙后的冲刺取消

        player.SetVelocity(player.dashSpeed * dashDir, 0); // 设置玩家的水平速度为冲刺速度，垂直速度为0

        if (stateTimer < 0)
        {
            if (player.groundDetected) // 如果玩家在dash状态时检测到地面
                stateMachine.ChangeState(player.moveState); // 恢复 move 状态
            else
                stateMachine.ChangeState(player.fallState); // 恢复 fall 状态
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, 0); // 停止玩家的移动，设置水平和垂直速度为0
        rb.gravityScale = originalGravityScale; // 恢复原始的重力缩放值
    }
    
    private void CancelDashIfNeeded() 
    {
        if(player.wallDetected) // 如果玩家在dash状态时检测到墙
        {
            if (player.groundDetected) // 如果玩家在dash状态时检测到地面
                stateMachine.ChangeState(player.moveState); // 恢复 move 状态
            else
                stateMachine.ChangeState(player.wallSlideState); // 恢复 wallSlide 状态
        }
    }
}
