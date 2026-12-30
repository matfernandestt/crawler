using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "CounterSkillAction", menuName = "Data/Skill Actions/Counter")]
public class CounterSkillAction : BaseSkillAction
{
    [SerializeField] private float damageMultiplier = 1.5f;

    public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
    {
        if (user == null || !user.IsAlive)
            yield break;
        
        user.ActivateCounter(damageMultiplier);
        yield return null;
    }
}