using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Drifter.DrifterCode.Hooks;

public interface IBeforeJudgment
{
    public Task BeforeJudgment(PlayerChoiceContext choiceContext, Player player, int count);
}