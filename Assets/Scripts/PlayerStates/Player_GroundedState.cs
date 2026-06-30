using UnityEngine;

public class Player_GroundedState : PlayerState
{
    // 创建构造函数
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        
        if(rb.linearVelocity.y < -0.5f && !player.groundDetected) // 如果垂直速度小于阈值且不在地面，说明正在下落
        {
            stateMachine.ChangeState(player.fallState); // 切换到下落状态
        }


        if (input.Player.Jump.WasPerformedThisFrame()) // 如果跳跃输入在这一帧被执行
        {
            stateMachine.ChangeState(player.jumpState); // 切换到跳跃状态
        }

        if(input.Player.Attack.WasPerformedThisFrame()) // 如果攻击输入在这一帧被执行
        {
            stateMachine.ChangeState(player.basicAttackState); // 切换到基础攻击状态
        }
    }
    
}
