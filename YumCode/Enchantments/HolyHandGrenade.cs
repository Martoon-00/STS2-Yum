using System.Linq;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Yum.YumCode.Enchantments;

public sealed class HolyHandGrenade : CustomEnchantmentModel
{
    protected override string? CustomIconPath => $"{MainFile.ResPath}/images/enchantments/holy_hand_grenade.png";

    public override bool HasExtraCardText => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("AllyDamage", 0m),
        new DynamicVar("EnemyDamage", 0m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;

    protected override void OnEnchant()
    {
        Card.AddKeyword(CardKeyword.Ethereal);
    }

    public override void RecalculateValues()
    {
        decimal cardDamage = Card.DynamicVars.Damage.BaseValue;
        DynamicVars["AllyDamage"].BaseValue = cardDamage * 0.5m;
        DynamicVars["EnemyDamage"].BaseValue = cardDamage * 3m;
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card != Card)
        {
            return;
        }

        decimal cardDamage = card.DynamicVars.Damage.BaseValue;

        VfxCmd.PlayOnCreatureCenters(Card.CombatState!.Allies.Concat(Card.CombatState.Enemies), "vfx/vfx_fire_burst");
        await Cmd.CustomScaledWait(0.2f, 0.4f);
        await CreatureCmd.Damage(choiceContext, Card.CombatState.Allies, cardDamage * 0.5m, ValueProp.Unpowered, null, card, null);
        await CreatureCmd.Damage(choiceContext, Card.CombatState.Enemies, cardDamage * 3m, ValueProp.Unpowered, null, card, null);
    }
}
