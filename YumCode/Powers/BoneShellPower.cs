using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yum.YumCode.Powers;

public sealed class BoneShellPower : CustomPowerModel
{
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/bone_shell_power.png";
    public override string CustomBigIconPath => $"{MainFile.ResPath}/images/powers/bone_shell_power.png";

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DoomPower>()];

    private Creature? _blockedDealer;
    private decimal _blockedAmount;

    // Mirror what BufferPower does, but also remember who dealt the blocked hit (and how much it
    // would have hit for) so we can hit them back with that much Doom once the shell breaks
    // (Amount reaching 0 during the decrement below).
    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != Owner)
        {
            return amount;
        }

        // Damage previews run this hook too; only a real hit may overwrite what the shell remembers.
        if (timing == DamagePreviewTiming.None)
        {
            _blockedDealer = dealer;
            _blockedAmount = amount;
        }

        return 0m;
    }

    public override async Task AfterModifyingHpLostAfterOsty()
    {
        Creature? dealer = _blockedDealer;
        decimal blockedAmount = _blockedAmount;
        _blockedDealer = null;
        _blockedAmount = 0m;

        bool breaks = Amount <= 1;
        await PowerCmd.Decrement(this);

        if (breaks && dealer != null)
        {
            await PowerCmd.Apply<DoomPower>(new ThrowingPlayerChoiceContext(), dealer, blockedAmount, Owner, null);
        }
    }
}
