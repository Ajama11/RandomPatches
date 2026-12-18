using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(Speedster))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class SpeedsterPatches
{
    [HarmonyPatch(MethodType.Constructor)]
    private static void Postfix(Speedster __instance)
    {
        AccessTools.Field(typeof (CardModel), "<CanonicalEnergyCost>k__BackingField").SetValue(__instance, 1);
    }
}