using UnityEngine;

public class Player_IdleState : Player_GroundedState // 创建一个玩家待机状态类，继承自玩家接地状态类
{
    // 构造函数，调用基类的构造函数来初始化状态机对象和状态名称
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Enter() // 进入待机状态时，设置角色的动画参数为待机状态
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

        if (player.moveInput.x != 0) // 如果有水平移动输入
        {
            stateMachine.ChangeState(player.moveState); // 切换到移动状态
        }
    }


}
