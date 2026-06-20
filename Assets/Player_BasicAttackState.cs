using UnityEngine;

public class Player_BasicAttackState : EntityState
{
    private float attackVelocityTimer; // 攻击计时器

    private const int FirstComboIndex = 1; // 第一次攻击的索引为1 在动画器里寻找baiscAttackIndex
    private int comboIndex = 1; // 攻击次数
    private int comboLimit = 3; // 攻击次数限制

    private float lastTimeAttacked; // 最后攻击时间
    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        if (comboIndex != player.attackVelocity.Length) // 数组长度与连击次数不匹配
        {
            Debug.LogError("attackVelocity 数组长度与连击次数不匹配，已自动修正");
            comboIndex = player.attackVelocity.Length; // 将连击次数修正为数组长度，防止索引越界
        }
    }

    public override void Enter()
    {
        base.Enter();

        ResetComboIndexIfNeeded(); // 重置攻击次数

        anim.SetInteger("baiscAttackIndex", comboIndex); // 设置攻击次数
        ApplyAttackVelocity(); // 生成攻击速度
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

    public override void Exit()
    {
        base.Exit();
        comboIndex++; // 攻击次数加一
        lastTimeAttacked = Time.time; // 记录最后攻击时间
    }

    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime; // 攻击计时器减一

        if (attackVelocityTimer < 0) // 如果攻击计时器小于0
            player.SetVelocity(0, rb.linearVelocity.y); // 攻击时锁定水平移动，仅保留垂直速度（下落/上升） 
    }

    private void ApplyAttackVelocity() // 生成攻击速度
    {
        Vector2 attackVelocity = player.attackVelocity[comboIndex - 1]; // 获取当前攻击速度

        attackVelocityTimer = player.attackVelocityDuration; // 攻击计时器初始化
        player.SetVelocity(attackVelocity.x * player.facingDir, attackVelocity.y); // 攻击时设置水平速度
    }

    private void ResetComboIndexIfNeeded()
    {
        if (comboIndex > comboLimit || Time.time - lastTimeAttacked > player.comboResetTime) // 如果攻击次数大于限制或者超过攻击间隔时间
            comboIndex = FirstComboIndex; // 重置攻击次数
    }
}
