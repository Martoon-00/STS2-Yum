using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Enchantments;
using Yum.YumCode.Enchantments;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(NecrobinderCardPool))]
public sealed class Necrofication() : CustomCardModel(1, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/necrofication.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("SustainCount", 3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [DesignCredit.Martoon, HoverTipFactory.FromPower<NecroficationPower>(), HoverTipFactory.FromCard<SustainNecro>()];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("CardName", ModelDb.Card<SustainNecro>().Title);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["SustainCount"].UpgradeValueBy(1m);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        AcceptNecro acceptNecro = CombatState.CreateCard<AcceptNecro>(cardPlay.Target!.Player!);
        acceptNecro.SetSource(this);

        List<SustainNecro> sustainCards = [];
        if (IsUpgraded)
        {
            sustainCards.Add(CreateSustainCard<Sown>(1m));
        }
        sustainCards.Add(CreateSustainCard());
        sustainCards.Add(CreateSustainCard<SustainNecroSouls>(IsUpgraded ? 4m : 3m));
        sustainCards.Add(CreateSustainCard<SustainNecroOsty>(IsUpgraded ? 6m : 4m));

        List<CardModel> generatedCards = [acceptNecro, ..sustainCards];
        await CardPileCmd.AddGeneratedCardsToCombat(generatedCards, PileType.Hand, Owner);
    }

    private SustainNecro CreateSustainCard()
    {
        SustainNecro card = CombatState!.CreateCard<SustainNecro>(Owner);
        card.SetSource(this);
        return card;
    }

    private SustainNecro CreateSustainCard<TEnchantment>(decimal amount) where TEnchantment : EnchantmentModel
    {
        SustainNecro card = CreateSustainCard();
        CardCmd.Enchant<TEnchantment>(card, amount);
        return card;
    }
}
