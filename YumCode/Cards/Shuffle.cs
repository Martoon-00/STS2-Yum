using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Yum.YumCode.Cards;

[Pool(typeof(RegentCardPool))]
public sealed class Shuffle() : CustomCardModel(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
{
    public override int CanonicalStarCost => 1;

    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/shuffle.png";

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Toster];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target?.Player, nameof(cardPlay.Target));
        Player ally = cardPlay.Target.Player;

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        int picks = IsUpgraded ? 2 : 1;
        for (int i = 0; i < picks; i++)
        {
            // The ally's unlocks apply because the cards represent what that ally could have had.
            List<CardModel> options = CardFactory.GetDistinctForCombat(
                Owner,
                ally.Character.CardPool.GetUnlockedCards(ally.UnlockState, Owner.RunState.CardMultiplayerConstraint),
                3,
                Owner.RunState.Rng.CombatCardGeneration).ToList();

            CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, Owner, canSkip: true);
            if (chosen != null)
            {
                await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, Owner);
            }
        }
    }
}
