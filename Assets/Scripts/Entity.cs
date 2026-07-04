using UnityEngine;

public class Entity : MonoBehaviour
{
    public Animator anim { get; private set; } // 定义一个私有可读的动画组件变量，可以在Unity编辑器中赋值
    public Rigidbody2D rb { get; private set; } // 定义一个私有可读的刚体组件变量，可以在Unity编辑器中赋值
    protected StateMachine stateMachine; // 定义一个私有的状态机对象


    private bool facingRight = true; // 定义一个私有的布尔变量来跟踪角色是否面向右侧
    public int facingDir { get; private set; } = 1; // 角色朝向：1表示面向右侧，-1表示面向左侧


    [Header("Collision detection")]
    [SerializeField] protected LayerMask whatIsGround; // 定义一个私有的LayerMask变量来指定哪些层被视为地面，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private float groundCheckDistance; // 定义一个私有的浮点数变量来设置地面检测的距离，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private float wallCheckDistance; // 定义一个私有的浮点数变量来设置墙壁检测的距离，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private Transform groundCheck; // 添加一个Transform变量来指定地面检测的位置
    [SerializeField] private Transform primaryWallCheck; // 添加一个Transform变量来指定墙壁检测的起始位置
    [SerializeField] private Transform secondaryWallCheck; // 添加一个Transform变量来指定墙壁检测的结束位置
    public bool groundDetected { get; private set; } // 定义一个私有的布尔变量来跟踪角色是否与地面相接触
    public bool wallDetected { get; private set; } // 定义一个私有的布尔变量来跟踪角色是否与墙壁相接触

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>(); // 在Awake方法中获取动画组件
        rb = GetComponent<Rigidbody2D>(); // 在Awake方法中获取刚体组件

        stateMachine = new StateMachine(); // 初始化状态机对象
    }

    protected virtual void Start()
    {

    }

    private void Update()
    {
        HandleCollisionDetection(); // 每帧调用碰撞检测方法
        stateMachine.UpdateActiveState(); // 每帧更新状态机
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
        groundDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround); // 使用射线检测来检查角色是否接触地面，将结果存储在groundDetected变量中

        if (secondaryWallCheck != null) // 如果secondaryWallCheck不为空
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround) // 使用射线检测来检查角色是否接触墙，将结果存储在primaryWallCheck变量中
                      && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround); // 使用射线检测来检查角色是否接触墙，将结果存储在secondaryWallCheck变量中
        }
        else // 如果secondaryWallCheck为空
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround); // 使用射线检测来检查角色是否接触墙，将结果存储在primaryWallCheck变量中
        }
    }

    protected virtual void OnDrawGizmos() // 定义一个公共方法来在Unity编辑器中绘制Gizmos
    {
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + new Vector3(0, -groundCheckDistance)); // 绘制一条从角色位置向下的线，长度为groundCheckDistance
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0)); // 绘制一条从角色位置向右的线，长度为wallCheckDistance
        if (secondaryWallCheck != null) // 如果secondaryWallCheck不为空
            Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0)); // 绘制一条从角色位置向右的线，长度为wallCheckDistance
    }
}
