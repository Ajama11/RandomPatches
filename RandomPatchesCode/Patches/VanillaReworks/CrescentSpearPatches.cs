using System.Diagnostics.CodeAnalysis;
using BaseLib.Extensions;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(CrescentSpear))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class CrescentSpearPatches
{
    [HarmonyPatch("get_CanonicalVars")]
    [HarmonyPostfix]
    private static void CanonicalVarsPostfix(CrescentSpear __instance, ref IEnumerable<DynamicVar> __result)
    {
        __result = [..__result, new StarsVar(1)];
    }
    
    [HarmonyPatch("OnPlay")]
    [HarmonyPrefix]
    private static void OnPlayPrefix(PlayerChoiceContext choiceContext, CardPlay cardPlay, out (PlayerChoiceContext, CardPlay) __state)
    {
        __state = (choiceContext, cardPlay);
    }
    
    [HarmonyPatch("OnPlay")]
    [HarmonyPostfix]
    private static void OnPlayPostfix(CrescentSpear __instance, ref Task __result, (PlayerChoiceContext, CardPlay) __state)
    {
        __result = MyOnPlay(__instance, __result, __state.Item1, __state.Item2);
    }

    private static async Task MyOnPlay(CrescentSpear card, Task original, PlayerChoiceContext choiceContext, CardPlay play)
    {
        await original;
        await PlayerCmd.GainStars(card.DynamicVars.Stars.BaseValue, play.Player);
    }
}