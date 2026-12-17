using System.Reflection;
using System.Reflection.Emit;
using BaseLib.Patches.Hooks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Yum.YumCode.Patches;

// BaseLib applies max hand size modifiers to the common draw and add-to-hand code, but some cards work out the
// free space in hand on their own from the unmodified limit. Anointed, for example, would put no Rare cards into
// a hand of 10 even if it can hold more, and Neow's Fury would return nothing from the discard pile.
[HarmonyPatch]
public static class MaxHandSizeInCardsPatch
{
    private static IEnumerable<MethodBase> TargetMethods() =>
    [
        AccessTools.AsyncMoveNext(AccessTools.Method(typeof(Anointed), "OnPlay")),
        AccessTools.AsyncMoveNext(AccessTools.Method(typeof(NeowsFury), "OnPlay")),
    ];

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        MethodInfo limit = AccessTools.PropertyGetter(typeof(CardPile), nameof(CardPile.MaxCardsInHand));
        // OnPlay is async, so its body lives in a state machine that keeps the card in this compiler-generated field.
        FieldInfo card = AccessTools.Field(original.DeclaringType, "<>4__this");

        foreach (CodeInstruction instruction in instructions)
        {
            yield return instruction;
            if (instruction.Calls(limit))
            {
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return new CodeInstruction(OpCodes.Ldfld, card);
                yield return CodeInstruction.Call(typeof(MaxHandSizeInCardsPatch), nameof(ApplyModifiers));
            }
        }
    }

    private static int ApplyModifiers(int baseLimit, CardModel card) =>
        MaxHandSizePatch.GetMaxHandSize(card.Owner, baseLimit);
}
