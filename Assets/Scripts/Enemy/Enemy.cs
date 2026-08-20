using System.Collections;
using UnityEngine;

/// 敌人基类，定义战斗参数、玩家检测和巡逻逻辑
public class Enemy : Entity
{
    public Enemy_Health health { get; private set; }
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
    public Enemy_Attackstate attackState;
    public Enemy_BattleState battleState;
    public Enemy_DeadState deadState;
    public Enemy_StunnedState stunnedState; // 受击后的短暂失控状态

    [Header("Battle details")]
    public float battleMoveSpeed = 3f;
    public float attackDistance = 2f;
    public float battleTimeDuration = 5f;
    public float minRetreatDistance = 1f;
    public Vector2 retreatVelocity;

    [Header("Stunned state details")]
    public float stunnedDuration = 1f; // 敌人被击退后无法行动的时间
    public Vector2 stunnedVelocity = new Vector2(7, 7); // 受击时的水平击退与向上弹起速度
    [SerializeField] protected bool canBeStunned; // 敌人是否可以被击退

    [Header("Movement details")]
    public float idleTime = 2;
    public float moveSpeed = 1.4f;
    [Range(0, 2)]
    public float moveAnimSpeedMultiplier = 1;

    [Header("Player detection")]
    [SerializeField] private LayerMask whatIsPlayer;
    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 10;
    public Transform player { get; private set; }
    public float activeSlowMultiplier { get; private set; } = 1;
    private float originalAnimSpeed = 1f; // 减速前的动画速度，减速结束后恢复，避免累乘

    public float GetMoveSpeed() => moveSpeed * activeSlowMultiplier;
    public float GetBattleMoveSpeed() => battleMoveSpeed * activeSlowMultiplier;
    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<Enemy_Health>();
        if (anim != null)
            originalAnimSpeed = anim.speed;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // 渲染插值，减少低速移动时的抖动
    }

    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        activeSlowMultiplier = 1 - slowMultiplier;
        anim.speed = originalAnimSpeed * activeSlowMultiplier; // 赋值而非累乘，避免连续减速时动画速度无限缩小

        yield return new WaitForSeconds(duration);
        StopSlowDown();
    }

    public override void StopSlowDown()
    {
        activeSlowMultiplier = 1;
        anim.speed = originalAnimSpeed;
        base.StopSlowDown();
    }


    public void EnableCounterWindow(bool enable) => canBeStunned = enable; // 敌人是否可以被击退

    public override void EntityDeath()
    {
        base.EntityDeath();

        stateMachine.ChangeState(deadState);
    }

    /// 由 Player.OnPlayerDeath 事件调用，让敌人退出当前战斗状态并回到待机。
    /// ChangeState 会自动执行当前状态的 Exit 和 idleState 的 Enter。
    private void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
    }


    public void TryEnterBattleState(Transform player)
    {
        if (stateMachine.currentState == battleState || stateMachine.currentState == attackState)
            return;

        this.player = player;
        stateMachine.ChangeState(battleState);
    }


    public Transform GetPlayerReference()
    {
        if (player == null) // 如果玩家引用为空，尝试重新检测玩家
            player = PlayerDetected().transform;

        return player;
    }

    public RaycastHit2D PlayerDetected()
    {
        RaycastHit2D hit =
         Physics2D.Raycast(playerCheck.position, Vector2.right * facingDir, playerCheckDistance, whatIsPlayer | whatIsGround);

        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player"))
            return default;

        return hit;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (playerCheckDistance * facingDir), playerCheck.position.y));

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (attackDistance * facingDir), playerCheck.position.y));

        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (minRetreatDistance * facingDir), playerCheck.position.y));
    }

    private void OnEnable()
    {
        // Unity 在组件启用时自动调用：开始监听玩家死亡通知。
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        // Unity 在组件禁用或销毁时自动调用：解除监听，避免失效对象仍被事件调用。
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }
}
