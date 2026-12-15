using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(SilentCardPool))]
public sealed class Repression() : CustomCardModel(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/repression.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<WeakPower>(1m),
        // Display only: shows the gain as if this card's own Weak had already landed.
        ..MakeCalculatedVar(
            "DexterityGain",
            0,
            static (card, target) => target == null
                ? 0m
                : DexterityFor(target.GetPowerAmount<WeakPower>() + card.DynamicVars.Weak.IntValue)),
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        DesignCredit.Toster,
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        Creature target = cardPlay.Target;

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<WeakPower>(choiceContext, target, DynamicVars.Weak.BaseValue, Owner.Creature, this);

        // Read back from the target because Artifact or other effects may change how much Weak was applied.
        int dexterity = DexterityFor(target.GetPowerAmount<WeakPower>());
        if (dexterity > 0)
        {
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, dexterity, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(1m);
    }

    private static int DexterityFor(int weak) => weak / 2;
}
