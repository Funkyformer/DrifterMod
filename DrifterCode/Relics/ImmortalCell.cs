using BaseLib.Utils;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.DynamicVars;
using Drifter.DrifterCode.Enchantments;
using Drifter.DrifterCode.Relics;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;


namespace Drifter.DrifterCode.Relics;

public class ImmortalCell() : DrifterRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;

    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<HyperLight>();
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ChargeVar(1)];

    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var canonicalHyperLight = ModelDb.Enchantment<HyperLight>();
        foreach (var card in await CardSelectCmd.FromDeckForEnchantment(Owner, canonicalHyperLight, 1, prefs))
        {
            CardCmd.Enchant(canonicalHyperLight.ToMutable(), card, 1M);
            CardCmd.Preview(card);
        }
    }
}