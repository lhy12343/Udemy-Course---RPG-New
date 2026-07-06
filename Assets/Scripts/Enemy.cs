using UnityEngine;

public class Enemy : Entity
{
    public Enemy_IdleState idleState; // 定义一个公有的待机状态对象
    public Enemy_MoveState moveState; // 定义一个公有的移动状态对象
    public Enemy_Attackstate attackState; // 攻击状态
    public Enemy_BattleState battleState; // 战斗状态

    [Header("Battle details")]
    public float battleMoveSpeed = 3f; // 定义一个公有的浮点数变量来设置敌人在战斗状态下的移动速度，并在Unity编辑器中进行序列化以便调整
    public float attackDistance = 2f; // 定义一个公有的浮点数变量来设置敌人攻击的距离，并在Unity编辑器中进行序列化以便调整
    public float battleTimeDuration = 5f; // 战斗持续时间
    public float minRetreatDistance = 1f; // 定义一个公有的浮点数变量来设置敌人撤退的最小距离，并在Unity编辑器中进行序列化以便调整
    public Vector2 retreatVelocity; // 定义一个公有的Vector2变量来设置敌人撤退的速度，并在Unity编辑器中进行序列化以便调整

    [Header("Movement details")]
    public float idleTime = 2; // 待机时间
    public float moveSpeed = 1.4f; // 定义一个公有的浮点数变量来设置敌人的移动速度，并在Unity编辑器中进行序列化以便调整
    [Range(0, 2)]
    public float moveAnimSpeedMultiplier = 1; // 移动动画速度

    [Header("Player detection")]
    [SerializeField] private LayerMask whatIsPlayer; // 定义一个私有的LayerMask变量来设置敌人检测玩家的范围，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private Transform playerCheck; // 定义一个私有的Transform变量来设置敌人检测玩家的范围，并在Unity编辑器中进行序列化以便调整
    [SerializeField] private float playerCheckDistance = 10; // 定义一个私有的浮点数变量来设置敌人检测玩家的距离，并在Unity编辑器中进行序列化以便调整


    public RaycastHit2D PlayerDetected()
    {   
        // 返回一个从playerCheck位置向右的射线检测结果，长度为playerCheckDistance，检测的层为whatIsPlayer和whatIsGround
        RaycastHit2D hit =
         Physics2D.Raycast(playerCheck.position, Vector2.right * facingDir, playerCheckDistance, whatIsPlayer | whatIsGround);
        
        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player")) // 如果没有检测到碰撞体或者检测到的碰撞体不是玩家
            return default; // 返回一个默认的RaycastHit2D对象

        return hit; // 返回检测到的碰撞体信息
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow; // 设置Gizmos的颜色为黄色
        // 绘制一条从playerCheck位置向右的线，长度为playerCheckDistance
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (playerCheckDistance * facingDir), playerCheck.position.y)); 
        
        Gizmos.color = Color.blue; // 设置Gizmos的颜色为蓝色
        // 绘制一条从playerCheck位置向右的线，长度为attackDistance
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (attackDistance * facingDir), playerCheck.position.y)); 
        
        Gizmos.color  = Color.green; // 设置Gizmos的颜色为绿色
        Gizmos.DrawLine(playerCheck.position, new Vector3(playerCheck.position.x + (minRetreatDistance * facingDir), playerCheck.position.y));
    }
}
