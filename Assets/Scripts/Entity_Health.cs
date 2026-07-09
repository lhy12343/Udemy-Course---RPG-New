using System;
using UnityEngine;

/// <summary>
/// 实体生命值组件，管理 HP、受伤和死亡逻辑
/// </summary>
public class Entity_Health : MonoBehaviour
{
    private Entity_VFX entityVFX;

    [SerializeField] protected float maxHP = 100f;
    [SerializeField] protected bool isDead;

    protected virtual void Awake()
    {
        entityVFX = GetComponent<Entity_VFX>();
    }

    public virtual void TakeDamage(float damage, Transform damageDealer)
    {
        if(isDead)
          return;

        entityVFX?.PlayOnDamageVfx();
        ReduceHp(damage);
    }

    protected void ReduceHp(float damage)
    {
        maxHP -= damage;

        if (maxHP <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
    }
}
