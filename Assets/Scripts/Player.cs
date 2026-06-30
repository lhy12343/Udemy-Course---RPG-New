using System.Collections;
using UnityEngine;

public class Player : Entity
{
    public PlayerInputSet input { get; private set; } // 定义一个私有可读的输入对象变量，可以在Unity编辑器中赋值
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
    public Vector2[] attackVelocity; // 添加一个基础攻击速度向量变量
    public Vector2 jumpAttackVelocity; // 添加一个跳跃攻击速度向量变量
    public float attackVelocityDuration = 0.1f; // 添加一个基础攻击速度持续时间变量
    public float comboResetTime = 1; // 添加一个基础攻击重置时间变量
    private Coroutine queuedAttackCo; // 定义一个私有的可选的Coroutine变量，用于存储基础攻击状态的Coroutine


    [Header("Movement details")]
    public float moveSpeed; // 定义一个公共的移动速度变量
    public float jumpForce = 5; // 定义一个公共的跳跃力量变量,并赋予默认值5
    public Vector2 wallJumpForce; // 定义一个公共的墙壁跳跃力量向量变量
    [Range(0, 1)]
    public float inAirMoveMultiplier = 0.7f; // 定义一个公共的空中移动速度乘数变量,并赋予默认值0.7
    [Range(0, 1)]
    public float wallSlideSlowMultiplier = 0.5f; // 定义一个公共的墙壁滑行速度乘数变量,并赋予默认值0.5
    [Space]
    public float dashDuration = 0.25f; // 冲刺持续时间
    public float dashSpeed = 20f; // 冲刺速度

    public Vector2 moveInput { get; private set; } // 定义一个私有的移动输入向量

    protected override void Awake()
    {
        base.Awake();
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
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState); // 初始化状态机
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

}