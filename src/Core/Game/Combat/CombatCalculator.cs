namespace Core.Game.Combat;

/// <summary>
/// Mathematical engine implementing physical and magical damage formulas.
/// Formula from spec:
/// dmg_magic = (dmg_flat * max(0, 1 - res_tgt + res_pen) + bonus_flat) * max(0, bonus_prof - dmg_ability)
/// bonus = sum(bonus_item + bonus_skill + bonus_buff)
/// dmg_ability = sum(debuff)
/// </summary>
public static class CombatCalculator
{
    public static int CalculatePhysicalDamage(Character attacker, Character target)
    {
        int rawAttack = attacker.TotalAttack;
        int effectiveArmor = target.TotalArmor;
        if (target.IsDefending)
        {
            effectiveArmor = (int)(effectiveArmor * 1.5) + 5;
        }

        // Formula: max(0, pure_dmg - armor) * max(0, 1 - resist)
        int armorPenetrated = Math.Max(0, rawAttack - effectiveArmor);
        double resistModifier = Math.Max(0.0, 1.0 - target.PhysicalResist);
        int finalDamage = (int)Math.Round(armorPenetrated * resistModifier);

        return Math.Max(1, finalDamage);
    }

    public static int CalculateMagicDamage(Character attacker, Character target, Ability ability)
    {
        // dmg_flat: ability base power + caster base attack
        double dmgFlat = ability.Power + (attacker.TotalAttack * 0.5);

        // max(0, 1 - res_tgt + res_pen)
        double resFactor = Math.Max(0.0, 1.0 - target.MagicResist + attacker.ResPen);

        // bonus_flat = sum(bonus_item + bonus_skill + bonus_buff)
        double bonusFlat = attacker.EquippedItems.Sum(i => i.BonusAttack) + attacker.ActiveBuffs.Sum();

        // debuff sum
        double debuffSum = attacker.ActiveDebuffs.Sum();

        // bonus_prof - sum(debuff)
        double profMultiplier = Math.Max(0.5, attacker.ProficiencyBonus - (debuffSum * 0.1));

        // dmg_magic = (dmg_flat * resFactor + bonusFlat) * profMultiplier
        double dmgMagic = (dmgFlat * resFactor + bonusFlat) * profMultiplier;

        return Math.Max(1, (int)Math.Round(dmgMagic));
    }
}