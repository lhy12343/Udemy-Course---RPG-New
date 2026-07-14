using UnityEngine;

/// <summary>
/// 玩家跳跃攻击状态，空中向下砸击
/// </summary>
public class Player_JumpAttackState : PlayerState
{
    private Player_Combat combat;
    private bool touchedGround;
    private bool attackPerformed;

    public Player_JumpAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        touchedGround = false;
        attackPerformed = false;

        player.SetVelocity(player.jumpAttackVelocity.x *player.facingDir, player.jumpAttackVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (!attackPerformed)
            attackPerformed = combat.TryPerformAttack();

        if (player.groundDetected && !touchedGround)
        {
            touchedGround = true;
            anim.SetTrigger("jumpAttackTrigger"); // 触发 start → end 动画过渡
            player.SetVelocity(0,rb.linearVelocity.y);
        }

        if (triggerCalled && player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}