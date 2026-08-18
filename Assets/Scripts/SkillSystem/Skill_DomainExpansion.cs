using UnityEngine;

public class Skill_DomainExpansion : Skill_Base
{

    public bool InstantDomain()
    {

        return upgradeType == SkillUpgradeType.Domain_SlowingDown
        && upgradeType != SkillUpgradeType.Domain_EchoSpam;
    }

    public void CreateDomain()
    {
        Debug.Log("创建技能对象!");
    }
}
