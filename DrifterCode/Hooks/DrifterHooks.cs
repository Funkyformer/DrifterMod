using Drifter.DrifterCode.Cards;
using Drifter.DrifterCode.Powers.Varied;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Hooks;

public static class DrifterHooks
{
    private static async Task Dispatch<T>(ICombatState combatState, PlayerChoiceContext choiceContext,
        Func<T, Task> action) where T : class
    {
        foreach (var model in combatState.IterateHookListeners().OfType<T>())
        {
            var abstractModel = (AbstractModel)(object)model;
            choiceContext.PushModel(abstractModel);
            await action(model);
            abstractModel.InvokeExecutionFinished();
            choiceContext.PopModel(abstractModel);
        }
    }

    public static int ModifyJudgmentAmount(
        ICombatState combatState,
        int cards,
        Player player)
    {
        var modAmount = cards;
        foreach (var listener in combatState.IterateHookListeners().OfType<IModifyJudgmentAmount>())
        {
            modAmount += listener.ModifyJudgmentAmount(cards, player);
        }
        return modAmount;
    }
    
    public static Task BeforeJudgment(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player,
        int count)
    {
        return Dispatch<IBeforeJudgment>(combatState, choiceContext, model => model.BeforeJudgment(choiceContext, player, count));
    }

    public static Task AfterJudgment(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player,
        int count)
    {
        return Dispatch<IAfterJudgment>(combatState, choiceContext, model => model.AfterJudgment(choiceContext, player, count));
    }

    public static Task AfterExplosiveRemoved(
        ICombatState combatState, 
        PlayerChoiceContext choiceContext, 
        Creature applier,
        Creature debuffed, 
        ExplosivePower power)
    {
        return Dispatch<IAfterExplosiveRemoved>(combatState, choiceContext, model => model.AfterExplosiveRemoved(choiceContext, applier, debuffed, power));
    }

    public static Task AfterModularRepeat(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel cardModel,
        int count)
    {
        return Dispatch<IAfterModularRepeat>(combatState, choiceContext,
            model => model.AfterModularRepeat(choiceContext, player, cardModel, count));
    }

    public static Task AfterFabricate(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player creator,
        Player recipient,
        CardModel card)
    {
        return Dispatch<IAfterFabricate>(combatState, choiceContext, model => model.AfterFabricate(choiceContext, creator, recipient, card));
    }

    public static Task AfterWeave(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        Player player,
        WeaveEnum type)
    {
        return Dispatch<IAfterWeave>(combatState, choiceContext, model => model.AfterWeave(choiceContext, cardPlay, player, type));
    }

    public static decimal ModifyExplosiveDamage(
        ICombatState combatState,
        Decimal damage,
        Creature applier)
    {
        var modDam = damage;
        foreach (var listener in combatState.IterateHookListeners().OfType<IModifyExplosiveDamage>())
        {
            modDam += listener.ModifyExplosiveDamage(damage, applier);
        }
        return modDam;
    }
}