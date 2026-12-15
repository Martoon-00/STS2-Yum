using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(NecrobinderCardPool))]
public sealed class BoneProtection() : CustomCardModel(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/bone_protection.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        DesignCredit.Martoon,
        ConjureKeyword.GetHoverTip(this),
        HoverTipFactory.FromCard<BoneShell>(IsUpgraded),
        HoverTipFactory.FromPower<BoneShellPower>(),
    ];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        string cardName = ModelDb.Card<BoneShell>().Title + (IsUpgraded ? "+" : "");
        description.Add("CardName", cardName);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        if (CombatState != null)
        {
            BoneProtectionToken token = CombatState.CreateCard<BoneProtectionToken>(Owner);
            token.CreateFinalCardUpgraded = IsUpgraded;

            await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, Owner);
        }
    }
}
