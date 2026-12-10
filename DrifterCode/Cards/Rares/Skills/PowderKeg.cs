using Drifter.DrifterCode.Powers.Varied;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Drifter.DrifterCode.Cards.Rares.Skills;

public class PowderKeg() : DrifterCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new ("Explosive1", 17),
        new ("Explosive2", 16),
        new ("Explosive3", 15)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is null) return;
        await PowerCmd.Apply<ExplosivePower>(choiceContext, play.Target, DynamicVars["Explosive1"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<ExplosivePower>(choiceContext, play.Target, DynamicVars["Explosive2"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<ExplosivePower>(choiceContext, play.Target, DynamicVars["Explosive3"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Explosive1"].UpgradeValueBy(-4);
        DynamicVars["Explosive2"].UpgradeValueBy(-4);
        DynamicVars["Explosive3"].UpgradeValueBy(-4);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ExplosivePower>()];
}