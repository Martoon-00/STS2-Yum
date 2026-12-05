using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yum.YumCode.Powers;

/// Sits on the player who gets the copy; Applier is the caster whose draw pile is offered.
/// Amount is the number of top draw-pile cards offered.
public sealed class KnowledgeTransferPower : CustomPowerModel
{
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/knowledge_transfer_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // Casts from different players offer different draw piles, so they must not merge.
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

    // Fires on the caster's turn start rather than the receiver's: players' turns are set up one after another,
    // and only after the caster's own setup is their hand draw guaranteed to have happened, so "the top cards"
    // mean the same thing regardless of seat order.
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Applier?.Player is not { } caster || player != caster)
        {
            return;
        }

        Player? receiver = Owner.Player;
        // Cloned up front: the caster keeps playing while the receiver decides, so the live cards may get
        // drawn, played or buffed in the meantime, and the receiver must get the card as it was offered.
        List<CardModel> snapshot = PileType.Draw.GetPile(caster).Cards.Take(Amount).Select(c => c.CreateClone()).ToList();

        await PowerCmd.Remove(this);

        if (receiver is not { Creature.IsAlive: true } || snapshot.Count == 0)
        {
            return;
        }

        // choiceContext belongs to the caster's turn start; branching moves the receiver's choice onto the
        // receiver's own action queue so the caster doesn't wait on it.
        BranchingPlayerChoiceContext branch = new(this, LocalContext.NetId!.Value, choiceContext);
        await branch.AssignTaskAndWaitForPauseOrCompletion(GiveCopy(branch, caster, receiver, snapshot));
    }

    // A dead caster never starts another turn, so the buff would otherwise stay forever.
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (Applier is not { IsAlive: true })
        {
            await PowerCmd.Remove(this);
        }
    }

    private async Task GiveCopy(PlayerChoiceContext choiceContext, Player caster, Player receiver, List<CardModel> snapshot)
    {
        CardModel? chosen = (await CardSelectCmd.FromSimpleGrid(
            choiceContext, snapshot, receiver, new CardSelectorPrefs(SelectionScreenPrompt, 1))).FirstOrDefault();
        if (chosen == null)
        {
            return;
        }

        CardModel copy = chosen.CreateCloneForPlayer(receiver);
        copy.AddKeyword(CardKeyword.Ethereal);
        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, caster);
    }
}
