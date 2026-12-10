using BaseLib.Abstracts;
using BaseLib.Hooks;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.CombatHistoryEntries;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Singletons;

public class ChargeSingleton() : CustomSingletonModel(HookType.Combat), IAfterSpendResource<ChargeResource>
{
    public Task AfterSpendResource(ICombatState combatState, ChargeResource resource, AbstractModel? spender, int amount)
    {
        if (spender is not CardModel card)
            return Task.CompletedTask;
        CombatManager.Instance.History.Add(
            combatState,
            new ChargeSpentEntry(
                card.Owner.Creature,
                amount,
                combatState.RoundNumber,
                card.Owner.Creature.Side,
                CombatManager.Instance.History,
                combatState.Players));
        return Task.CompletedTask;
    }
}