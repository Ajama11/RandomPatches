using System.Diagnostics.CodeAnalysis;
using AveMujica.AveMujicaCode.Cards.Rare;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using RandomPatches.RandomPatchesCode.Powers;

namespace RandomPatches.RandomPatchesCode.Patches.ModdedReworks.AveMujica;

[HarmonyPatch(typeof(AleaIactaEst))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class AleaIactaEstPatches
{
    [HarmonyPatch("OnPlay")]
    [HarmonyPrefix]
    private static bool OnPlayPrefix(AleaIactaEst __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay play)
    {
        __result = MyOnPlay(__instance, choiceContext, play);
        return false;
    }

    private static async Task MyOnPlay(AleaIactaEst card, PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.ApplySelf<StrengthPower>(choiceContext, card);
        
        await PowerCmd.Apply<AveMujicaAleaIactaEstPower>(choiceContext,
            card.Owner.Creature, 1,
            card.Owner.Creature, card);
    }
}