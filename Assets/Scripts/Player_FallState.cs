using UnityEngine;

public class Player_FallState : Player_AiredState
{
    public Player_FallState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.groundDetected) // 如果检测到地面
        {
            if (player.moveInput.x != 0 && !player.wallDetected) // 如果有水平输入且没贴墙，直接走
                stateMachine.ChangeState(player.moveState);
            else
                stateMachine.ChangeState(player.idleState); // 否则待机
        }

        if (player.wallDetected) // 如果检测到墙
        {
            stateMachine.ChangeState(player.wallSlideState); // 切换到墙侧状态
        }
    }
}
