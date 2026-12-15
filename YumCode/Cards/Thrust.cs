using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(SilentCardPool))]
public sealed class Thrust() : CustomCardModel(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/thrust.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ThrustPower>(4m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromCard<Shiv>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ThrustPower>(choiceContext, Owner.Creature, DynamicVars["ThrustPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
