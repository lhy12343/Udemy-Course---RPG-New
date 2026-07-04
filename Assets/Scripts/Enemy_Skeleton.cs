using UnityEngine;

public class Enemy_Skeleton : Enemy
{
    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "idle"); // 创建待机状态对象.
        moveState = new Enemy_MoveState(this, stateMachine, "move"); // 创建移动状态对象.
        attackState = new Enemy_Attackstate(this, stateMachine, "attack"); // 创建攻击状态对象.
        battleState = new Enemy_BattleState(this, stateMachine, "battle"); // 创建战斗状态对象.
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState); // 切换到待机状态.
    }
}
