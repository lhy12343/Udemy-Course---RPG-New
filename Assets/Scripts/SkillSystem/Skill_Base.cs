using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Header("General details")]
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] private float cooldown;
    private float lastTimeUsed;
    private SkillUpgradeType defaultUpgradeType;

    protected virtual void Awake()
    {
        defaultUpgradeType = upgradeType;
        lastTimeUsed -= cooldown;
    }

    public void SetSkillUpgrade(SkillUpgradeType upgrade)
    {
        upgradeType = upgrade;
    }

    public void ResetSkillUpgrade() => upgradeType = defaultUpgradeType;

    public bool CanUseSkill()
    {
        if (OnCooldown())
        {
            Debug.Log($"{skillType}冷却中");
            return false;
        }

        return true;
    }

    private bool OnCooldown() => Time.time < lastTimeUsed + cooldown;
    public void SetSkillOnCooldown() => lastTimeUsed = Time.time;
    public void ResetCooldownBy(float cooldownReduction) => lastTimeUsed += cooldownReduction;
    public void ResetCooldown() => lastTimeUsed = Time.time - cooldown;
}
