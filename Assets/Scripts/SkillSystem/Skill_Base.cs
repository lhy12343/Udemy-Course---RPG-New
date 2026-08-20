using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player_SkillManager skillManager { get; private set; }
    public Player player { get; private set; }
    public DamageScaleData damageScaleData { get; private set; }

    [Header("General details")]
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] protected float cooldown;
    private float lastTimeUsed;
    private SkillUpgradeType defaultUpgradeType;
    private float defaultCooldown;
    private DamageScaleData defaultDamageScaleData;

    protected virtual void Awake()
    {
        skillManager = GetComponentInParent<Player_SkillManager>();
        player = GetComponentInParent<Player>();
        defaultUpgradeType = upgradeType;
        defaultCooldown = cooldown;
        defaultDamageScaleData = new DamageScaleData();
        lastTimeUsed -= cooldown;
        damageScaleData = new DamageScaleData();
    }

    public virtual void TryUseSkill()
    {

    }

    public void SetSkillUpgrade(UpgradeData upgrade)
    {
        upgradeType = upgrade.upgradeType;
        cooldown = upgrade.cooldown;
        damageScaleData = upgrade.damageScaleData;
        ResetCooldown();
    }

    public void ResetSkillUpgrade()
    {
        upgradeType = defaultUpgradeType;
        cooldown = defaultCooldown;
        damageScaleData = defaultDamageScaleData; // 伤害缩放也要一并回退到默认
    }

    public virtual bool CanUseSkill()
    {
        if (upgradeType == SkillUpgradeType.None)
            return false;

        if (OnCooldown())
        {
            Debug.Log($"{skillType}冷却中");
            return false;
        }

        return true;
    }

    protected bool Unlocked(SkillUpgradeType upgradeToCheck) => upgradeType == upgradeToCheck;

    protected bool OnCooldown() => Time.time < lastTimeUsed + cooldown;
    public void SetSkillOnCooldown() => lastTimeUsed = Time.time;
    public void ReduceCooldownBy(float cooldownReduction)
    {
        // 只在技能处于冷却中时缩减，避免把已就绪的技能重新推入冷却
        if (OnCooldown())
            lastTimeUsed += cooldownReduction;
    }
    public void ResetCooldown() => lastTimeUsed = Time.time - cooldown;
}
