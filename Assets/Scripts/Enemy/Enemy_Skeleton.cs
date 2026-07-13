using UnityEngine;

/// <summary>
/// 骷髅敌人，继承 Enemy，创建并初始化具体状态
/// </summary>
public class Enemy_Skeleton : Enemy, ICounterable
{


    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "idle");
        moveState = new Enemy_MoveState(this, stateMachine, "move");
        attackState = new Enemy_Attackstate(this, stateMachine, "attack");
        battleState = new Enemy_BattleState(this, stateMachine, "battle");
        deadState = new Enemy_DeadState(this, stateMachine, "idle");
        stunnedState = new Enemy_StunnedState(this, stateMachine, "stunned");
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.F))
            HandleCounter();
    }


    [ContextMenu("Stun Enemy")]
    public void HandleCounter()
    {
        if(canBeStunned == false)
            return;
            
        stateMachine.ChangeState(stunnedState);
    }
}
