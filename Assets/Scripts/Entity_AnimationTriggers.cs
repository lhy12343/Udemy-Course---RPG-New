using UnityEngine;

public class Entity_AnimationTriggers : MonoBehaviour
{
    private Entity entity; // 当前实体对象
    private Entity_Combat entityCombat; // 当前实体的战斗组件

    private void Awake()
    {
        entity = GetComponentInParent<Entity>(); // 获取当前实体对象
        entityCombat = GetComponentInParent<Entity_Combat>(); // 获取当前实体的战斗组件
    }

    private void CurrentStateTrigger() // 当前状态触发器
    {
        entity.CurrentStateAnimationTrigger(); // 调用动画触发器
    }

    private void AttackTrigger() // 攻击触发器
    {
        entityCombat.PerformAttack(); // 调用攻击方法
    }
}
