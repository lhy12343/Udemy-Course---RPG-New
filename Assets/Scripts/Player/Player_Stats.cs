using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Stats : Entity_Stats
{
    // 属性变化时触发（buff 生效/结束等），供角色面板等 UI 刷新显示
    public event Action OnStatsChanged;

    private List<string> activeBuff = new List<string>();

    public bool CanApplyBuffOf(string source)
    {
        return activeBuff.Contains(source) == false;
    }

    public void ApplyBuff(BuffEffectData[] buffsToApply, float duration, string source)
    {
        // 同步登记：不等协程，避免同一帧内连点重复使用漏判
        activeBuff.Add(source);
        StartCoroutine(BuffCo(buffsToApply, duration, source));
    }

    private IEnumerator BuffCo(BuffEffectData[] buffsToApply, float duration, string source)
    {
        foreach (var buff in buffsToApply)
        {
            GetStatByType(buff.type).AddModifier(buff.value, source);
        }

        OnStatsChanged?.Invoke();   // buff 生效，通知面板刷新

        yield return new WaitForSeconds(duration);

        foreach (var buff in buffsToApply)
        {
            GetStatByType(buff.type).RemoveModifier(source);
        }

        activeBuff.Remove(source);
        OnStatsChanged?.Invoke();   // buff 结束，通知面板刷新
    }

}
