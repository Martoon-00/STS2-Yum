
using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Yum.YumCode.Cards;

namespace Yum.YumCode.Powers;

public sealed class NecroficationPower : CustomPowerModel
{
    public Color HealthBarForecastSegmentColor => new Color("00FFFF");

    public CardModel? Source { get; private set; }

    public void SetSource(CardModel source)
    {
        AssertMutable();
        Source = source;
    }

    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/necrofication_power.png";
    public override string CustomBigIconPath => $"{MainFile.ResPath}/images/powers/necrofication_power.png";

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [];  // TODO

    // Mirror what BufferPower does. Blocks any HP loss regardless of source, including self-inflicted.
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != Owner)
        {
            return amount;
        }

        return 0m;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            await PowerCmd.Decrement(this);
        }
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        await base.AfterRemoved(oldOwner);

        if (!oldOwner.IsDead)
        {
            await CreatureCmd.Kill(oldOwner);

            if (Source != null)
            {
                await PowerCmd.Apply<DemisePower>(new ThrowingPlayerChoiceContext(), Source.Owner.Creature, 9m, oldOwner, Source);
            }
        }
    }

    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        return [new HealthBarForecastSegment(Owner.CurrentHp, HealthBarForecastSegmentColor, HealthBarForecastDirection.FromRight, -999, null, null)];
    }

}