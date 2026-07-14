using UnityEngine;

/// <summary>
/// 玩家待机状态，零速度，输入方向键切换到移动
/// </summary>
public class Player_IdleState : Player_GroundedState
{
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (player.moveInput.x == 0) // 只有没按方向键时才归零水平速度，防止落地瞬间刹车
            player.SetVelocity(0, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x == player.facingDir && player.wallDetected)
        return;

        if (player.moveInput.x != 0)
        {
            stateMachine.ChangeState(player.moveState);
        }
    }


}
