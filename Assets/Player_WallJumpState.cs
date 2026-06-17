using UnityEngine;

public class Player_WallJumpState : EntityState
{
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(player.wallJumpForce.x * -player.facingDir, player.wallJumpForce.y); // 设置玩家的速度，使其在墙壁跳跃时向相反方向跳跃
    }

    public override void Update()
    {
        base.Update();

        if (rb.linearVelocity.y < 0) // 如果玩家的垂直速度小于0，说明玩家正在下落
            stateMachine.ChangeState(player.fallState); // 切换到下落状态
        
        if (player.wallDetected) // 如果玩家正在检测到墙壁
            stateMachine.ChangeState(player.wallSlideState); // 切换到墙侧状态
    }
}
