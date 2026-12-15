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

[Pool(typeof(RegentCardPool))]
public sealed class TheSquad() : CustomCardModel(1, CardType.Power, CardRarity.Rare, TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/the_squad.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, ..HoverTipFactory.FromForge()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new ForgeVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<TheSquadPower>(choiceContext, cardPlay.Target!, DynamicVars.Forge.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Forge.UpgradeValueBy(1m);
    }
}
