using System.Collections;
using UnityEngine;

namespace Epopeia
{
    [CreateAssetMenu(fileName = "ComboSkillAction", menuName = "Battle/Skill Actions/Combo")]
    public class ComboSkillAction : BaseSkillAction
    {
        [SerializeField, Min(1)]
        private int hitCount = 3;

        [SerializeField, Min(0f)]
        private float hitInterval = 0.3f;

        [SerializeField]
        private DamageSkillAction damageAction;

        public override IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill)
        {
            for (int i = 0; i < hitCount; i++)
            {
                if (context.IsFinished)
                    yield break;

                yield return damageAction.Execute(context, user, target, skill);

                if (i < hitCount - 1)
                    yield return new WaitForSeconds(hitInterval);
            }
        }
    }
}