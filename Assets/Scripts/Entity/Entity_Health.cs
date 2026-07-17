using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 实体生命值组件，管理 HP、受伤、击退方向与死亡逻辑
/// </summary>
public class Entity_Health : MonoBehaviour,IDamgable
{
    private Slider helthBar;
    private Entity_VFX entityVFX;
    private Entity entity;
    private Entity_Stats stats;

    [SerializeField] protected float currentHP;
    [SerializeField] protected bool isDead;

    [Header("On Damage Knockback")]
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private Vector2 onDamageKnockback = new Vector2(1.5f, 2.5f);
    [Space]
    [Range(0, 1)]
    [SerializeField] private float heavyDamageThreshold = 0.3f; // 伤害值占最大血量的比例，超过该比例则判定为重击
    [SerializeField] private float heavyKnockbackDuration = 0.5f;
    [SerializeField] private Vector2 onHeavyDamageKnockback = new Vector2(7f, 7f);

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
        helthBar = GetComponentInChildren<Slider>();

        currentHP = stats.GetMaxHealth();
        UpdateHealthBar();
    }

    /// <summary>
    /// 受伤入口：计算击退方向 → 播放受击特效 → 施加击退 → 扣血
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="damageDealer">伤害来源的 Transform，用于计算击退方向</param>
    public virtual void TakeDamage(float damage, Transform damageDealer)
    {
        TakeDamage(damage, damageDealer, true);
    }

    public void TakeDamageWithoutKnockback(float damage, Transform damageDealer)
    {
        TakeDamage(damage, damageDealer, false);
    }

    private void TakeDamage(float damage, Transform damageDealer, bool applyKnockback)
    {
        if (isDead)
            return;

        entityVFX?.PlayOnDamageVfx();

        if (applyKnockback)
        {
            float duration = CalculateDuration(damage);
            Vector2 knockback = CalculateKnockback(damage, damageDealer);
            entity?.ReciveKnockback(knockback, duration);
        }

        ReduceHp(damage);
    }

    /// <summary>
    /// 扣血，HP 归零时触发死亡
    /// </summary>
    protected void ReduceHp(float damage)
    {
        currentHP -= damage;
        UpdateHealthBar();

        if (currentHP <= 0)
            Die();
    }

    /// <summary>
    /// 死亡标记
    /// </summary>
    private void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }

    private void UpdateHealthBar()
    {
        if (helthBar == null)
            return;
            
        helthBar.value = currentHP / stats.GetMaxHealth();
    } 

    /// <summary>
    /// 根据攻击者位置计算击退方向。受击者应远离攻击者
    /// </summary>
    /// <returns>带方向的击退向量</returns>
    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        // 受击者在攻击者左边 → 向左弹（-1）；在右边 → 向右弹（+1）
        int direction = transform.position.x < damageDealer.position.x ? -1 : 1;

        Vector2 knockback = IsHeavyDamage(damage) ? onHeavyDamageKnockback : onDamageKnockback;

        knockback.x *= direction;

        return knockback;
    }

    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    }

    private bool IsHeavyDamage(float damage) => damage / stats.GetMaxHealth() > heavyDamageThreshold;
}
