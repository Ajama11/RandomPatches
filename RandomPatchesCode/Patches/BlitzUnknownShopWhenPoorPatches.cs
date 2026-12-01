using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace RandomPatches.RandomPatchesCode.Patches;

[HarmonyPatch]
public static class BlitzUnknownShopWhenPoorPatches
{
    [HarmonyPatch(typeof(MerchantRoom), nameof(MerchantRoom.EnterInternal), MethodType.Async)]
    [HarmonyTranspiler]
    private static List<CodeInstruction> VisualsTranspiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo areWePoorAndUnknown = typeof(BlitzUnknownShopWhenPoorPatches).Method(nameof(AreWePoorAndUnknown));
        
        Label successLabel = generator.DefineLabel();
        
        CodeMatcher matcher = new CodeMatcher(instructions)
            .MatchStartForward([
                new CodeMatch(OpCodes.Ldarg_0),  // 0: starts at IL_0043
                new CodeMatch(OpCodes.Ldfld),    // 1: runState
                new CodeMatch(OpCodes.Brfalse),  // 2: to IL_0132
                
                new CodeMatch(OpCodes.Ldarg_0),  // 3: 
                new CodeMatch(OpCodes.Ldfld),    // 4: runState
                new CodeMatch(OpCodes.Callvirt), // 5: get_GameMode()
                new CodeMatch(OpCodes.Ldc_I4_4), // 6: GameMode.Blitz
                new CodeMatch(OpCodes.Bne_Un),   // 7: !=, to IL_0132
                
                new CodeMatch(OpCodes.Call),     // 8: Success: TestMode.IsOn
            ])
            .ThrowIfInvalid("BlitzUnknownShopWhenPoorPatch VisualsTranspiler could not find the correct position");

        var runState = matcher.InstructionAt(1).operand;
        matcher.InstructionAt(8).labels.Add(successLabel);

        matcher.Advance(3) // In between Brfalse and Ldarg_0
            .Insert([
                new CodeInstruction(OpCodes.Ldarg_0), // Load this
                new CodeInstruction(OpCodes.Ldfld, runState), // Load runState
                new CodeInstruction(OpCodes.Call, areWePoorAndUnknown),
                new CodeInstruction(OpCodes.Brtrue, successLabel), // to success
            ]);
        
        return matcher.InstructionEnumeration().ToList();
    }
    
    [HarmonyPatch(typeof(MerchantSynchronizer), nameof(MerchantSynchronizer.OnMerchantEntered))]
    [HarmonyTranspiler]
    private static List<CodeInstruction> InventoryTranspiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        MethodInfo areWePoorAndUnknownPlayer = typeof(BlitzUnknownShopWhenPoorPatches).Method(nameof(AreWePoorAndUnknownPlayer));
        
        Label successLabel = generator.DefineLabel();
        
        CodeMatcher matcher = new CodeMatcher(instructions)
            .MatchStartForward([
                new CodeMatch(OpCodes.Ldloc_1), // 0: IL_003e, V_1 player
                new CodeMatch(OpCodes.Callvirt),// 1: get_RunState()
                new CodeMatch(OpCodes.Callvirt),// 2: get_GameMode()
                new CodeMatch(OpCodes.Ldc_I4_4),// 3: GameMode.Blitz
                new CodeMatch(OpCodes.Bne_Un_S),// 4: Go to 9: CreateNormal
                new CodeMatch(OpCodes.Ldloc_1), // 5: V_1 player, destination
                new CodeMatch(OpCodes.Call),    // 6: CreateForBlitzMerchant
                new CodeMatch(OpCodes.Stloc_2), // 7: Store in V_2
                new CodeMatch(OpCodes.Br_S),    // 8: Go to IL_005c
                
                new CodeMatch(OpCodes.Ldloc_1), // 9: V_1 player CreateNormal 
                new CodeMatch(OpCodes.Call),    // 10: CreateForNormalMerchant
                new CodeMatch(OpCodes.Stloc_2), // 11: Store in V_2
            ])
            .ThrowIfInvalid("BlitzUnknownShopWhenPoorPatch InventoryTranspiler could not find the correct position");
        
        matcher.InstructionAt(5).labels.Add(successLabel);

        matcher.Insert([
                new CodeInstruction(OpCodes.Ldloc_1), // Load V_1 player
                new CodeInstruction(OpCodes.Call, areWePoorAndUnknownPlayer),
                new CodeInstruction(OpCodes.Brtrue, successLabel), // to success
            ]);
        
        return matcher.InstructionEnumeration().ToList();
    }

    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.Setup))]
    [HarmonyPostfix]
    private static void SetupPostfix(MerchantInventory __instance)
    {
        __instance.BlitzChoicesRemaining = MerchantInventory._defaultBlitzChoices;
    }
    
    private static bool AreWePoorAndUnknown(IRunState runState)
    {
        return runState.CurrentMapPoint?.PointType == MapPointType.Unknown &&
               runState.Players.Sum(player => player.Gold) < 150 * runState.Players.Count;
    }

    private static bool AreWePoorAndUnknownPlayer(Player player)
    {
        return AreWePoorAndUnknown(player.RunState);
    }
}