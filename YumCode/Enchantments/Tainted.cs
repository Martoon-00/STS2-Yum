using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yum.YumCode.Enchantments;

/// Amount is the Poison applied per play.
public sealed class Tainted : CustomEnchantmentModel
{
    protected override string? CustomIconPath => $"{MainFile.ResPath}/images/enchantments/tainted.png";

    public override bool HasExtraCardText => true;

    public override bool ShowAmount => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DamageReduction", 2m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>()];

    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;

    public override decimal EnchantDamageAdditive(decimal originalDamage, ValueProp props)
    {
        if (!props.IsPoweredAttack())
        {
            return 0m;
        }

        return -DynamicVars["DamageReduction"].BaseValue;
    }

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        IReadOnlyList<Creature> targets = Card.TargetType == TargetType.AllEnemies
            ? Card.CombatState!.HittableEnemies
            : cardPlay?.Target is { } target ? [target] : [];

        await PowerCmd.Apply<PoisonPower>(choiceContext, targets, Amount, Card.Owner.Creature, Card);
    }
}
