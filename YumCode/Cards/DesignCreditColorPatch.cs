using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Nodes.HoverTips;

namespace Yum.YumCode.Cards;

// Gives designer credits a dark purple background, so they read as a side note and not as a rule.
// The game only offers two tip colors (normal and debuff), hence the patch.
[HarmonyPatch(typeof(NHoverTipSet), nameof(NHoverTipSet.Init))]
public static class DesignCreditColorPatch
{
    private static ShaderMaterial? _material;

    private static void Postfix(NHoverTipSet __instance)
    {
        foreach (Node tip in __instance._textHoverTipContainer.GetChildren())
        {
            // Tip nodes keep no link to the IHoverTip they were built from, so the title identifies them.
            if (tip.GetNodeOrNull<MegaLabel>("%Title")?.Text == DesignCredit.Title
                && tip.GetNodeOrNull<CanvasItem>("%Bg") is { } background)
            {
                background.Material = _material ??= CreateMaterial();
            }
        }
    }

    private static ShaderMaterial CreateMaterial()
    {
        // Duplicated because the original is shared by every debuff tip.
        ShaderMaterial material = (ShaderMaterial)PreloadManager.Cache
            .GetMaterial("res://materials/ui/hover_tip_debuff.tres").Duplicate();
        material.SetShaderParameter("h", 0.23f);
        material.SetShaderParameter("s", 2.2f);
        material.SetShaderParameter("v", 0.7f);
        return material;
    }
}
