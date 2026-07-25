using System;
using UnityEngine;


[Serializable]
public class Stat_OffenseGroup
{
    public Stat attackSpeed;

    // 物理伤害
    public Stat damage;
    public Stat critPower;
    public Stat critChance;
    public Stat armorReduction;

    // 元素伤害
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;
    
}
