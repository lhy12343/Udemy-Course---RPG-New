using UnityEngine;

public class Entity_AnimationTriggers : MonoBehaviour
{
    private Entity entity; // 当前实体对象

    private void Awake()
    {
        entity = GetComponentInParent<Entity>(); // 获取当前实体对象
    }

    private void CurrentStateTrigger() // 当前状态触发器
    {
        entity.CurrentStateAnimationTrigger(); // 调用动画触发器
    }
}
