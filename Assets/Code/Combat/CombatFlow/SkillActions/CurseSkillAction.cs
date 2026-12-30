using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "CurseSkillAction", menuName = "Data/Skill Actions/Curse")]
public class CurseSkillAction : BaseSkillAction
{
    [SerializeField] private int defenseReduction = 10;
    [SerializeField] private int specialDefenseReduction = 10;
    [SerializeField] private int evasionReduction = 10;
    [SerializeField] private int attackReduction = 10;
    [SerializeField] private int specialAttackReduction = 10;
    [SerializeField] private int accuracyReduction = 10;

    public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
    {
        if (target == null || !target.IsAlive)
            yield break;
        
        target.ReduceDefenses(defenseReduction, specialDefenseReduction, evasionReduction, attackReduction, specialAttackReduction, accuracyReduction);
        yield return null;
    }
}