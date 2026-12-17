using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Yum.YumCode.Cards;

[Pool(typeof(RegentCardPool))]
public sealed class Accolade() : CustomCardModel(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/accolade.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override bool ShouldGlowGoldInternal => CombatState != null && GetMinions().Any();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DamagePerMinion", 10m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Timus, HoverTipFactory.FromCard<SovereignBlade>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(CombatState, nameof(CombatState));

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        List<CardModel> minions = GetMinions().ToList();
        foreach (CardModel minion in minions)
        {
            await CardCmd.Exhaust(choiceContext, minion);
        }

        // Not a Forge, which would strengthen the blades the player already has.
        SovereignBlade blade = CombatState.CreateCard<SovereignBlade>(Owner);
        blade.AddDamage(DynamicVars["DamagePerMinion"].BaseValue * minions.Count);
        await CardPileCmd.AddGeneratedCardToCombat(blade, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["DamagePerMinion"].UpgradeValueBy(4m);
    }

    private IEnumerable<CardModel> GetMinions() =>
        new[] { PileType.Hand, PileType.Draw, PileType.Discard }
            .SelectMany(pile => pile.GetPile(Owner).Cards)
            .Where(card => card.Tags.Contains(CardTag.Minion));
}
