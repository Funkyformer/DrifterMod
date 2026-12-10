using BaseLib.Utils;
using Drifter.DrifterCode.Cards;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.Hooks;
using Drifter.DrifterCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;


namespace Drifter.DrifterCode.Relics;

public class DriftersCloak() : DrifterRelic, IAfterWeave
{
    public override RelicRarity Rarity =>
        RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(DrifterEnums.Weaving), HoverTipFactory.Static(StaticHoverTip.Block)];

    // possible rework if necessary, batch this so it gives x block every y times instead
    public async Task AfterWeave(PlayerChoiceContext choiceContext, CardPlay cardPlay, Player player, WeaveEnum type)
    {
        if (player != Owner) return;
        await CreatureCmd.GainBlock(player.Creature, 1, ValueProp.Unpowered, null);
    }
}