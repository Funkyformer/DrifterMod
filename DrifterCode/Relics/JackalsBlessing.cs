using BaseLib.Utils;
using Drifter.DrifterCode.Character;
using Drifter.DrifterCode.Hooks;
using Drifter.DrifterCode.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;


namespace Drifter.DrifterCode.Relics;

public class JackalsBlessing() : DrifterRelic, IModifyJudgmentAmount, IBeforeJudgment
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;
    private int _judgmentPlayedThisCombat;
    private bool _isActivating;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => Math.Min(JudgmentPlayedThisCombat, DynamicVars.Cards.IntValue);

    public bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    public int JudgmentPlayedThisCombat
    {
        get => _judgmentPlayedThisCombat;
        set
        {
            AssertMutable();
            _judgmentPlayedThisCombat = value;
            UpdateDisplay();
        }
    }

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || side != Owner.Creature.Side || Owner.PlayerCombatState.TurnNumber > 1) 
            return;
        IsActivating = true;
        JudgmentPlayedThisCombat = 0;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        JudgmentPlayedThisCombat = 0;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public int ModifyJudgmentAmount(int cards, Player player)
    {
        return IsActivating && player == Owner ? -1 : 0;
    }

    public async Task BeforeJudgment(PlayerChoiceContext choiceContext, Player player, int count)
    {
        if (player != Owner) return;
        JudgmentPlayedThisCombat++;
        await DoActivateVisuals();
    }

    public async Task DoActivateVisuals()
    {
        Flash();
        await Cmd.Wait(0.25f);
        IsActivating = JudgmentPlayedThisCombat <= DynamicVars.Cards.IntValue;
        UpdateDisplay();
    }
    
    public void UpdateDisplay()
    {
        Status = IsActivating ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }
}