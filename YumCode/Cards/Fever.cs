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
public sealed class Fever() : CustomCardModel(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/fever.png";

    protected override bool ShouldGlowGoldInternal =>
        CombatState?.HittableEnemies.Any(e => e.HasPower<WeakPower>()) ?? false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Multiplier", 3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromPower<PoisonPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        Creature target = cardPlay.Target;

        var poison = DynamicVars["Multiplier"].IntValue * target.GetPowerAmount<WeakPower>();
        if (poison > 0)
        {
            await PowerCmd.Apply<PoisonPower>(choiceContext, target, poison, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}
