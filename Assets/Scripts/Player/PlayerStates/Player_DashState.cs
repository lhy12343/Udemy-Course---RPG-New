using UnityEngine;

/// 玩家冲刺状态，短时间高速水平移动
public class Player_DashState : PlayerState
{
    private float originalGravityScale;
    private int dashDir;
    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        skillManager.dash.OnStartEffect();
        player.vfx.DoImageEchoEffect(player.dashDuration);
        player.isInvincible = true;

        dashDir = player.moveInput.x != 0 ? ((int)player.moveInput.x) : player.facingDir;
        stateTimer = player.dashDuration;

        originalGravityScale = rb.gravityScale;
        rb.gravityScale = 0;
        player.health.SetCanTakeDamage(false);
    }

    public override void Update()
    {
        base.Update();
        if (CancelDashIfNeeded())
            return;

        player.SetVelocity(player.dashSpeed * dashDir, 0);

        if (stateTimer < 0)
        {
            if (player.groundDetected)
                stateMachine.ChangeState(player.moveState);
            else
                stateMachine.ChangeState(player.fallState);
        }
    }

    public override void Exit()
    {
        base.Exit();

        skillManager.dash.OnEndEffect();
        player.isInvincible = false;
        player.health.SetCanTakeDamage(true);

        player.SetVelocity(0, 0);
        rb.gravityScale = originalGravityScale;
    }

    private bool CancelDashIfNeeded()
    {
        if(player.wallDetected)
        {
            if (player.groundDetected)
                stateMachine.ChangeState(player.moveState);
            else
                stateMachine.ChangeState(player.wallSlideState);
            return true;
        }
        return false;
    }
}
