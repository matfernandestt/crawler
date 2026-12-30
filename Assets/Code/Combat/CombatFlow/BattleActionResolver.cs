using System.Collections;
using UnityEngine;

public class BattleActionResolver
{
    public IEnumerator Resolve(
        BattleAction action,
        BattleContext context,
        BattleActionResultData result)
    {
        if (action == null)
            yield break;

        switch (action.Type)
        {
            case BattleActionType.Skill:
                yield return ResolveSkill(action, context, result);
                break;

            case BattleActionType.Item:
                ResolveItem(action, context);
                result.Result = BattleActionResult.Success;
                break;

            case BattleActionType.Switch:
                ResolveSwitch(action, context);
                result.Result = BattleActionResult.Success;
                break;

            case BattleActionType.Run:
                ResolveRun(action, context);
                result.Result = BattleActionResult.Success;
                break;
        }
    }

    private IEnumerator ResolveSkill(
        BattleAction action,
        BattleContext context,
        BattleActionResultData result)
    {
        if (action.Skill == null || action.Skill.action == null)
            yield break;

        if (action.Target == null || !action.Target.IsAlive)
            yield break;

        if (!action.User.CanUseSkill(action.Skill.cost))
        {
            result.Result = BattleActionResult.NotEnoughMana;
            yield break;
        }

        action.User.TrySpendMana(action.Skill.cost);

        if (action.Skill.effectType != SkillEffectType.None &&
            action.Target.IsImmuneTo(action.Skill.effectType))
        {
            result.Result = BattleActionResult.Immune;
            yield break;
        }

        var effectiveAccuracy = Mathf.Clamp(
            action.Skill.accuracy +
            action.User.EffectiveAccuracy -
            action.Target.EffectiveEvasion,
            0, 100);

        var accuracyRoll = Random.Range(0, 100);

        if (accuracyRoll >= effectiveAccuracy)
        {
            result.Result = BattleActionResult.Missed;
            yield break;
        }

        yield return action.Skill.action.Execute(
            context,
            action.User,
            action.Target,
            action.Skill);

        result.Result = BattleActionResult.Success;
    }

    private void ResolveItem(BattleAction action, BattleContext context)
    {
        if (action.Item == null || action.Item.action == null)
            return;

        action.Item.action.Execute(
            context,
            action.User,
            action.Target,
            action.Item);
    }

    private void ResolveSwitch(BattleAction action, BattleContext context)
    {
        // Implement later
    }

    private void ResolveRun(BattleAction action, BattleContext context)
    {
        context.RunFromBattle();
    }
}

public enum BattleActionResult
{
    None,
    Success,
    Missed,
    NotEnoughMana,
    Immune
}