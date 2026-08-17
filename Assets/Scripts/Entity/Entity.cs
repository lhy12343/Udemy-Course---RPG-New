using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 实体基类，提供动画、物理、朝向翻转、碰撞检测、击退等核心功能
/// </summary>
public class Entity : MonoBehaviour
{
    public event Action OnFlipped;


    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public Entity_Stats stats { get; private set; }
    protected StateMachine stateMachine;

    // 朝向：true=右，false=左
    private bool facingRight = true;
    // 朝向符号：1=右，-1=左，供射线检测和位移计算使用
    public int facingDir { get; private set; } = 1;

    // 无敌标志：为 true 时免疫一切伤害（冲刺、反击等状态使用）
    public bool isInvincible { get; set; }

    [Header("Collision detection")]
    [SerializeField] protected LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private Transform groundCheck;          // 地面检测点（脚下）
    [SerializeField] private Transform primaryWallCheck;     // 墙体检测点（前方）
    [SerializeField] private Transform secondaryWallCheck;   // 第二墙体检测点，可选，用于墙角双重判定
    public bool groundDetected { get; private set; }
    public bool wallDetected { get; private set; }


    private bool isKnocked; // 击退锁：为 true 时 SetVelocity 不覆写速度，保证击退不被移动输入打断
    private Coroutine knockbackCo; // 击退协程引用，用于中断上一次击退
    private Coroutine slowDownCo; // 击退减速协程引用，用于中断上一次击退减速

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<Entity_Stats>();

        stateMachine = new StateMachine();
    }

    protected virtual void Start()
    {

    }

    protected virtual void Update()
    {
        HandleCollisionDetection();
        stateMachine.UpdateActiveState();
    }

    /// <summary>
    /// 接收击退，中断上一次击退协程后启动新的
    /// </summary>
    /// <param name="knockback">击退方向与力度</param>
    /// <param name="duration">击退持续时间</param>
    public void ReciveKnockback(Vector2 knockback, float duration)
    {
        if (knockbackCo != null)
            StopCoroutine(knockbackCo);

        knockbackCo = StartCoroutine(KnockbackCo(knockback, duration));
    }

    /// <summary>
    /// 中断当前击退协程并解锁速度，供眩晕等状态强制接管位移时使用
    /// </summary>
    public void StopKnockback()
    {
        if (knockbackCo != null)
            StopCoroutine(knockbackCo);
        isKnocked = false;
    }

    /// <summary>
    /// 击退协程：锁定速度 → 等待 duration → 清零速度并解锁
    /// </summary>
    private IEnumerator KnockbackCo(Vector2 knockback, float duration)
    {
        isKnocked = true;
        rb.linearVelocity = knockback;

        yield return new WaitForSeconds(duration);

        rb.linearVelocity = Vector2.zero;
        isKnocked = false;
    }

    /// <summary>
    /// 动画事件回调，转发到当前状态处理
    /// </summary>
    public void CurrentStateAnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    public virtual void EntityDeath()
    {

    }

    public virtual void SlowDownEntity(float duration, float slowMultiplier)
    {
        if (slowDownCo != null)
            StopCoroutine(slowDownCo);

        slowDownCo = StartCoroutine(SlowDownEntityCo(duration, slowMultiplier));
    }

    protected virtual IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        yield return null;
    }

    /// <summary>
    /// 强制解除减速（净化等效果使用）：停止减速协程并恢复被减速修改的属性
    /// </summary>
    public void StopSlowDown()
    {
        if (slowDownCo != null)
            StopCoroutine(slowDownCo);

        RestoreAfterSlowDown();
    }

    /// <summary>
    /// 子类覆盖：在减速被强制解除时恢复被减速修改的属性
    /// </summary>
    protected virtual void RestoreAfterSlowDown()
    {

    }



    /// <summary>
    /// 设置速度并自动翻转朝向。击退期间不生效
    /// </summary>
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked)
            return;

        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    /// <summary>
    /// 根据水平速度方向翻转角色
    /// </summary>
    public void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0.01f && facingRight == false)
            Flip();
        else if (xVelocity < -0.01f && facingRight == true)
            Flip();
    }

    /// <summary>
    /// 执行翻转：绕 Y 轴旋转 180°，同步更新朝向状态
    /// </summary>
    public void Flip()
    {
        facingRight = !facingRight;
        transform.Rotate(0f, 180f, 0f);
        facingDir *= -1;

        OnFlipped?.Invoke();
    }

    /// <summary>
    /// 每帧检测地面和墙体碰撞，结果存入 groundDetected / wallDetected
    /// </summary>
    private void HandleCollisionDetection()
    {
        groundDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);

        if (secondaryWallCheck != null)
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround)
                      && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);
        }
        else
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);
        }
    }

    /// <summary>
    /// 场景视图中绘制地面和墙体检测射线
    /// </summary>
    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + new Vector3(0, -groundCheckDistance));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));
        if (secondaryWallCheck != null)
            Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));
    }
}
