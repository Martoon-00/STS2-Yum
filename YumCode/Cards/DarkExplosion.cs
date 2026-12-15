using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Yum.YumCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class DarkExplosion() : CustomCardModel(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    public override string PortraitPath => $"{MainFile.ResPath}/images/card_portraits/dark_explosion.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DoomPower>(18m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [DesignCredit.Martoon, HoverTipFactory.FromPower<DoomPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));
        Creature target = cardPlay.Target;

        await PowerCmd.Apply<DoomPower>(choiceContext, target, DynamicVars.Doom.BaseValue, Owner.Creature, this);

        foreach (PowerModel debuff in target.Powers.Where(p => p.TypeForCurrentAmount == PowerType.Debuff).ToList())
        {
            await PowerCmd.Apply(choiceContext, debuff, target, debuff.Amount, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Doom.UpgradeValueBy(7m);
    }
}
