using UnityEngine;

public class ItemEffect_DataSO : ScriptableObject
{
    [TextArea]
    public string effectDescription;
    protected Player player;

    // 运行时订阅计数：效果SO是共享资产，多件物品可引用同一个SO。
    // 每次装备 +1、卸下 -1，归零时才清空 player——否则先卸下的那件
    // 会把还穿着的那件的 player 引用清掉，导致其被动触发时空引用。
    // private 不参与序列化，进入 Play 模式自动归零。
    private int activeSubscriptions;

    public virtual bool CanBeUsed()
    {
        return true;
    }

    public virtual void ExecuteEffect()
    {
        
    }

    public virtual void Subscribe(Player player)
    {
        this.player = player;
        activeSubscriptions++;
    }

    public virtual void Unsubscribe()
    {
        activeSubscriptions = Mathf.Max(0, activeSubscriptions - 1);

        if (activeSubscriptions == 0)
            player = null;
    }
}
