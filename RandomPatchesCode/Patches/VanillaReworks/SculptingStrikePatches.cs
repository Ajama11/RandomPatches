using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(SculptingStrike))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public class SculptingStrikePatches
{
    [HarmonyPatch("get_CanonicalVars")]
    [HarmonyPrefix]
    private static bool CanonicalVarsPrefix(SculptingStrike __instance, ref IEnumerable<DynamicVar> __result)
    {
        __result =
        [
            new DamageVar(9, DamageProps.card),
            new CardsVar(2)
        ];
        return false;
    }
}