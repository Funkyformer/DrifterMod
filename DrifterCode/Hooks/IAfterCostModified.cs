using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.Hooks;

public interface IAfterCostModified
{
    public Task AfterCostModified(CardModel? card);
}