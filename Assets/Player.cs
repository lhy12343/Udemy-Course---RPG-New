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



    [Header("Movement details")]
    public float moveSpeed; // 定义一个公共的移动速度变量
    public float jumpForce = 5; // 定义一个公共的跳跃力量变量,并赋予默认值5
    private bool facingRight = true; // 定义一个私有的布尔变量来跟踪角色是否面向右侧
    public Vector2 moveInput { get; private set; } // 定义一个私有的移动输入向量
    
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
        stateMachine.UpdateActiveState(); // 每帧更新状态机
    }

    public void SetVelocity(float xVelocity, float yVelocity) // 定义一个公共方法来设置刚体的线性速度，接受两个浮点数参数x和y
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity); // 将刚体的线性速度设置为一个新的二维向量，使用传入的x和y参数
        HandleFlip(xVelocity); // 调用处理翻转的方法，传入水平速度作为参数
    }

    private void HandleFlip(float xVelocity) // 定义一个私有方法来处理角色的翻转
    {
        if (xVelocity > 0 && facingRight == false) // 如果角色正在向右移动但当前没有面向右侧
        {
            Flip(); 
        }
        else if (xVelocity < 0 && facingRight == true) // 如果角色正在向左移动但当前面向右侧
        {
            Flip(); 
        }
    }

    public void Flip() // 翻转角色的方法
    {
        facingRight = !facingRight; // 翻转角色的朝向
        transform.Rotate(0f, 180f, 0f); // 旋转角色180度
    }
}
