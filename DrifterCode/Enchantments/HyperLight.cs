using BaseLib.Abstracts;
using Drifter.DrifterCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Enchantments;

public class HyperLight : CustomEnchantmentModel
{
    public override bool CanEnchant(CardModel card) => 
        CustomResources<ChargeResource>.CanonicalCost(card) <= 0 
        && card.EnergyCost.GetWithModifiers(CostModifiers.None) != 0
        && !card.EnergyCost.CostsX;

    public override bool ShowAmount => false;
    
    protected override void OnEnchant()
    {
        CustomResources<ChargeResource>.SetCanonicalCost(Card, 3 * Card.EnergyCost.GetWithModifiers(CostModifiers.All));
    }

}