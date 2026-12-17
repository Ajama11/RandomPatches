using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using RandomPatches.RandomPatchesCode.Extensions;

namespace RandomPatches.RandomPatchesCode.Patches.VanillaReworks;

[HarmonyPatch]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class FishingRodPatches
{
    [HarmonyPatch(typeof(FishingRod), "get_CanonicalVars")]
    [HarmonyPrefix]
    private static bool CanonicalVarsPrefix(FishingRod __instance, ref IEnumerable<DynamicVar> __result)
    {
        __result =
        [
            new DynamicVar("Combats", 3),
            new RepeatVar(3)
        ];
        return false;
    }
    
    [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.BeforeHandDraw))]
    [HarmonyPrefix]
    private static bool BeforeHandDrawPrefix(AbstractModel __instance, ref Task __result, Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (__instance is not FishingRod fishingRod) return true;

        __result = MyBeforeHandDraw(fishingRod, player, choiceContext, combatState);
        return false;
    }

    private static async Task MyBeforeHandDraw(FishingRod fishingRod, Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != fishingRod.Owner) return;
        if (fishingRod.Owner.PlayerCombatState!.TurnNumber > fishingRod.DynamicVars.Repeat.IntValue) return;

        List<CardModel> upgradedCards = fishingRod.Owner.DrawPile
            .Where(card => card.IsUpgraded)
            .ToList();

        if (fishingRod.Owner.PlayerCombatState!.TurnNumber == 1)
        {
            var nonInnateCards = upgradedCards
                .Where(card => !card.Keywords.Contains(CardKeyword.Innate))
                .ToList();
            
            if (nonInnateCards.Count > 0) upgradedCards = nonInnateCards;
        }

        CardModel? card = player.Rng.CombatCardSelection.NextItem(upgradedCards);
        if (card == null) return;

        fishingRod.Flash();

        await CardPileCmd.Add(card, PileType.Hand);
    }
}