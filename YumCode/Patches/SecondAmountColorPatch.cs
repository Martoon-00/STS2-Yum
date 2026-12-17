using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Yum.YumCode.Patches;

// Tells the two numbers on a power icon apart. BaseLib draws the second one as a copy of the first and has no
// setting for its color. Other mods' powers are left alone.
[HarmonyPatch(typeof(NPower), nameof(NPower.RefreshAmount))]
public static class SecondAmountColorPatch
{
    // Runs last because BaseLib creates the label in its own postfix of the same method.
    [HarmonyPriority(Priority.Last)]
    private static void Postfix(NPower __instance)
    {
        if (__instance._model is IHasSecondAmount power
            && power.GetType().Assembly == typeof(SecondAmountColorPatch).Assembly
            && __instance.GetNodeOrNull<MegaLabel>("Amount2Label") is { } label)
        {
            label.AddThemeColorOverride(ThemeConstants.Label.FontColor, StsColors.blue);
        }
    }
}
