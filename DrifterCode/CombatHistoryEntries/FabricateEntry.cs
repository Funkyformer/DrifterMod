using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Drifter.DrifterCode.CombatHistoryEntries;

public class FabricateEntry(
    Creature creator,
    Creature recipient,
    CardModel cardFabricated,
    int roundNumber,
    CombatSide currentSide,
    CombatHistory history,
    IEnumerable<Player> players)
    : CombatHistoryEntry(recipient, roundNumber, currentSide, history, players)
{
    public CardModel CardFabricated { get; } = cardFabricated;

    public override string Description => Actor.Name + " fabricated " + nameof(CardFabricated);
}