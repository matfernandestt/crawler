using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "SleepSkillAction", menuName = "Data/Skill Actions/Sleep")]
public class SleepSkillAction : BaseSkillAction
{
    [SerializeField] private int turns = 3;

    public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
    {
        if (target == null || !target.IsAlive)
            yield break;
        
        target.ApplySleep(turns);
        yield return null;
    }
}