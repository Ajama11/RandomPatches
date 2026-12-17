using System.Diagnostics.CodeAnalysis;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using RandomPatches.RandomPatchesCode.Powers;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch(typeof(FightMe))]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class FightMePatches
{
    [HarmonyPatch("OnPlay")]
    [HarmonyPrefix]
    private static bool OnPlayPrefix(FightMe __instance, ref Task __result, PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        __result = MyOnPlay(__instance, choiceContext, cardPlay);
        return false;
    }

    private static async Task MyOnPlay(FightMe card, PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CommonActions.CardAttack(card, play,
                card.DynamicVars.HitCount.IntValue,
                vfx: VfxCmd.bluntPath,
                tmpSfx: TmpSfx.heavyAttack)
            .Execute(choiceContext);

        await CommonActions.ApplySelf<StrengthPower>(choiceContext, card);

        if (play.Target == null) return;
        
        await PowerCmd.Apply<ProvokingPower>(choiceContext,
            card.Owner.Creature, card.DynamicVars["EnemyStrength"].BaseValue,
            play.Target, card);
    }
}