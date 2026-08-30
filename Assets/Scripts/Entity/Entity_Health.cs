using System;
using UnityEngine;
using UnityEngine.UI;

/// 实体生命值组件，管理 HP、受伤、击退方向与死亡逻辑
public class Entity_Health : MonoBehaviour, IDamgable
{
    public event Action OnTakingDamage;

    private Slider helthBar;
    private Entity_VFX entityVFX;
    private Entity entity;
    private Entity_Stats entityStats;

    [SerializeField] protected float currentHealth;
    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1f;
    [SerializeField] private bool canRegenerateHealth = true;
    public float lastDamageTaken {get; private set; }
    public bool isDead { get; private set; }
    protected bool canTakeDamage = true;

    [Header("On Damage Knockback")]
    [SerializeField] private Vector2 knockbackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockbackPower = new Vector2(7, 7);
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float heavyKnockbackDuration = 0.5f;
    [Header("On Heavy Damage")]
    [SerializeField] private float heavyDamageThreshold = 0.3f; // 伤害值占最大血量的比例，超过该比例则判定为重击


    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<Entity_VFX>();
        entityStats = GetComponent<Entity_Stats>();
        helthBar = GetComponentInChildren<Slider>();

        SetupHealth();


    }

    private void SetupHealth()
    {
        if (entityStats == null)
            return;

        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar();
        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }


    /// 受伤入口：计算击退方向 → 播放受击特效 → 施加击退 → 扣血
    /// <param name="damage">伤害值</param>
    /// <param name="damageDealer">伤害来源的 Transform，用于计算击退方向</param>
    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        return TakeDamage(damage, elementalDamage, element, damageDealer, true);
    }

    public bool TakeDamageWithoutKnockback(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        return TakeDamage(damage, elementalDamage, element, damageDealer, false);
    }

    private bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer, bool applyKnockback)
    {
        if (isDead || canTakeDamage == false)
            return false;

        // 技能对象（如时间回响）没有 Entity 组件，entity 可能为 null，需空安全判断
        if (entity != null && entity.isInvincible)
            return false;

        if (AttackEvaded())
        {
            Debug.Log($"{gameObject.name} 闪避了攻击!");
            return false;
        }

        Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = attackerStats != null ? attackerStats.GetArmorReduction() : 0f; // 获取攻击者的护甲削减值

        float mitigation = entityStats != null ? entityStats.GetArmorMitigation(armorReduction) : 0f; // 计算护甲减免率
        float resistance = entityStats != null ? entityStats.GetElementalResistance(element) : 0f; // 计算元素抗性

        float physicalDamageTaken = damage * (1 - mitigation);

        float elementalDamageTaken = elementalDamage * (1 - resistance);

        if (applyKnockback)
            TakeKnockback(damageDealer, physicalDamageTaken);

        ReduceHp(physicalDamageTaken + elementalDamageTaken);

        lastDamageTaken = physicalDamageTaken + elementalDamageTaken;

        OnTakingDamage?.Invoke(); 
        return true;
    }

    public void SetCanTakeDamage(bool canTakeDamage) => this.canTakeDamage = canTakeDamage;

    private bool AttackEvaded()
    {
        if (entityStats == null)
            return false;
        else
            return UnityEngine.Random.Range(0, 100) < entityStats.GetEvasion();
    }

    private void RegenerateHealth()
    {
        if (canRegenerateHealth == false)
            return;

        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }


    public void IncreaseHealth(float healAmount)
    {
        if (isDead)
            return;

        float newHealth = currentHealth + healAmount;
        float maxHealth = entityStats.GetMaxHealth();

        currentHealth = Mathf.Min(newHealth, maxHealth);
        UpdateHealthBar();
    }

    /// 装备变化导致最大血量下降时，把当前血量压回上限（防止卸装备后血量超过上限）
    public void ClampHealthToMax()
    {
        if (entityStats == null)
            return;

        float maxHealth = entityStats.GetMaxHealth();
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            UpdateHealthBar();
        }
    }

    /// 扣血，HP 归零时触发死亡
    public void ReduceHp(float damage)
    {
        entityVFX?.PlayOnDamageVfx();
        currentHealth -= damage;
        UpdateHealthBar();

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die() // 死亡标记
    {
        isDead = true;
        entity?.EntityDeath(); // 技能对象可能没有 Entity 组件
    }

    public float GetHealthPercent() => currentHealth / entityStats.GetMaxHealth();

    public void SetHealthToPercent(float percent)
    {
        currentHealth = entityStats.GetMaxHealth() * Mathf.Clamp01(percent);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (helthBar == null)
            return;

        helthBar.value = currentHealth / entityStats.GetMaxHealth();
    }

    private void TakeKnockback(Transform damageDealer, float physicalDamageTaken)
    {
        Vector2 knockback = CalculateKnockback(physicalDamageTaken, damageDealer);
        float duration = CalculateDuration(physicalDamageTaken);

        entity?.ReciveKnockback(knockback, duration);
    }

    // 根据攻击者位置计算击退方向。受击者应远离攻击者
    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        // 受击者在攻击者左边 → 向左弹（-1）；在右边 → 向右弹（+1）
        int direction = transform.position.x < damageDealer.position.x ? -1 : 1;

        Vector2 knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;

        knockback.x *= direction;

        return knockback;
    }

    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    }

    private bool IsHeavyDamage(float damage)
    {
        if (entityStats == null)
            return false;
        else
            return damage / entityStats.GetMaxHealth() > heavyDamageThreshold;
    }
}
