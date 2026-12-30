using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageSkillAction", menuName = "Data/Skill Actions/Damage")]
public class DamageSkillAction : BaseSkillAction
{
    public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
    {
        if (user == null || !user.IsAlive)
            yield break;

        if (target == null || !target.IsAlive)
            yield break;

        int attack;
        int defense;

        switch (skill.damageType)
        {
            case SkillDamageType.Physical:
                attack = user.EffectiveAttack;
                defense = target.EffectiveDefense;
                break;
            case SkillDamageType.Special:
                attack = user.EffectiveSpecialAttack;
                defense = target.EffectiveSpecialDefense;
                break;
            default:
                yield break;
        }

        var damage = Mathf.RoundToInt(skill.power * ((float)attack / Mathf.Max(1, defense)));
        damage = Mathf.Max(1, damage);

        var previousHealth = target.CurrentHealth;

        target.TakeDamage(damage);

        var damageDealt = previousHealth - target.CurrentHealth;

        if (target.IsAlive && target.IsCountering)
        {
            var counterDamage = Mathf.RoundToInt(damageDealt * target.CounterDamageMultiplier);
            user.TakeDamage(counterDamage);
            target.ClearCounter();
        }
        
        yield return null;
    }
}