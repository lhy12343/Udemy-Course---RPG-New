using UnityEngine;

public class Player : MonoBehaviour
{
    private StateMachine stateMachine; // 定义一个私有的状态机对象
    private EntityState idleState; // 定义一个待机状态对象,命名为idleState

    private void Awake()
    {
        stateMachine = new StateMachine(); // 初始化状态机对象
        idleState = new EntityState(stateMachine, "Idle State"); // 初始化待机状态对象,并将状态机对象和状态名称作为参数传递给待机状态的构造函数
    }

    private void Start()
    {
        stateMachine.Initialize(idleState); // 初始化状态机
    }

    private void Update()
    {
        stateMachine.currentState.Update(); // 每帧更新状态机
    }
}
