using BaseLib.Abstracts;
using BaseLib.Hooks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Yum.YumCode.Powers;

public sealed class ThirdHandPower : CustomPowerModel, IMaxHandSizeModifier
{
    // Brings the default hand of 10 to 18 cards; a larger hand gets too cramped on screen.
    private const int MaxAmount = 8;

    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/third_hand_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public int ModifyMaxHandSize(Player player, int currentMaxHandSize) =>
        player == Owner.Player ? currentMaxHandSize + Amount : currentMaxHandSize;

    // Capping the stack itself keeps the number on the icon equal to the actual bonus.
    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower, Creature target, decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        modifiedAmount = amount;
        if (canonicalPower is not ThirdHandPower || target != Owner || Amount + amount <= MaxAmount)
        {
            return false;
        }

        modifiedAmount = MaxAmount - Amount;
        return true;
    }
}
