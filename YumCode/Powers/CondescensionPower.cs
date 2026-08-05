using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Yum.YumCode.Powers;

public sealed class CondescensionPower : CustomPowerModel
{
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/condescension_power.png";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // Instanced so that casting Condescension more than once in a turn doesn't merge into one power
    // instance and lose track of an earlier cast's card (each cast owns its own GeneratedCard).
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Finesse>()];

    public CardModel? GeneratedCard { get; private set; }

    public void SetGeneratedCard(CardModel card)
    {
        AssertMutable();
        GeneratedCard = card;
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (Owner.Player != player)
        {
            return;
        }

        if (GeneratedCard != null && GeneratedCard.Pile is not { Type: PileType.Hand })
        {
            await CardPileCmd.Add(GeneratedCard, PileType.Hand);
        }

        await PowerCmd.Remove(this);
    }
}
