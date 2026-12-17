using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(ColorlessCardPool))]
public sealed class ThirdHand() : CustomCardModel(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/third_hand.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Timus];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ThirdHandPower>(3m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<ThirdHandPower>(
            choiceContext, Owner.Creature, DynamicVars[nameof(ThirdHandPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(ThirdHandPower)].UpgradeValueBy(2m);
    }
}
