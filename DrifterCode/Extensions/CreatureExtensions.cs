using Drifter.DrifterCode.Powers.Uncommons;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Drifter.DrifterCode.Extensions;

public static class CreatureExtensions
{
    public static bool IsExplosiveApplier(this Creature creature, Creature applier)
    {
        return creature == applier || applier.Powers.Any(p => p is TwinnedFusesPower tfp && tfp.Applier == creature);
    }
}