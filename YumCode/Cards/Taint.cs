using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using Yum.YumCode.Enchantments;

namespace Yum.YumCode.Cards;

[Pool(typeof(SilentCardPool))]
public sealed class Taint() : CustomCardModel(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/taint.png";

    // Red glow outranks the gold one the game paints on Sly cards in discard selection, so the warning
    // stays visible exactly when discarding this card would waste it.
    protected override bool ShouldGlowRedInternal => !TaintableShivs().Any();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PoisonPower>(2m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        DesignCredit.Martoon,
        HoverTipFactory.FromCard<Shiv>(),
        ..HoverTipFactory.FromEnchantment<Tainted>(DynamicVars.Poison.IntValue)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (CardModel shiv in TaintableShivs().ToList())
        {
            CardCmd.Enchant<Tainted>(shiv, DynamicVars.Poison.BaseValue);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Poison.UpgradeValueBy(1m);
    }

    private IEnumerable<CardModel> TaintableShivs()
    {
        if (!IsMutable || Owner == null)
        {
            return [];
        }

        Tainted tainted = ModelDb.Enchantment<Tainted>();
        return PileType.Hand.GetPile(Owner).Cards
            .Where(c => c.Tags.Contains(CardTag.Shiv) && c.Enchantment == null && tainted.CanEnchant(c));
    }
}
