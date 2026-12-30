using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "SpeedBoostSkillAction", menuName = "Data/Skill Actions/Speed Boost")]
public class SpeedBoostSkillAction : BaseSkillAction
{
    [SerializeField] private int speedIncrease = 10;

    public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
    {
        if (user == null || !user.IsAlive) 
            yield break;
        
        user.IncreaseSpeed(speedIncrease);
        yield return null;
    }
}