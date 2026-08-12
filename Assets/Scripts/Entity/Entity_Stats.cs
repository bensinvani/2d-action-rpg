using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup;

    public Stat_ResourceGroup resources;
    public Stat_OffenseGroup offense;
    public Stat_DefenseGroup defense;
    public Stat_MajorGroup major;

    public float GetElementalDamage(out ElementType element, float scaleFactor = 1)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();
        float bonusElementalDamage = major.intelligence.GetValue(); // Bonus elemental damage from Intelligence: +1 per INT

        float highestDamage = fireDamage;
        element = ElementType.Fire;

        if (iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            element = ElementType.Ice;
        }

        if (lightningDamage > highestDamage)
        {
            highestDamage = lightningDamage;
            element = ElementType.Lightning;
        }

        if (highestDamage <= 0)
        {
            element = ElementType.None;
            return 0;
        }

        float bonusFire = (element == ElementType.Fire) ? 0 : fireDamage * .5f;
        float bonusIce = (element == ElementType.Ice) ? 0 : iceDamage * .5f;
        float bonusLightning = (element == ElementType.Lightning) ? 0 : lightningDamage * .5f;

        float weakerElementalsDamage = bonusFire + bonusIce + bonusLightning;
        float finalDamage = highestDamage + weakerElementalsDamage + bonusElementalDamage;

        return finalDamage * scaleFactor;
    }

    public float GetElementalResistance(ElementType element)
    {
        float baseResistance = 0f;
        float bonusResistance = major.intelligence.GetValue() * .5f; // Bonus elemental resistance from Intelligence: +0.5% per INT
        
        switch (element)
        {
            case ElementType.Fire:
                baseResistance = defense.fireResistance.GetValue();
                break;
            case ElementType.Ice:
                baseResistance = defense.iceResistance.GetValue();
                break;
            case ElementType.Lightning:
                baseResistance = defense.lightningResistance.GetValue();
                break;
            default:
                return 0f; // No resistance for None element
        }

        float resistance = baseResistance + bonusResistance;
        float resistanceCap = 75f; // Max resistance is 85%
        float finalResistance = Mathf.Clamp(resistance, 0, resistanceCap) / 100; // Convert value into 0 to 1 multiplier

        return finalResistance;
    }

    public float GetPhysicalDamage(out bool isCriticalHit, float sacleFactor = 1)
    {
        float baseDamage = offense.damage.GetValue();
        float bonusDamage = major.strength.GetValue();
        float totalBaseDamage = baseDamage + bonusDamage;

        float baseCritChance = offense.critChance.GetValue();
        float bonusCritChance = major.agility.GetValue() * .3f; // Bonus crit chance from Agility: +0.3% per AGI
        float critChance = baseCritChance + bonusCritChance;

        float baseCritPower = offense.critPower.GetValue();
        float bonusCritPower = major.strength.GetValue() * .5f; // Bonus crit power from Luck: +0.5% per STR
        float critPower = (baseCritPower + bonusCritPower) / 100; // Total crit power as a multiplier ( e.g 150 / 100 = 1.5f - multiplier)

        isCriticalHit = Random.Range(0, 100) < critChance;
        float finalDamage = isCriticalHit ? totalBaseDamage * critPower : totalBaseDamage;

        return finalDamage * sacleFactor;
    }

    public float GetArmorMitigation(float armorReduction)
    {
        float baseArmor = defense.armor.GetValue();
        float bonusArmor = major.vitality.GetValue(); // Bonus armor from Vitality: +1 per VIT
        float totalArmor = baseArmor + bonusArmor;

        float reductionMultiplier = Mathf.Clamp(1 - armorReduction, 0, 1);
        float effectiveArmor = totalArmor * reductionMultiplier;

        float mitigation = effectiveArmor / (totalArmor + 100); // Mitigation formula
        float mitigationCap = .85f; // Max mitigation is 85%

        float finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);

        return finalMitigation;
    }

    public float GetArmorReduction()
    {
        // Total armor reduction as a multiplier ( e.g 30 / 100 = 0.3f - multiplier)
        float finalReduction = offense.armorReduction.GetValue() / 100;

        return finalReduction;
    }

    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * .5f; // Bonus evasion from Agility: +0.5% per AGI

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 85f; // Max evasion is 85%

        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap);

        return finalEvasion;
    }

    public float GetMaxHealth()
    {
        float baseMaxHealth = resources.maxHealth.GetValue();
        float bonusMaxHealth = major.vitality.GetValue() * 5;
        float finalMaxHealth = baseMaxHealth + bonusMaxHealth;

        return finalMaxHealth;
    }

    public Stat GetStatByType(StatType statType)
    {
        return statType switch
        {
            StatType.MaxHealth => resources.maxHealth,
            StatType.HealthRegen => resources.healthRegen,

            StatType.Strength => major.strength,
            StatType.Agility => major.agility,
            StatType.Intelligence => major.intelligence,
            StatType.Vitality => major.vitality,

            StatType.AttackSpeed => offense.attackSpeed,
            StatType.Damage => offense.damage,
            StatType.CritChance => offense.critChance,
            StatType.CritPower => offense.critPower,
            StatType.ArmorReduction => offense.armorReduction,

            StatType.FireDamage => offense.fireDamage,
            StatType.IceDamage => offense.iceDamage,
            StatType.LightningDamage => offense.lightningDamage,

            StatType.Armor => defense.armor,
            StatType.Evasion => defense.evasion,

            StatType.IceResistance => defense.iceResistance,
            StatType.FireResistance => defense.fireResistance,
            StatType.LightningResistance => defense.lightningResistance,

            _ => throw new System.ArgumentOutOfRangeException(
                nameof(statType),
                statType,
                "StatType not implemented"
            )
        };
    }

    [ContextMenu("Update Default Stat Setup")]
    public void ApplayDefualtStatSetup()
    {
        if(defaultStatSetup == null)
        {
            Debug.LogWarning("No default stat setup assigned.");
            return;
        }

        resources.maxHealth.SetBaseValue(defaultStatSetup.maxHealth);
        resources.healthRegen.SetBaseValue(defaultStatSetup.healthRegen);

        major.strength.SetBaseValue(defaultStatSetup.strength);
        major.agility.SetBaseValue(defaultStatSetup.agility);
        major.intelligence.SetBaseValue(defaultStatSetup.intelligence);
        major.vitality.SetBaseValue(defaultStatSetup.vitality);

        offense.attackSpeed.SetBaseValue(defaultStatSetup.attackSpeed);
        offense.damage.SetBaseValue(defaultStatSetup.damage);
        offense.critChance.SetBaseValue(defaultStatSetup.critChance);
        offense.critPower.SetBaseValue(defaultStatSetup.critPower);
        offense.armorReduction.SetBaseValue(defaultStatSetup.armorReduction);

        offense.fireDamage.SetBaseValue(defaultStatSetup.fireDamage);
        offense.iceDamage.SetBaseValue(defaultStatSetup.iceDamage);
        offense.lightningDamage.SetBaseValue(defaultStatSetup.lightningDamage);

        defense.armor.SetBaseValue(defaultStatSetup.armor);
        defense.evasion.SetBaseValue(defaultStatSetup.evasion);

        defense.fireResistance.SetBaseValue(defaultStatSetup.fireResistance);
        defense.iceResistance.SetBaseValue(defaultStatSetup.iceResistance);
        defense.lightningResistance.SetBaseValue(defaultStatSetup.lightningResistance);
    }
}
