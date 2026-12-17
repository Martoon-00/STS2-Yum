using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yum.YumCode.Powers;

/// Amount is how much the bonus grows per Shiv played; Bonus is what the next Shiv gets.
public sealed class ThrustPower : CustomPowerModel, IHasSecondAmount
{
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/thrust_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Bonus", 0m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Shiv>()];

    public string GetSecondAmount() => DynamicVars["Bonus"].IntValue.ToString();

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || card == null || !card.Tags.Contains(CardTag.Shiv))
        {
            return 0m;
        }

        return DynamicVars["Bonus"].BaseValue;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;
        if (card.Owner.Creature != Owner || !card.Tags.Contains(CardTag.Shiv))
        {
            return Task.CompletedTask;
        }

        Flash();
        DynamicVars["Bonus"].BaseValue += Amount;
        this.InvokeSecondAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
