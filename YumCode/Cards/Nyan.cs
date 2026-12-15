using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Yum.YumCode.Cards;

// Colorless card whose effect depends on who plays it:
// Defect acts like Rainbow, Necrobinder like Friendship (without the Strength loss), Ironclad like
// Unmovable, Regent generates free colorless cards (like Discovery/Quasar but without a choice),
// Silent generates Inky Shivs (like Blade of Ink), and anyone else just gets Regen.
[Pool(typeof(ColorlessCardPool))]
public sealed class Nyan() : CustomCardModel(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/nyan.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UnmovablePower>(1m),
        new PowerVar<RegenPower>(3m),
        new CardsVar(3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Character is Defect)
        {
            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
            await OrbCmd.Channel<LightningOrb>(choiceContext, Owner);
            await OrbCmd.Channel<FrostOrb>(choiceContext, Owner);
            await OrbCmd.Channel<DarkOrb>(choiceContext, Owner);
        }
        else if (Owner.Character is Necrobinder)
        {
            await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<FriendshipPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        }
        else if (Owner.Character is Ironclad)
        {
            await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<UnmovablePower>(choiceContext, Owner.Creature, DynamicVars["UnmovablePower"].BaseValue, Owner.Creature, this);
        }
        else if (Owner.Character is Regent)
        {
            List<CardModel> cards = CardFactory.GetDistinctForCombat(Owner,
                ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint),
                3, Owner.RunState.Rng.CombatCardGeneration).ToList();
            if (IsUpgraded)
            {
                CardCmd.Upgrade(cards, CardPreviewStyle.HorizontalLayout);
            }

            foreach (CardModel card in cards)
            {
                card.SetToFreeThisTurn();
                await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
            }
        }
        else if (Owner.Character is Silent)
        {
            foreach (CardModel shiv in await Shiv.CreateInHand(Owner, DynamicVars.Cards.IntValue, CombatState!))
            {
                CardCmd.Enchant<Inky>(shiv, 1m);
            }
        }
        else
        {
            await PowerCmd.Apply<RegenPower>(choiceContext, Owner.Creature, DynamicVars["RegenPower"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["UnmovablePower"].UpgradeValueBy(1m);
        DynamicVars["RegenPower"].UpgradeValueBy(1m);
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
