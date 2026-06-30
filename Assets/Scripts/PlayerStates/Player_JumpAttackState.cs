using UnityEngine;

public class Player_JumpAttackState : PlayerState
{
    private bool touchedGround; // 检测是否在地面
    public Player_JumpAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchedGround = false; // 重置检测

        player.SetVelocity(player.jumpAttackVelocity.x *player.facingDir, player.jumpAttackVelocity.y); // 跳跃攻击speed
    }

    public override void Update()
    {
        base.Update();

        if (player.groundDetected && !touchedGround) // 检测是否在地面
        {
            touchedGround = true; // 检测到地面
            anim.SetTrigger("jumpAttackTrigger"); // // 触发 start → end 动画过渡
            player.SetVelocity(0,rb.linearVelocity.y); // 恢复水平速度
        }

        if (triggerCalled && player.groundDetected) // 检测动画触发器并检查是否在地面
        {
            stateMachine.ChangeState(player.idleState); // 切换到Idle状态
        }
    }
}