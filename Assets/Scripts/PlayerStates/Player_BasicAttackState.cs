using UnityEngine;

public class Player_BasicAttackState : PlayerState
{
    private float attackVelocityTimer; // 攻击计时器
    private float lastTimeAttacked; // 最后攻击时间

    private bool comboAttackQueued; // 是否进行连击
    private int attackDir; // 攻击方向
    private int comboIndex = 1; // 攻击次数
    private int comboLimit = 3; // 攻击次数限制
    private const int FirstComboIndex = 1; // 第一次攻击的索引为1 在动画器里寻找baiscAttackIndex


    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        if (comboLimit != player.attackVelocity.Length) // 数组长度与连击次数不匹配
        {
            Debug.LogError("attackVelocity 数组长度与连击次数不匹配，已自动修正");
            comboLimit = player.attackVelocity.Length; // 将连击上限修正为数组长度，防止索引越界
        }
    }

    public override void Enter()
    {
        base.Enter();
        comboAttackQueued = false; // 清空连击队列
        ResetComboIndexIfNeeded(); // 重置攻击次数

        attackDir = player.moveInput.x != 0 ? ((int)player.moveInput.x) : player.facingDir; // 获取攻击方向

        anim.SetInteger("baiscAttackIndex", comboIndex); // 设置攻击次数
        ApplyAttackVelocity(); // 生成攻击速度
    }



    public override void Update()
    {
        base.Update();
        HandleAttackVelocity(); // 处理攻击速度

        if (input.Player.Attack.WasPressedThisFrame()) // 如果攻击输入在这一帧被执行
            QueueNextAttack(); // 添加下一次攻击

        if (triggerCalled) // 检测动画触发器
            HandleStateExit();
    }

    public override void Exit()
    {
        base.Exit();
        comboIndex++; // 攻击次数加一
        lastTimeAttacked = Time.time; // 记录最后攻击时间
    }

    private void HandleStateExit()
    {
        if (comboAttackQueued) // 如果进行连击
        {
            anim.SetBool(animBoolName, false); // 停止攻击
            player.EnterAttackStateWithDelay(); // 进入攻击状态
        }
        else
            stateMachine.ChangeState(player.idleState); // 否则进入待机状态
    }

    private void QueueNextAttack()
    {
        if (comboIndex < comboLimit) // 如果攻击次数小于限制
            comboAttackQueued = true;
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
        player.SetVelocity(attackVelocity.x * attackDir, attackVelocity.y); // 攻击时设置水平速度
    }

    private void ResetComboIndexIfNeeded()
    {
        if (comboIndex > comboLimit || Time.time - lastTimeAttacked > player.comboResetTime) // 如果攻击次数大于限制或者超过攻击间隔时间
            comboIndex = FirstComboIndex; // 重置攻击次数
    }
}
