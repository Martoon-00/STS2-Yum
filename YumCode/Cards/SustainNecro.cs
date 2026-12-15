using MegaCrit.Sts2.Core.HoverTips;
using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Yum.YumCode.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class SustainNecro() : CustomCardModel(3, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/sustain_necro.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override bool ShouldGlowRedInternal => FindOfferedCreatures().Any(o => !o.Accepted);

    public CardModel Source { get; private set; } = null!;

    public void SetSource(CardModel source)
    {
        AssertMutable();
        Source = source;
    }

    /// <summary>Creatures currently carrying the Necroficated buff from this casting.</summary>
    public IEnumerable<Creature> FindAffectedCreatures()
    {
        if (CombatState == null)
        {
            return [];
        }

        return CombatState.Players.Select(p => p.Creature)
            .Where(c => ReferenceEquals(c.GetPower<NecroficationPower>()?.Source, Source));
    }

    public readonly record struct OfferedCreature(Creature Creature, bool Accepted);

    /// <summary>
    /// <see cref="FindAffectedCreatures"/> (with <c>Accepted</c> true), plus creatures who haven't played their copy
    /// of Accept necro from this casting yet (still sitting in their Hand/Draw/Discard, <c>Accepted</c> false).
    /// </summary>
    public IEnumerable<OfferedCreature> FindOfferedCreatures()
    {
        if (CombatState == null)
        {
            return [];
        }

        HashSet<Creature> affected = FindAffectedCreatures().ToHashSet();

        IEnumerable<Creature> pending = CombatState.Players
            .Where(p => CardPile.GetCards(p, PileType.Hand, PileType.Draw, PileType.Discard)
                .OfType<AcceptNecro>()
                .Any(c => ReferenceEquals(c.Source, Source)))
            .Select(p => p.Creature)
            .Where(c => !affected.Contains(c));

        return affected.Select(c => new OfferedCreature(c, true))
            .Concat(pending.Select(c => new OfferedCreature(c, false)));
    }

    protected override void AddExtraArgsToDescription(LocString description)
    {
        List<OfferedCreature> offered = FindOfferedCreatures().ToList();
        string names = string.Join(", ", offered
            .Select(o => o.Accepted ? o.Creature.Name : $"{o.Creature.Name} (?)"));
        description.Add("TargetsName", names);
        // False in the hover-tip preview shown on Necrofication (no real casting to point at yet).
        description.Add("HasTargets", offered.Count > 0);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);

        foreach (Creature creature in FindAffectedCreatures())
        {
            await PowerCmd.Apply<NecroficationPower>(choiceContext, creature, 1m, Owner.Creature, this);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        await ExhaustIfNoLongerOffered(choiceContext);
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card is not AcceptNecro acceptNecro || !ReferenceEquals(acceptNecro.Source, Source))
        {
            return;
        }

        await ExhaustIfNoLongerOffered(choiceContext);
    }

    public async Task ExhaustIfNoLongerOffered(PlayerChoiceContext choiceContext)
    {
        if (Pile?.Type == PileType.Exhaust || FindOfferedCreatures().Any())
        {
            return;
        }

        await CardCmd.Exhaust(choiceContext, this);
    }
}
