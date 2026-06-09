using UnityEngine;

public class StateMachine // 这是状态机类，专门用来统一管理角色所有状态（待机、移动、攻击等）。
{
    public EntityState currentState { get; private set; } // 定义一个当前状态的变量
}
