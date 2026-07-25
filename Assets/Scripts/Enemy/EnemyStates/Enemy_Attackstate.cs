using UnityEngine;

/// <summary>
/// 敌人攻击状态，等待动画触发后返回战斗状态
/// </summary>
public class Enemy_Attackstate : EnemyState
{
    public Enemy_Attackstate(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        SyncAttackSpeed();
    }


    public override void Update()
    {
        base.Update();

        if(triggerCalled)
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}
