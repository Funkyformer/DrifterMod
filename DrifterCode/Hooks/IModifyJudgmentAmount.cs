using MegaCrit.Sts2.Core.Entities.Players;

namespace Drifter.DrifterCode.Hooks;

public interface IModifyJudgmentAmount
{
    public int ModifyJudgmentAmount(int cards, Player player);
}