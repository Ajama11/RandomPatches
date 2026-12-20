using System.Diagnostics.CodeAnalysis;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(HandTrick))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class HandTrickPatches
{
    [HarmonyPatch("OnPlay")]
    [HarmonyPrefix]
    private static bool OnPlayPrefix(HandTrick __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        __result = MyOnPlay(__instance, choiceContext, cardPlay);
        return false;
    }

    private static async Task MyOnPlay(HandTrick card, PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardBlock(card, play);

        var cardToGiveSly = await CommonActions.SelectSingleCard(card,
            card.SelectionScreenPrompt, choiceContext,
            PileType.Hand, c => !c.Keywords.Contains(CardKeyword.Sly));

        cardToGiveSly?.AddKeyword(CardKeyword.Sly);
    }
}