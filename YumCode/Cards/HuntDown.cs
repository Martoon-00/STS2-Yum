using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(SilentCardPool))]
public sealed class HuntDown() : CustomCardModel(0, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/hunt_down.png";

    protected override bool ShouldGlowGoldInternal =>
        CombatState?.HittableEnemies.Any(e => IsHuntable(e, e.GetPowerAmount<WeakPower>() * 2)) ?? false;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("Threshold", 7),
        new BoolVar("Twice"),
        ..MakeCalculatedVar(
            "KillableHp",
            0,
            (card, target) => target == null ? 0m : card.DynamicVars["Threshold"].IntValue * target.GetPowerAmount<WeakPower>() * 2),
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        Creature target = cardPlay.Target;

        var currentWeak = target.GetPowerAmount<WeakPower>();
        if (currentWeak > 0)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, target, currentWeak, Owner.Creature, this);
        }

        if (IsHuntable(target, target.GetPowerAmount<WeakPower>()))
        {
            await CreatureCmd.Kill(target);
            if (DynamicVars["Twice"].IntValue != 0)
            {
                await CreatureCmd.Kill(target);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Threshold"].UpgradeValueBy(3m);
        DynamicVars["Twice"].UpgradeValueBy(1m);
    }

    private bool IsHuntable(Creature creature, int weak) =>
        creature.CurrentHp <= DynamicVars["Threshold"].IntValue * weak;
}
