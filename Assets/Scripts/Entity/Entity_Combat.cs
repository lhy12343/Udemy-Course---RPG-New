using UnityEngine;

/// <summary>
/// 实体战斗组件，负责攻击范围检测和目标伤害施加
/// </summary>
public class Entity_Combat : MonoBehaviour
{

    public float damage = 10f;

    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1f;
    [SerializeField] private LayerMask whatIsTarget;

    public void PerformAttack()
    {
        TryPerformAttack();
    }

    public bool TryPerformAttack()
    {
        bool hitTarget = false;

        foreach(var target in GetDetectedColliders())
        {
            IDamgable damgable = target.GetComponent<IDamgable>();

            if (damgable == null)
                continue;

            damgable.TakeDamage(damage, transform);
            hitTarget = true;
        }

        return hitTarget;
    }

    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }

}
