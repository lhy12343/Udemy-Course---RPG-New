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

        // 落地检测：撞天花板被弹回地面时能正常退出，避免卡在跳跃/下落动画
        if (player.groundDetected)
        {
            if (player.moveInput.x != 0 && !player.wallDetected)
                stateMachine.ChangeState(player.moveState);
            else
                stateMachine.ChangeState(player.idleState);
            return;
        }

        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState) // "避免跳跃攻击下落时被切走"
        {
            stateMachine.ChangeState(player.fallState); // 切换到下落状态
        }
    }
}
