using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocity(rb.linearVelocity.x, player.jumpForce); // 设置角色的垂直速度为跳跃力量
    }

    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.y < 0) // 如果角色的垂直速度小于0，说明正在下落
        {
            stateMachine.ChangeState(player.fallState); // 切换到下落状态
        }
    }
}
