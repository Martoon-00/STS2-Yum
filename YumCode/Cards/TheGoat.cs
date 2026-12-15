using MegaCrit.Sts2.Core.HoverTips;
using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Yum.YumCode.Enchantments;

namespace Yum.YumCode.Cards;

// Colorless card whose effect depends on who plays it, like Nyan.
// Removed from the deck after 5 fights, like Guilty - see AfterCombatEnd/CombatsSeen below.
[Pool(typeof(ColorlessCardPool))]
public sealed class TheGoat() : CustomCardModel(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const int MaxCombats = 5;

    private int _combatsSeen;

    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/the_goat.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon];

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", (decimal)MaxCombats),
        new DynamicVar("RuptureAmount", 4m),
        new DynamicVar("AlliesReaperForm", 2m),
        new DynamicVar("EnemiesReaperForm", 1m),
        new DynamicVar("FocusLoss", 3m),
        new DynamicVar("EvokeTimes", 3m)
    ];

    [SavedProperty]
    public int CombatsSeen
    {
        get => _combatsSeen;
        set
        {
            AssertMutable();
            _combatsSeen = value;
            DynamicVars["Combats"].BaseValue = MaxCombats - _combatsSeen;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Character is Silent)
        {
            await PowerCmd.Apply<RupturePower>(choiceContext, Owner.Creature, DynamicVars["RuptureAmount"].BaseValue, Owner.Creature, this);

            List<CardModel> hand = PileType.Hand.GetPile(Owner).Cards.ToList();
            await CardCmd.Discard(choiceContext, hand);

            foreach (CardModel shiv in await Shiv.CreateInHand(Owner, hand.Count, CombatState!))
            {
                CardCmd.Enchant<Corrupted>(shiv, 1m);
            }
        }
        else if (Owner.Character is Necrobinder)
        {
            await PowerCmd.Apply<ReaperFormPower>(choiceContext, CombatState!.Allies, DynamicVars["AlliesReaperForm"].BaseValue, Owner.Creature, this);
            await PowerCmd.Apply<ReaperFormPower>(choiceContext, CombatState!.Enemies, DynamicVars["EnemiesReaperForm"].BaseValue, Owner.Creature, this);
        }
        else if (Owner.Character is Regent)
        {
            decimal stars = Owner.PlayerCombatState!.Stars;
            await PlayerCmd.GainEnergy(stars, Owner);
            await PlayerCmd.LoseStars(stars, Owner);

            foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards
                .Concat(PileType.Draw.GetPile(Owner).Cards)
                .Concat(PileType.Discard.GetPile(Owner).Cards)
                .Where(c => c is SovereignBlade && c.Enchantment == null)
                .ToList())
            {
                CardCmd.Enchant<HolyHandGrenade>(card, 1m);
            }
        }
        else if (Owner.Character is Ironclad)
        {
            foreach (CardModel card in PileType.Hand.GetPile(Owner).Cards.ToList())
            {
                if (card.Type == CardType.Attack)
                {
                    CardPileAddResult? result = await CardCmd.TransformTo<Bludgeon>(card);
                    if (result?.cardAdded != null)
                    {
                        CardCmd.Upgrade(result.Value.cardAdded);
                    }
                }
                else
                {
                    await CardCmd.Exhaust(choiceContext, card);
                }
            }
        }
        else if (Owner.Character is Defect)
        {
            int orbCount = Owner.PlayerCombatState!.OrbQueue.Orbs.Count;
            int evokeTimes = DynamicVars["EvokeTimes"].IntValue;
            for (int i = 0; i < orbCount; i++)
            {
                // Evoking without dequeuing repeats the orb's effect without consuming it, like Shatter does
                // twice; here we do it EvokeTimes times total, with only the last one removing the orb.
                for (int j = 0; j < evokeTimes - 1; j++)
                {
                    await OrbCmd.EvokeNext(choiceContext, Owner, dequeue: false);
                }

                await OrbCmd.EvokeNext(choiceContext, Owner);
            }

            await PowerCmd.Apply<FocusPower>(choiceContext, Owner.Creature, -DynamicVars["FocusLoss"].BaseValue, Owner.Creature, this);
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (Pile?.Type != PileType.Deck)
        {
            return;
        }

        CombatsSeen++;
        if (CombatsSeen >= MaxCombats && Pile?.Type == PileType.Deck)
        {
            await CardPileCmd.RemoveFromDeck(this);
        }
    }
}
