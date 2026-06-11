using UnityEngine;

public class Player_IdleState : EntityState // 继承EntityState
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
