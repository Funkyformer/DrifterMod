using Drifter.DrifterCode.DynamicVars;
using Drifter.DrifterCode.Powers.Varied;
using Drifter.DrifterCode.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Drifter.DrifterCode.Cards.Uncommons.Skills;

public class ChargedBomb() : DrifterCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(21),
        new CalculationExtraVar(-1),
        new CalculatedVar("Explosive").WithMultiplier((card, target) => Math.Min(ChargeUtils.SpentThisTurn(card.Owner), 20)),
        new ChargeVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ExplosivePower>(
            choiceContext, 
            play.Target,
            ((CalculatedVar)DynamicVars["Explosive"]).Calculate(play.Target), Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(-5);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ExplosivePower>()];
}