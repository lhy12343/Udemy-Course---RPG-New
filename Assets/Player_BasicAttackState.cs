using UnityEngine;

public class Player_BasicAttackState : EntityState
{
    private float attackVelocityTimer; // 攻击计时器
    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        GenerateAttackVelocity(); // 生成攻击速度
    }

    public override void Update()
    {
        base.Update();
        HandleAttackVelocity();
        
        if (triggerCalled) // 检测动画触发器
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime; // 攻击计时器减一

        if (attackVelocityTimer < 0) // 如果攻击计时器小于0
            player.SetVelocity(0, rb.linearVelocity.y); // 攻击时锁定水平移动，仅保留垂直速度（下落/上升） 
    }
    
    private void GenerateAttackVelocity() // 生成攻击速度
    {
        attackVelocityTimer = player.attackVelocityDuration; // 攻击计时器初始化
        player.SetVelocity(player.attackVelocity.x * player.facingDir, player.attackVelocity.y); // 攻击时设置水平速度
    }
}
