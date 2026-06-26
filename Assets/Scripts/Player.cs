using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim { get; private set; } // 定义一个私有可读的动画组件变量，可以在Unity编辑器中赋值
    public Rigidbody2D rb { get; private set; } // 定义一个私有可读的刚体组件变量，可以在Unity编辑器中赋值

    public PlayerInputSet input { get ; private set; } // 定义一个私有可读的输入对象变量，可以在Unity编辑器中赋值

    private StateMachine stateMachine; // 定义一个私有的状态机对象


    public Player_IdleState idleState { get; private set; } // 定义一个私有的待机状态对象
    public Player_MoveState moveState { get; private set; } // 定义一个私有的移动状态对象
    public Player_JumpState jumpState { get; private set; } // 定义一个私有的跳跃状态对象
    public Player_FallState fallState { get; private set; } // 定义一个私有的下落状态对象
    public Player_WallSlideState wallSlideState { get; private set; } // 定义一个私有的墙壁滑行状态对象
    public Player_WallJumpState wallJumpState { get; private set; } // 定义一个私有的墙壁跳跃状态对象
    public Player_DashState dashState { get; private set; } // 定义一个私有的冲刺状态对象
    public Player_BasicAttackState basicAttackState { get; private set; } // 添加一个基础攻击状态
    public Player_JumpAttackState jumpAttackState { get; private set; } // 添加一个跳跃攻击状态

    [Header("Attack detatils")]
    public Vector2[ ] attackVelocity; // 添加一个基础攻击速度向量变量
    public Vector2 jumpAttackVelocity; // 添加一个跳跃攻击速度向量变量
    public float attackVelocityDuration = 0.1f; // 添加一个基础攻击速度持续时间变量
    public float comboResetTime = 1; // 添加一个基础攻击重置时间变量
    private Coroutine queuedAttackCo; // 定义一个私有的可选的Coroutine变量，用于存储基础攻击状态的Coroutine


    [Header("Movement details")]
    public float moveSpeed; // 定义一个公共的移动速度变量
    public float jumpForce = 5; // 定义一个公共的跳跃力量变量,并赋予默认值5
    public Vector2 wallJumpForce; // 定义一个公共的墙壁跳跃力量向量变量

    [Range(0,1)]
    public float inAirMoveMultiplier = 0.7f; // 定义一个公共的空中移动速度乘数变量,并赋予默认值0.7
    [Range(0,1)]
    public float wallSlideSlowMultiplier = 0.5f; // 定义一个公共的墙壁滑行速度乘数变量,并赋予默认值0.5
    [Space]
    public float dashDuration = 0.25f; // 冲刺持续时间
    public float dashSpeed = 20f; // 冲刺速度



    private bool facingRight = true; // 定义一个私有的布尔变量来跟踪角色是否面向右侧
    public int facingDir { get; private set; } = 1; // 角色朝向：1表示面向右侧，-1表示面向左侧
    public Vector2 moveInput { get; private set; } // 定义一个私有的移动输入向量

    [Header("Collision detection")]
    [SerializeField] private float groundCheckDistance; // 定义一个私有的浮点数变量来设置地面检测的距离，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private float wallCheckDistance; // 定义一个私有的浮点数变量来设置墙壁检测的距离，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private LayerMask whatIsGround; // 定义一个私有的LayerMask变量来指定哪些层被视为地面，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private Transform primaryWallCheck; // 添加一个Transform变量来指定墙壁检测的起始位置
    [SerializeField] private Transform secondaryWallCheck; // 添加一个Transform变量来指定墙壁检测的结束位置
    public bool groundDetected { get; private set; } // 定义一个私有的布尔变量来跟踪角色是否与地面相接触
    public bool wallDetected { get; private set; } // 定义一个私有的布尔变量来跟踪角色是否与墙壁相接触
    
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>(); // 在Awake方法中获取动画组件
        rb = GetComponent<Rigidbody2D>(); // 在Awake方法中获取刚体组件

        stateMachine = new StateMachine(); // 初始化状态机对象
        input = new PlayerInputSet(); // 初始化输入对象
        
        idleState = new Player_IdleState(this, stateMachine, "idle"); // 初始化待机状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给待机状态的构造函数
        moveState = new Player_MoveState(this, stateMachine, "move"); // 初始化移动状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给移动状态的构造函数
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall"); // 初始化跳跃状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给跳跃状态的构造函数
        fallState = new Player_FallState(this, stateMachine, "jumpFall"); // 初始化下落状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给下落状态的构造函数
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide"); // 初始化墙壁滑行状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给墙壁滑行状态的构造函数
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall"); // 初始化墙壁跳跃状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给墙壁跳跃状态的构造函数
        dashState = new Player_DashState(this, stateMachine, "dash"); // 初始化冲刺状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给冲刺状态的构造函数
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack"); // 添加一个基础攻击状态
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack"); // 添加一个跳跃攻击状态
    }

    private void OnEnable()
    {
        input.Enable(); // 启用输入系统
        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>(); // 当移动输入被执行时，将移动输入向量设置为输入值
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero; // 当移动输入取消时，将移动输入向量重置为零
    }

    private void OnDisable()
    {
        input.Disable(); // 禁用输入系统
    }

    private void Start()
    {
        stateMachine.Initialize(idleState); // 初始化状态机
    }

    private void Update()
    {
        HandleCollisionDetection(); // 每帧调用碰撞检测方法
        stateMachine.UpdateActiveState(); // 每帧更新状态机
    }

    public void EnterAttackStateWithDelay() // 添加一个公共方法，用于在指定延迟后进入基础攻击状态
    {
        if (queuedAttackCo != null) // 检查是否存在正在执行的基础攻击状态的Coroutine
        {
            StopCoroutine(queuedAttackCo); // 如果存在，则停止该Coroutine
        }
        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo()); // 启动一个新的基础攻击状态的Coroutine
    }

    private IEnumerator EnterAttackStateWithDelayCo() // 添加一个IEnumerator方法
    {
        yield return new WaitForEndOfFrame(); // 等待一帧
        stateMachine.ChangeState(basicAttackState); // 添加一个基础攻击状态
    }

    public void CallAnimationTrigger() // 添加一个公共方法来调用动画触发器
    {
        stateMachine.currentState.CallAnimationTrigger(); // 调用当前状态的动画触发器
    }

    public void SetVelocity(float xVelocity, float yVelocity) // 定义一个公共方法来设置刚体的线性速度，接受两个浮点数参数x和y
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity); // 将刚体的线性速度设置为一个新的二维向量，使用传入的x和y参数
        HandleFlip(xVelocity); // 调用处理翻转的方法，传入水平速度作为参数
    }

    private void HandleFlip(float xVelocity) // 定义一个私有方法来处理角色的翻转
    {
        if (xVelocity > 0.01f && facingRight == false) // 如果角色正在向右移动但当前没有面向右侧
        {
            Flip();
        }
        else if (xVelocity < -0.01f && facingRight == true) // 如果角色正在向左移动但当前面向右侧
        {
            Flip();
        }
    }

    public void Flip() // 翻转角色的方法
    {
        facingRight = !facingRight; // 翻转角色的朝向
        transform.Rotate(0f, 180f, 0f); // 旋转角色180度
        facingDir *= -1; // 翻转角色的辅助线的方向
    } 

    private void HandleCollisionDetection() // 检测碰撞的方法
    {
        groundDetected = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround); // 使用射线检测来检查角色是否接触地面，将结果存储在groundDetected变量中
        wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround) // 使用射线检测来检查角色是否接触墙，将结果存储在primaryWallCheck变量中
                  && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround); // 使用射线检测来检查角色是否接触墙，将结果存储在secondaryWallCheck变量中

    }

    public void OnDrawGizmos() // 定义一个公共方法来在Unity编辑器中绘制Gizmos
    {
        Gizmos.DrawLine(transform.position,transform.position + new Vector3(0,-groundCheckDistance)); // 绘制一条从角色位置向下的线，长度为groundCheckDistance
        Gizmos.DrawLine(primaryWallCheck.position,primaryWallCheck.position + new Vector3(wallCheckDistance * facingDir,0)); // 绘制一条从角色位置向右的线，长度为wallCheckDistance
        Gizmos.DrawLine (secondaryWallCheck.position,secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDir,0)); // 绘制一条从角色位置向右的线，长度为wallCheckDistance
    }
}