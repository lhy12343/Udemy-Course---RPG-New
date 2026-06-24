using UnityEngine;

public class Player_MoveState : Player_GroundedState // 创建一个玩家移动状态类，继承自玩家接地状态类
{
    public Player_MoveState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x == 0 || player.wallDetected) // 如果没有水平移动输入或者检测到墙
        {
            stateMachine.ChangeState(player.idleState); // 切换回待机状态
        }

        player.SetVelocity(player.moveInput.x * player.moveSpeed, rb.linearVelocity.y); // 设置角色的移动速度
    }
}
