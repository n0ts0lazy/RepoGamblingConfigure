using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx.Configuration;
using HarmonyLib;
using REPOGambling;
using GamblingPlugin = REPOGambling.REPOGambling;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch]
internal static class WheelPricePatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(EnvironmentPlacementPatch), "SpinWheel");
        yield return AccessTools.Method(typeof(WheelMachineRPCHandler), nameof(WheelMachineRPCHandler.RPC_SpinWheel));
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        var code = instructions.ToList();
        var costField = AccessTools.Field(typeof(GamblingPlugin), nameof(GamblingPlugin.wheelSpinCost));
        var getter = AccessTools.PropertyGetter(typeof(ConfigEntry<int>), nameof(ConfigEntry<int>.Value));
        int cost = code.FindIndex(instruction => instruction.LoadsField(costField));
        if (cost < 0 || cost + 1 >= code.Count || !code[cost + 1].Calls(getter))
            throw new InvalidOperationException($"Could not locate the wheel price in {original.Name}.");

        code[cost + 1].opcode = OpCodes.Call;
        code[cost + 1].operand = AccessTools.Method(typeof(WheelPricePatch), nameof(GetWheelPrice));
        return code;
    }

    private static int GetWheelPrice(ConfigEntry<int> basePrice)
    {
        return ScalingEnabled ? (int)Math.Min(int.MaxValue, CurrentScale()) : basePrice.Value;
    }

    internal static bool ScalingEnabled =>
        SemiFunc.IsMasterClientOrSingleplayer() && UpgradeDropConfig.ScaleWheelPrice.ActiveValue();

    internal static long CurrentScale()
    {
        return CalculateScale(SemiFunc.RunGetLevelsCompleted(), UpgradeDropConfig.WheelPriceMultiplier.ActiveValue());
    }

    // The displayed run level is completed levels plus one. Prices are in thousands.
    private static long CalculateScale(int levelsCompleted, int multiplier)
    {
        return ((long)Math.Max(0, levelsCompleted) + 1) * multiplier;
    }
}
