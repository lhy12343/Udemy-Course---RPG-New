using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    [Header("Target detection")]
    [SerializeField] private Transform targetCheck; // 目标检测点
    [SerializeField] private float targetCheckRadius = 1f; // 目标检测半径
    [SerializeField] private LayerMask whatIsTarget; // 目标层级

    public void PerformAttack() // 攻击
    {
        foreach(var target in GetDetectedColliders()) // 遍历检测到的目标
        {
            Debug.Log("Attacking " + target.name); // 输出攻击目标的名称
        }
    }

    private Collider2D[] GetDetectedColliders() // 获取检测到的目标
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget); // 获取检测到的目标碰撞体数组
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius); // 绘制目标检测范围的线框球体
    }

}
