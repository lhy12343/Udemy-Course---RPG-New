using UnityEngine;

/// <summary>
/// 实体战斗组件，负责攻击范围检测和目标伤害施加
/// </summary>
[RequireComponent(typeof(Entity_VFX))]
[RequireComponent(typeof(Entity_Stats))]
public class Entity_Combat : MonoBehaviour
{

    private Entity_VFX vfx;
    private Entity_Stats stats;

    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1f;
    [SerializeField] private LayerMask whatIsTarget;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
    }

    public void PerformAttack()
    {
        TryPerformAttack();
    }

    public bool TryPerformAttack()
    {
        bool hitTarget = false;

        foreach (var target in GetDetectedColliders())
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

        if (stats == null)
            return false;

        float damage = stats.GetPhysicalDamage(out bool isCrit);
        bool targetGotHit;

        if (applyKnockback || damgable is not Entity_Health health)
            targetGotHit = damgable.TakeDamage(damage, transform);
        else
            targetGotHit = health.TakeDamageWithoutKnockback(damage, transform);

        if (targetGotHit)
            vfx?.CreateOnHitVFX(target.transform, isCrit);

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
