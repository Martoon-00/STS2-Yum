using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Yum.YumCode.Cards;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Enchantments;

public sealed class SustainNecroOsty : CustomEnchantmentModel
{
    protected override string? CustomIconPath => $"{MainFile.ResPath}/images/enchantments/sustain_necro_osty.png";

    public override bool HasExtraCardText => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<OstyReinforcementsPower>()];

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        await OstyCmd.Summon(choiceContext, Card.Owner, Amount, Card);

        foreach (Creature creature in ((SustainNecro)Card).FindAffectedCreatures())
        {
            (await PowerCmd.Apply<OstyReinforcementsPower>(choiceContext, creature, 1m, Card.Owner.Creature, Card))
                ?.SetSourceCard(Card);
        }
    }
}
