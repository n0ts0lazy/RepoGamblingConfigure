using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), nameof(EnvironmentPlacementPatch.HandleWheelPrize))]
internal static class WheelCashPayoutPatch
{
    private static readonly string[] CashLines =
    {
        "MONEY! MONEY!! MONEY!!!",
        "I SMELL PENNIES",
        "LETS GOO!!!",
        "YAAAAAAAAAAY!!!!!!!"
    };

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var code = instructions.ToList();
        var getCurrency = AccessTools.Method(typeof(SemiFunc), nameof(SemiFunc.StatGetRunCurrency));
        var setCurrency = AccessTools.Method(typeof(SemiFunc), nameof(SemiFunc.StatSetRunCurrency));
        var resetSpinCount = AccessTools.Method(typeof(EnvironmentPlacementPatch), "ResetSpinCount");
        var addPayout = AccessTools.Method(typeof(WheelCashPayoutPatch), nameof(AddPayout));
        var announceCash = AccessTools.Method(typeof(WheelCashPayoutPatch), nameof(AnnounceCash));
        int mysteryPayouts = 0;
        int jackpots = 0;
        for (int i = code.Count - 3; i >= 3; i--)
        {
            if (!code[i - 3].Calls(getCurrency) || code[i - 1].opcode != OpCodes.Add ||
                !code[i].Calls(setCurrency) || code[i + 1].opcode != OpCodes.Pop)
                continue;

            bool jackpot = code[i + 2].Calls(resetSpinCount);
            bool mysteryCash = code[i - 2].LoadsConstant(4L) || code[i - 2].LoadsConstant(5L);
            if (!jackpot && !mysteryCash)
                continue;

            code[i - 1].opcode = OpCodes.Call;
            code[i - 1].operand = addPayout;
            if (jackpot)
            {
                jackpots++;
                continue;
            }

            // Upstream discards the setter's return value at this pop.
            code.InsertRange(i + 2, new[]
            {
                new CodeInstruction(OpCodes.Ldarg_3),
                new CodeInstruction(OpCodes.Call, announceCash)
            });
            mysteryPayouts++;
        }

        if (mysteryPayouts != 2 || jackpots != 1)
            throw new InvalidOperationException("Could not locate the REPOGambling Jackpot and Mystery cash payouts.");
        return code;
    }

    private static int AddPayout(int balance, int payout)
    {
        long scale = WheelPricePatch.ScalingEnabled ? WheelPricePatch.CurrentScale() : 1L;
        return CalculateBalance(balance, payout, scale);
    }

    private static int CalculateBalance(int balance, int payout, long scale)
    {
        long maxIncrease = (long)int.MaxValue - balance;
        if (payout > 0 && scale > maxIncrease / payout)
            return int.MaxValue;

        return (int)(balance + payout * scale);
    }

    internal static void AwardMysteryCash()
    {
        SemiFunc.StatSetRunCurrency(AddPayout(SemiFunc.StatGetRunCurrency(), 4));
    }

    internal static void AnnounceCash(PlayerAvatar avatar)
    {
        MysteryPrizeVoice.QueueRandom(avatar, "cash", CashLines, Color.yellow);
    }
}
