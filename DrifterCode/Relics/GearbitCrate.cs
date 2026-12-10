using BaseLib.Utils;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Drifter.DrifterCode.Relics;

[Pool(typeof(DrifterRelicPool))]
public class GearbitCrate() : DrifterRelic
{
    private int _roomsCompleted;

    private const string _roomsKey = "Rooms";
    
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override int DisplayAmount => RoomsCompleted % DynamicVars[_roomsKey].IntValue;

    public override bool ShowCounter => true;

    [SavedProperty]
    public int RoomsCompleted
    {
        get => _roomsCompleted;
        set
        {
            AssertMutable();
            _roomsCompleted = value;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new (_roomsKey, 4)];

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (Owner.RunState.BaseRoom != room) return Task.CompletedTask;
        RoomsCompleted++;
        if (RoomsCompleted % DynamicVars[_roomsKey].IntValue != 0) return Task.CompletedTask;
        Flash();
        var card = Owner.RunState.Rng.Niche.NextItem(PileType.Deck.GetPile(Owner).Cards.Where(c => c.IsUpgradable));
        if (card != null) CardCmd.Upgrade(card);

        return Task.CompletedTask;
    }
}