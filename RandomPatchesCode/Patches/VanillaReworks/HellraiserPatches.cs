using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class HellraiserPatches
{
    [HarmonyPatch(typeof(HellraiserPower), nameof(HellraiserPower.StackType), MethodType.Getter)]
    [HarmonyPostfix]
    private static void StackTypePostfix(ref PowerStackType __result)
    {
        __result = PowerStackType.Counter;
    }
    
    [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.ModifyHandDraw))]
    [HarmonyPrefix]
    private static bool ModifyHandDrawPrefix(AbstractModel __instance, ref decimal __result, Player player, decimal count)
    {
        if (__instance is not HellraiserPower hellraiser) return true;

        __result = player.Creature == hellraiser.Owner ? hellraiser.Amount + count : count;
        return false;
    }
}