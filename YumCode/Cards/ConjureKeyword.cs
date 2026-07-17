using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Yum.YumCode.Cards;

// Custom "Conjure" keyword: shared hover tip for cards/tokens that use CastTokenCardModel.
public static class ConjureKeyword
{
    // Built per-card (not cached) since the description references {energyPrefix:energyIcons(1)},
    // which normally only CardModel.GetDescriptionForPile adds automatically for a card's own text.
    public static IHoverTip GetHoverTip(CardModel card)
    {
        LocString description = new LocString("static_hover_tips", "CONJURE.description");
        description.Add("energyPrefix", EnergyIconHelper.GetPrefix(card));
        return new HoverTip(new LocString("static_hover_tips", "CONJURE.title"), description);
    }
}
