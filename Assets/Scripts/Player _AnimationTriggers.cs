using UnityEngine;

public class Player_AnimationTriggers : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>(); // 获取当前玩家对象
    }

    private void CurrentStateTrigger() // 当前状态触发器
    {
        player.CallAnimationTrigger(); // 调用动画触发器
    }
}
