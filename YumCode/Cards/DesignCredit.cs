using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Yum.YumCode.Cards;

// Credits a card's original designer via an extra hover tip. More designers will likely show up
// over time as more borrowed/co-designed cards get added - add a new static property per designer.
// Designer nicknames are always given in English/Latin script regardless of language, so a single
// shared localization entry (with a {Designer} placeholder) covers every designer.
public static class DesignCredit
{
    public static IHoverTip Gardoomalion { get; } = For("Gardoomalion");

    private static IHoverTip For(string designerName)
    {
        LocString description = new("static_hover_tips", "DESIGNED_BY.description");
        description.Add("Designer", designerName);
        return new HoverTip(new LocString("static_hover_tips", "DESIGNED_BY.title"), description);
    }
}
