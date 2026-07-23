using UnityEngine;

public class Enemy_DeadState : EnemyState
{
    private Collider2D col; // 碰撞体引用，用于禁用碰撞检测
    public Enemy_DeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        col = enemy.GetComponent<Collider2D>();
    }

    public override void Enter()
    {
        anim.enabled = false; // 禁用动画组件，防止播放其他动画
        col.enabled = false; // 禁用碰撞体，防止与其他物体发生碰撞

        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15); // 施加向上的力，模拟死亡时的弹跳效果

        stateMachine.SwitchOffStateMachine(); // 禁用状态机，防止状态切换

        GameObject.Destroy(enemy.gameObject, 3f); // 3秒后销毁，给足时间飞出屏幕
    }
}
