using UnityEngine;

public class Enemy_Attackstate : EnemyState
{
    public Enemy_Attackstate(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }


    public override void Update()
    {
        base.Update();

        if(triggerCalled) // 如果触发器被调用
        {
            stateMachine.ChangeState(enemy.battleState); // 切换到敌人的战斗状态
        }
    }
}
