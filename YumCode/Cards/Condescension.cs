using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(RegentCardPool))]
public sealed class Condescension() : CustomCardModel(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;

    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/condescension.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromCard<Finesse>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        if (CombatState != null)
        {
            CardModel finesse = CombatState.CreateCard<Finesse>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(finesse, PileType.Discard, Owner);
            (await PowerCmd.Apply<CondescensionPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this))?.SetGeneratedCard(finesse);
        }

        CardModel? card = (await CardSelectCmd.FromHand(choiceContext, Owner, new CardSelectorPrefs(SelectionScreenPrompt, 1), null, this)).FirstOrDefault();
        if (card != null)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
