using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player player { get; private set; }

    public DamageScaleData damageScaleData { get; private set; }

    [Header("General details")]
    [SerializeField] protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    [SerializeField] protected float cooldown;
    private float lastUsedTime;

    public virtual void Awake()
    {
        player = GetComponentInParent<Player>();
        lastUsedTime = lastUsedTime - cooldown;
    }

    public virtual void TryUseSkill()
    {

    }

    public void SetSkillUpgrade(UpgradeData upgrade)
    {
        upgradeType = upgrade.upgradeType;
        cooldown = upgrade.cooldown;
        damageScaleData = upgrade.damageScaleData;
    }

    public bool CanUseSkill()
    {
        if(upgradeType == SkillUpgradeType.None)
            return false;

        if (OnCooldown())
        {
            Debug.Log("On Cooldown");
            return false;
        }

        return true;
    }

    protected bool UnLocked(SkillUpgradeType upgradeToCheck) => upgradeType == upgradeToCheck;
    protected bool OnCooldown() => Time.time < lastUsedTime + cooldown;
    public void SetSkillOnCooldown() => lastUsedTime = Time.time;
    public void ResetCooldownBy(float cooldownRedection) => lastUsedTime = lastUsedTime - cooldownRedection;
    public float ResetCooldown() => lastUsedTime = Time.time;

}
