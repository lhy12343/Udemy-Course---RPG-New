using UnityEngine;

public class Player_GroundedState : EntityState
{
    // 创建构造函数
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();


        if (input.Player.Jump.WasPerformedThisFrame()) // 如果跳跃输入在这一帧被执行
        {
            stateMachine.ChangeState(player.jumpState); // 切换到跳跃状态
        }
    }
    
}
