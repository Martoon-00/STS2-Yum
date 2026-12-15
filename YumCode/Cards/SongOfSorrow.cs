using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Yum.YumCode.Cards;

[Pool(typeof(NecrobinderCardPool))]
public sealed class SongOfSorrow() : CustomCardModel(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/song_of_sorrow.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, ConjureKeyword.GetHoverTip(this), HoverTipFactory.FromCard<SummoningSong>(IsUpgraded)];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        string cardName = ModelDb.Card<SummoningSong>().Title + (IsUpgraded ? "+" : "");
        description.Add("CardName", cardName);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        if (CombatState != null)
        {
            SongOfSorrowToken token = CombatState.CreateCard<SongOfSorrowToken>(Owner);
            token.CreateFinalCardUpgraded = IsUpgraded;

            await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, Owner);
        }
    }
}
