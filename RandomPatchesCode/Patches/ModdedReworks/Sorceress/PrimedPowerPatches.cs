using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TheSorceressMod.TheSorceressModCode.Cards.Multiplayer;
using TheSorceressMod.TheSorceressModCode.Powers;

namespace RandomPatches.RandomPatchesCode.Patches.ModdedReworks.Sorceress;

[HarmonyPatch]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class PrimedPowerPatches
{
    [HarmonyPatch(typeof(PowerModel), nameof(PowerModel.InstanceType), MethodType.Getter)]
    [HarmonyPostfix]
    private static void InstanceTypePostfix(PowerModel __instance, ref PowerInstanceType __result)
    {
        if (__instance is PrimedPower or DetonatorPower) __result = PowerInstanceType.InstancedPerApplier;
    }
    
    [HarmonyPatch(typeof(PrimedPower), nameof(PrimedPower.BeforeAttack))]
    [HarmonyPrefix]
    private static bool BeforeAttackPrefix(PrimedPower __instance, ref Task __result, AttackCommand command)
    {
        if (__instance.Applier != null && command.CardPlay?.Player.Creature != __instance.Applier)
        {
            __result = Task.CompletedTask;
            return false;
        }

        return true;
    }
    
    [HarmonyPatch(typeof(PrimedPower), nameof(PrimedPower.AfterAttack))]
    [HarmonyPrefix]
    private static bool AfterAttackPrefix(PrimedPower __instance, ref Task __result, AttackCommand command)
    {
        if (__instance.Applier != null && command.CardPlay?.Player.Creature != __instance.Applier)
        {
            __result = Task.CompletedTask;
            return false;
        }

        return true;
    }

    [HarmonyPatch(typeof(PrimedPower), nameof(PrimedPower.ModifyDamageAdditive))]
    [HarmonyPrefix]
    private static bool ModifyDamageAdditivePrefix(PrimedPower __instance, ref decimal __result, Creature? dealer, CardPlay? cardPlay)
    {
        Creature? creature = cardPlay?.Player.Creature ?? dealer;
        
        if (creature == __instance.Applier) return true;
        
        __result = 0;
        return false;
    }

    [HarmonyPatch(typeof(PrimedPower), "TriggerDetonator")]
    [HarmonyPrefix]
    private static bool TriggerDetonatorPrefix(PrimedPower __instance, ref Task __result, PlayerChoiceContext choiceContext)
    {
        __result = MyTriggerDetonator(__instance, choiceContext);
        return false;
    }
    
    private static async Task MyTriggerDetonator(PrimedPower power, PlayerChoiceContext choiceContext)
    {
        DetonatorPower? detonator = power.Owner.GetPower<DetonatorPower>();
        if (detonator != null)
        {
            detonator.TriggerFlash();
            await PowerCmd.Apply<PrimedPower>(choiceContext, power.Owner, detonator.Amount, detonator.Applier, null);
            await PowerCmd.Remove(detonator);
        }
    }
    
    [HarmonyPatch(typeof(DetonatorPower), nameof(DetonatorPower.AfterAttack))]
    [HarmonyPrefix]
    private static bool DetonatorAfterAttackPrefix(PrimedPower __instance, ref Task __result, PlayerChoiceContext choiceContext, AttackCommand command)
    {
        __result = MyDetonatorAfterAttack(__instance, choiceContext, command);
        return false;
    }
    
    private static async Task MyDetonatorAfterAttack(PrimedPower power, PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (!power.Owner.HasPower<PrimedPower>() && command.Attacker!.IsPlayer)
        {
            await PowerCmd.Apply<PrimedPower>(choiceContext, power.Owner, power.Amount, power.Applier, null);
            await PowerCmd.Remove(power);
        }
    }
    
    // I'm not pulling out the publicizer or reflection to make this hardcoded Power work, to the Banished rarity with ye!
    [HarmonyPatch(typeof(PersistentPrime), MethodType.Constructor)]
    private static void Postfix(PersistentPrime __instance)
    {
        AccessTools.Field(typeof (CardModel), "<Rarity>k__BackingField").SetValue(__instance, CardRarity.Event);
    }
}