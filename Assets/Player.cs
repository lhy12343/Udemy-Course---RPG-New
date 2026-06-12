using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator anim { get; private set; } // 定义一个私有可读的动画组件变量，可以在Unity编辑器中赋值

    private PlayerlnputSet input; // 定义一个私有的输入对象
    private StateMachine stateMachine; // 定义一个私有的状态机对象
    public Player_IdleState idleState { get; private set; } // 定义一个私有的待机状态对象
    public Player_MoveState moveState { get; private set; } // 定义一个私有的移动状态对象
    public Vector2 moveInput { get; private set; } // 定义一个私有的移动输入向量

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>(); // 在Awake方法中获取动画组件

        stateMachine = new StateMachine(); // 初始化状态机对象
        input = new PlayerlnputSet(); // 初始化输入对象
        
        idleState = new Player_IdleState(this, stateMachine, "idle"); // 初始化待机状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给待机状态的构造函数
        moveState = new Player_MoveState(this, stateMachine, "move"); // 初始化移动状态对象,并将当前玩家、状态机对象和状态名称作为参数传递给移动状态的构造函数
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
}
