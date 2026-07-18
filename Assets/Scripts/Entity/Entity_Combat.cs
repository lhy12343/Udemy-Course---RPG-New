using UnityEngine;

/// <summary>
/// 实体战斗组件，负责攻击范围检测和目标伤害施加
/// </summary>
[RequireComponent(typeof(Entity_VFX))]
public class Entity_Combat : MonoBehaviour
{

    private Entity_VFX vfx;
    public float damage = 10f;

    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1f;
    [SerializeField] private LayerMask whatIsTarget;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
    }

    public void PerformAttack()
    {
        TryPerformAttack();
    }

    public bool TryPerformAttack()
    {
        bool hitTarget = false;

        foreach(var target in GetDetectedColliders())
        {
            if (TryDamageTarget(target))
                hitTarget = true;
        }

        return hitTarget;
    }

    protected bool TryDamageTarget(Collider2D target, bool applyKnockback = true)
    {
        IDamgable damgable = target.GetComponent<IDamgable>();

        if (damgable == null)
            return false;

        bool targetGotHit;

        if (applyKnockback || damgable is not Entity_Health health)
            targetGotHit = damgable.TakeDamage(damage, transform);
        else
            targetGotHit = health.TakeDamageWithoutKnockback(damage, transform);

        if (targetGotHit)
            vfx?.CreateOnHitVFX(target.transform);
            
        return true;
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
