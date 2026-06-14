using UnityEngine;

public class Player_IdleState : Player_GroundedState // 创建一个玩家待机状态类，继承自玩家接地状态类
{
    // 构造函数，调用基类的构造函数来初始化状态机对象和状态名称
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x != 0) // 如果有水平移动输入
        {
            stateMachine.ChangeState(player.moveState); // 切换到移动状态
        }
    }


}
