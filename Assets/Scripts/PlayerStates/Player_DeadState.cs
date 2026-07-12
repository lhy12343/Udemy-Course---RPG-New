using UnityEngine;

/// <summary>
/// 玩家死亡后的最终状态：播放死亡动画，并停止输入和物理交互。
/// </summary>
public class Player_DeadState : PlayerState
{
    public Player_DeadState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        // 基类会把 Animator 中名为 dead 的 Bool 参数设为 true，从而播放死亡动画。
        base.Enter();

        // 死亡后不再接收操作，也不再参与 Rigidbody2D 的移动、重力和碰撞模拟。
        input.Disable();
        rb.simulated = false;
    }
}
