using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yum.YumCode.Powers;

public sealed class OstyReinforcementsPower : CustomPowerModel
{
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/osty_reinforcements_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [];

    public CardModel? SourceCard { get; private set; }

    public void SetSourceCard(CardModel card)
    {
        AssertMutable();
        SourceCard = card;
    }

    // Whenever this power's Owner (the necroficated ally) hits an enemy, the Applier's Osty and the
    // Owner's own Osty (if present) each pile on for their own current HP.
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || Applier == null || SourceCard == null)
        {
            return;
        }

        foreach (Creature creature in new[] { Applier, Owner })
        {
            Player? ostyOwner = creature.Player ?? creature.PetOwner;
            if (ostyOwner == null || !ostyOwner.IsOstyAlive)
            {
                continue;
            }

            Creature osty = ostyOwner.Osty!;
            for (int i = 0; i < Amount && osty.IsAlive; i++)
            {
                await DamageCmd.Attack(osty.CurrentHp)
                    .FromOsty(osty, SourceCard, null)
                    .Targeting(target)
                    .Execute(choiceContext);
            }
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
