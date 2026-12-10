using Drifter.DrifterCode.Powers.Varied;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Powers.Uncommons;

public class TwinnedFusesPower() : DrifterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ExplosivePower>()];
    
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        Applier = applier;
        return Task.CompletedTask;
    }
}