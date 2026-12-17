using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Yum.YumCode.Powers;

/// Amount is the number of replays per turn; the second number on the icon is how many of them are used up.
public sealed class FireShowPower : CustomPowerModel, IHasSecondAmount
{
    private class Data
    {
        public int triggersThisTurn;

        // A replayed card is exhausted a second time on purpose; that exhaust must not trigger another replay.
        public readonly HashSet<CardModel> replaying = [];
    }

    // NCardExhaustVfx's burn length, which the game doesn't scale with the speed setting.
    private const float ExhaustBurnSeconds = 0.4f;

    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/fire_show_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override object InitInternalData()
    {
        return new Data();
    }

    public string GetSecondAmount() => GetInternalData<Data>().triggersThisTurn.ToString();

    public override Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player == Owner.Player)
        {
            GetInternalData<Data>().triggersThisTurn = 0;
            this.InvokeSecondAmountChanged();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        Data data = GetInternalData<Data>();
        if (card.Owner.Creature != Owner
            || card.Keywords.Contains(CardKeyword.Unplayable)
            || data.replaying.Contains(card)
            || data.triggersThisTurn >= Amount)
        {
            return;
        }

        data.triggersThisTurn++;
        this.InvokeSecondAmountChanged();
        await Replay(choiceContext, card);
    }

    private async Task Replay(PlayerChoiceContext choiceContext, CardModel card)
    {
        Flash();

        // The exhaust hook fires as the card's burn animation starts, and the burn keeps running on its
        // own. Replaying at once would fly the card out over its own burning image, so let it finish.
        await Cmd.CustomScaledWait(ExhaustBurnSeconds, ExhaustBurnSeconds);

        if (card.Pile is not { Type: PileType.Exhaust })
        {
            return;
        }

        Data data = GetInternalData<Data>();
        data.replaying.Add(card);
        try
        {
            card.ExhaustOnNextPlay = true;
            await CardCmd.AutoPlay(choiceContext, card, null);
        }
        finally
        {
            data.replaying.Remove(card);
        }
    }
}
