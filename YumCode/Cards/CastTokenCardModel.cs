using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Yum.YumCode.Cards;

// Base for "Cast for N" tokens: an Ethereal card that must be played N times before it does anything,
// decrementing N each play and returning to hand next turn (same mechanism as Bolas), until N
// reaches 1, at which point playing it creates TFinal instead of decrementing further.
// The token itself is never upgraded; whether TFinal should be created upgraded is controlled
// separately via CreateFinalCardUpgraded (set by whoever creates this token).
// Concrete subclasses must add their own [Pool(typeof(TokenCardPool))] attribute.
public abstract class CastTokenCardModel<TFinal>(int initialCasts)
    : CustomCardModel(1, CardType.Skill, CardRarity.Token, TargetType.Self)
    where TFinal : CardModel, new()
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/cast.png";

    private bool _createFinalCardUpgraded;

    public bool CreateFinalCardUpgraded
    {
        get => _createFinalCardUpgraded;
        set
        {
            AssertMutable();
            _createFinalCardUpgraded = value;
        }
    }

    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("N", initialCasts)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ConjureKeyword.GetHoverTip(this), HoverTipFactory.FromCard<TFinal>(CreateFinalCardUpgraded)];

    private int RemainingCasts => DynamicVars["N"].IntValue;

    public override void AfterCreated()
    {
        base.AfterCreated();
        UpdateExhaustKeyword();
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("N", (decimal)RemainingCasts);
        description.Add("IsFinalCast", RemainingCasts <= 1);
        description.Add("CardName", ModelDb.Card<TFinal>().Title + (CreateFinalCardUpgraded ? "+" : ""));
    }

    // Once N reaches 1, this token is one play away from resolving into TFinal, so it should
    // Exhaust (instead of returning to hand again) when next played. Adding the keyword here
    // (rather than only setting ExhaustOnNextPlay right before that final play) also makes the
    // Exhaust tag visible on the card while it sits in hand for that last turn.
    private void UpdateExhaustKeyword()
    {
        if (RemainingCasts <= 1)
        {
            AddKeyword(CardKeyword.Exhaust);
        }
    }

    protected sealed override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (RemainingCasts > 1)
        {
            DynamicVars["N"].BaseValue--;
            UpdateExhaustKeyword();
            return;
        }

        DynamicVars["N"].BaseValue = 0;
        if (CombatState != null)
        {
            CardModel finalCard = CombatState.CreateCard<TFinal>(Owner);
            if (CreateFinalCardUpgraded)
            {
                CardCmd.Upgrade(finalCard);
            }

            await CardPileCmd.AddGeneratedCardToCombat(finalCard, PileType.Hand, Owner);
        }
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (RemainingCasts <= 0 || player != Owner)
        {
            return;
        }

        if (CombatManager.Instance.History.CardPlaysFinished.Any(e => e.HappenedLastPlayerTurn(Owner) && e.CardPlay.Card == this))
        {
            CardPile? pile = Pile;
            if (pile == null || pile.Type != PileType.Hand)
            {
                await CardPileCmd.Add(this, PileType.Hand);
            }
        }
    }
}
