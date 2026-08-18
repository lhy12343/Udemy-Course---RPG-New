using UnityEngine;

public enum SkillUpgradeType
{
    None,               // 无升级（技能未解锁）

    // ==================== 冲刺技能树 ====================
    Dash,                       // 基础冲刺
    Dash_CloneOnStart,          // 冲刺开始时生成残影分身
    Dash_CloneOnStartAndArrival,// 冲刺开始与结束时都生成残影分身
    Dash_ShardOnStart,          // 冲刺开始时生成碎片
    Dash_ShardOnStartAndArrival,// 冲刺开始与结束时都生成碎片

    // ==================== 碎片技能树 ====================
    Shard,                  // 基础碎片（原地放置，定时爆炸）
    Shard_MoveToEnemy,      // 追踪碎片（自动飞向最近敌人）
    Shard_Multicast,        // 多发碎片（充能连发，独立充能冷却）
    Shard_Teleport,         // 传送碎片（二次按键与碎片交换位置）
    Shard_TeleportHpRewind,  // 传送碎片·生命回溯（传送时将生命值恢复到创建碎片时的状态）

    // ==================== 投剑技能树 ====================
    SwordThrow,            // 基础投剑（抛出剑攻击敌人后返回）
    SwordThrow_Spin,       // 旋转投剑（飞行时持续旋转，扩大命中范围）
    SwordThrow_Pierce,     // 穿透投剑（命中敌人后不反弹，继续向前穿透）
    SwordThrow_Bounce,     // 弹射投剑（命中敌人后向附近敌人弹射）

    // ==================== 时间回响技能树 ====================
    TimeEcho,                       // 基础时间回响（在原地生成一个回响体）
    TimeEcho_SingleAttack,          // 单体攻击（回响体对单个敌人发动攻击）
    TimeEcho_MultiAttack,           // 群体攻击（回响体对周围多个敌人发动攻击）
    TimeEcho_ChanceToDuplicate,      // 概率倍增（有几率生成多个回响体）
    TimeEcho_HealWisp,              // 治疗之灵（回响体附带治疗效果）
    TimeEcho_CleanseWisp,           // 净化之灵（回响体附带净化负面状态的效果）
    TimeEcho_CooldownWisp,           // 冷却之灵（回响体附带技能冷却缩减的效果）

    // ================== 领域展开技能树 ==================
    Domain_SlowingDown, // 创建一个区域，使敌人减速90-100%。你可以自由移动并战斗。
    Domain_EchoSpam, // 你不能再移动，但你可以用时间回声技能对敌人进行连续攻击
    Domain_ShardSpam //你不能再移动，但你可以用时间碎片技能连续攻击敌人。

}
