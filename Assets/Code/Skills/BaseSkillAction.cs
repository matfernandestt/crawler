using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillAction", menuName = "Data/SkillAction")]
public abstract class BaseSkillAction : ScriptableObject
{
    public abstract IEnumerator Execute(BattleContext context, Combatant user, Combatant target, SkillData skill);
}