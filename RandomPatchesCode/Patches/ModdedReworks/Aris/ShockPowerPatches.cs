using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using StS2Aris.StS2ArisCode.Powers;

namespace RandomPatches.RandomPatchesCode.Patches.ModdedReworks.Aris;

[HarmonyPatch]
[SuppressMessage("ReSharper", "RedundantAssignment")]
public static class ShockPowerPatches
{
    [HarmonyPatch(typeof(PowerModel), nameof(PowerModel.InstanceType), MethodType.Getter)]
    [HarmonyPostfix]
    private static void InstanceTypePostfix(PowerModel __instance, ref PowerInstanceType __result)
    {
        if (__instance is ShockPower) __result = PowerInstanceType.InstancedPerApplier;
    }
    
    [HarmonyPatch(typeof(ShockPower), "AfterAttack")]
    [HarmonyPrefix]
    private static bool AfterAttackPrefix(ShockPower __instance, ref Task __result, PlayerChoiceContext choiceContext, AttackCommand command)
    {
        __result = MyAfterAttack(__instance, choiceContext, command);
        return false;
    }

    private static async Task MyAfterAttack(ShockPower power, PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (power.Owner.IsDead || command.Attacker == null || command.Attacker != power.Applier || !command.DamageProps.IsPoweredAttack())
        {
            return;
        }

        int triggers = command.Results
            .SelectMany(static results => results)
            .Count(result => result.Receiver == power.Owner);
        if (triggers <= 0) return;

        var combatState = power.Owner.CombatState;
        if (combatState == null) return;

        for (int i = 0; i < triggers && power is { Amount: > 0, Owner.IsDead: false }; i++)
        {
            power.Flash();

            await CreatureCmd.Damage(choiceContext, power.Owner, power.Amount, DamageProps.nonCardHpLoss, power.Applier ?? power.Owner);
            
            if (!power.Owner.HasPower<ElectromagneticInductionPower>())
                await PowerCmd.Decrement(power);
        }
    }
}