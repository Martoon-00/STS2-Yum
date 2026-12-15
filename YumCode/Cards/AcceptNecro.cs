using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class AcceptNecro() : CustomCardModel(0, CardType.Power, CardRarity.Token, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/accept_necro.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<NecroficationPower>(2m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromPower<NecroficationPower>()];

    public CardModel Source { get; private set; } = null!;

    public void SetSource(CardModel source)
    {
        AssertMutable();
        Source = source;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await CreatureCmd.SetCurrentHp(Owner.Creature, 1m);
        (await PowerCmd.Apply<NecroficationPower>(choiceContext, Owner.Creature, DynamicVars["NecroficationPower"].BaseValue, Owner.Creature, this))
            ?.SetSource(Source);
    }
}
