using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using Yum.YumCode.Cards;

namespace Yum.YumCode.Enchantments;

public sealed class SustainNecroSouls : CustomEnchantmentModel
{
    protected override string? CustomIconPath => $"{MainFile.ResPath}/images/enchantments/sustain_necro_souls.png";

    public override bool HasExtraCardText => true;

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay? cardPlay)
    {
        foreach (Creature creature in ((SustainNecro)Card).FindAffectedCreatures())
        {
            IEnumerable<Soul> souls = Soul.Create(creature.Player!, Amount, Card.CombatState!);
            await CardPileCmd.AddGeneratedCardsToCombat(souls, PileType.Draw, Card.Owner);
        }
    }
}
