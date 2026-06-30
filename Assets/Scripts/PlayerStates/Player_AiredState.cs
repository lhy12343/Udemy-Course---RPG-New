using UnityEngine;

public class Player_AiredState : PlayerState
{
    public Player_AiredState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x != 0) // 如果水平移动输入不为零
            player.SetVelocity(player.moveInput.x * (player.moveSpeed * player.inAirMoveMultiplier), rb.linearVelocity.y); // 设置角色的空中水平速度为输入值乘以移动速度和空中移动速度乘数，保持垂直速度不变
    
        if (input.Player.Attack.WasPressedThisFrame()) // 如果攻击输入在这一帧被执行
            stateMachine.ChangeState(player.jumpAttackState); // 改变状态为JumpAttack
    }
}
