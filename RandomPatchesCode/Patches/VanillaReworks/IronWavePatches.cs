using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(IronWave))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public class IronWavePatches
{
    [HarmonyPatch("get_CanonicalVars")]
    [HarmonyPrefix]
    private static bool CanonicalVarsPrefix(SculptingStrike __instance, ref IEnumerable<DynamicVar> __result)
    {
        __result =
        [
            new DamageVar(6, DamageProps.card),
            new BlockVar(6, BlockProps.card)
        ];
        return false;
    }
}