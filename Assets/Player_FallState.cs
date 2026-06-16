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
            stateMachine.ChangeState(player.idleState); // 切换到待机状态
        }

        if (player.wallDetected) // 如果检测到墙
        {
            stateMachine.ChangeState(player.wallSlideState); // 切换到墙侧状态
        }
    }
}
