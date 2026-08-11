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

}
