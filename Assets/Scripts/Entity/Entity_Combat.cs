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

    public DamageScaleData basicAttackScale = new DamageScaleData();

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
        IDamgable damegable = target.GetComponent<IDamgable>();

        if (damegable == null)
            return false;

        if (stats == null)
            return false;

        ElementalEffectData effectData = new ElementalEffectData(stats, basicAttackScale);

        float elementalDamage = stats.GetElementalDamage(out ElementType element, 0.6f);
        float damage = stats.GetPhysicalDamage(out bool isCrit);
        bool targetGotHit;

        if (applyKnockback || damegable is not Entity_Health health)
            targetGotHit = damegable.TakeDamage(damage, elementalDamage, element, transform);
        else
            targetGotHit = health.TakeDamageWithoutKnockback(damage, elementalDamage, element, transform);

        if (element != ElementType.None)
        target.GetComponent<Entity_StatusHandler>()?.ApplyStatusEffect(element, effectData);

        if (targetGotHit)
        {
            vfx.UpdateOnHitColor(element);
            vfx?.CreateOnHitVFX(target.transform, isCrit);
        }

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
