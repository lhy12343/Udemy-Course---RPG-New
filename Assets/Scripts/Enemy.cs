using UnityEngine;

public class Enemy : Entity
{
    public Enemy_IdleState idleState; // 定义一个公有的待机状态对象
    public Enemy_MoveState moveState; // 定义一个公有的移动状态对象
    public Enemy_Attackstate attackState; // 攻击状态

    [Header("Movement details")]
    public float moveSpeed = 1.4f; // 定义一个公有的浮点数变量来设置敌人的移动速度，并在Unity编辑器中进行序列化以便调整
    public float idleTime = 2; // 待机时间
    [Range(0, 2)]
    public float moveAnimSpeedMultipller = 1; // 移动动画速度
}
