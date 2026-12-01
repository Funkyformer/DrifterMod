using BaseLib.Abstracts;
using BaseLib.Extensions;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.Hooks;
using Drifter.DrifterCode.Patches;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Enchantments;

public class HyperLight : CustomEnchantmentModel, IAfterCostModified
{
    public override bool CanEnchant(CardModel card) => 
        CustomResources<ChargeResource>.CanonicalCost(card) <= 0 
        && card.EnergyCost.GetWithModifiers(CostModifiers.None) != 0;

    public override bool ShowAmount => false;
    
    protected override void OnEnchant()
    {
        HyperLightEnchantmentPatches._readingModifiedEnergy = true;
        CustomResources<ChargeResource>.SetCanonicalCost(Card, 3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All));
        CustomResources<ChargeResource>.Cost(Card).SetCustomBaseCost(3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All));
        HyperLightEnchantmentPatches._readingModifiedEnergy = false;
    }

    public Task AfterCostModified(CardModel card)
    {
        MainFile.Logger.Warn("AfterCostModified");
        if (card != Card)
            return Task.CompletedTask;
        HyperLightEnchantmentPatches._readingModifiedEnergy = true;
        CustomResources<ChargeResource>.Cost(Card).SetCustomBaseCost(3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All));
        HyperLightEnchantmentPatches._readingModifiedEnergy = false;
        return Task.CompletedTask;
    }
}