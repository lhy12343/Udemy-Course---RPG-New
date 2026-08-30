using System;
using UnityEngine;

/// 实体战斗组件，负责攻击范围检测和目标伤害施加
[RequireComponent(typeof(Entity_VFX))]
[RequireComponent(typeof(Entity_Stats))]
public class Entity_Combat : MonoBehaviour
{
    public event Action<float> OnDoingPhysicalDamage;

    private Entity_VFX vfx;
    private Entity_Stats stats;

    public DamageScaleData basicAttackScale = new DamageScaleData { elemental = 0.6f }; // 与旧版硬编码 0.6 保持一致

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

        AttackData attackData = stats.GetAttackData(basicAttackScale);
        Entity_StatusHandler statusHandler = target.GetComponent<Entity_StatusHandler>();

        float physicalDamage = attackData.phyiscalDamage;
        float elementalDamage = attackData.elementalDamage;
        ElementType element = attackData.element;

        bool targetGotHit;

        if (applyKnockback || damegable is not Entity_Health health)
            targetGotHit = damegable.TakeDamage(physicalDamage, elementalDamage, element, transform);
        else
            targetGotHit = health.TakeDamageWithoutKnockback(physicalDamage, elementalDamage, element, transform);

        if (targetGotHit)
        {
            // 命中才施加状态效果与受击特效
            if (element != ElementType.None)
                statusHandler?.ApplyStatusEffect(element, attackData.effectData);

            OnDoingPhysicalDamage?.Invoke(physicalDamage);
            vfx?.CreateOnHitVFX(target.transform, attackData.isCrit, element);
        }

        return targetGotHit;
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
