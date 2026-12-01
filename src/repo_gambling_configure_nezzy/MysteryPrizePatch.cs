using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using REPOGambling;
using UnityEngine;
using Random = UnityEngine.Random;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch))]
internal static class MysteryPrizePatch
{
    private enum Outcome { Grenades, Monster, Upgrade, ShopItem, Cash, Death }

    private sealed class AssignedPrize : PrizeEntry
    {
        internal readonly Outcome Result;

        internal AssignedPrize(string name, float angle, Outcome result) : base(name, angle, 0f)
        {
            Result = result;
        }
    }

    private const string MysteryPrize = "Mystery Prize";
    private static readonly Dictionary<PrizeEntry, AssignedPrize[]> Outcomes = new();
    private static class WheelAudio
    {
        internal static readonly Action<GamblingSound, Transform> Play =
            AccessTools.MethodDelegate<Action<GamblingSound, Transform>>(
                AccessTools.Method(typeof(EnvironmentPlacementPatch), "PlayWheelSound"));
    }

    internal static void RegisterOutcomes(List<PrizeEntry> prizes)
    {
        Outcome[] outcomes = (Outcome[])Enum.GetValues(typeof(Outcome));
        foreach (PrizeEntry prize in prizes.Where(p => p.name == MysteryPrize).ToArray())
        {
            // RPC_SpinWheel already carries a prize name. Zero-weight entries let
            // it carry the host's choice without changing the wheel's odds or angle.
            var assigned = new AssignedPrize[outcomes.Length];
            foreach (Outcome outcome in outcomes)
            {
                var entry = new AssignedPrize($"Mystery Prize (Configure RC {Outcomes.Count}/{outcome})", prize.angle, outcome);
                assigned[(int)outcome] = entry;
                prizes.Add(entry);
            }
            Outcomes.Add(prize, assigned);
        }
    }

    [HarmonyTranspiler]
    [HarmonyPatch("SpinWheel")]
    private static IEnumerable<CodeInstruction> RollBeforeDispatch(IEnumerable<CodeInstruction> instructions)
    {
        var code = instructions.ToList();
        var isMultiplayer = AccessTools.Method(typeof(SemiFunc), nameof(SemiFunc.IsMultiplayer));
        var nameField = AccessTools.Field(typeof(PrizeEntry), nameof(PrizeEntry.name));
        int dispatch = code.FindLastIndex(instruction => instruction.Calls(isMultiplayer));
        int nameLoad = code.FindIndex(dispatch + 1, instruction => instruction.LoadsField(nameField));
        if (dispatch < 0 || nameLoad <= dispatch || code[nameLoad - 1].opcode != OpCodes.Ldloc_S)
            throw new InvalidOperationException("Could not locate the REPOGambling wheel prize before dispatch.");

        var prizeLocal = code[nameLoad - 1].operand;
        code.InsertRange(dispatch, new[]
        {
            new CodeInstruction(OpCodes.Ldloc_S, prizeLocal).MoveLabelsFrom(code[dispatch]),
            new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MysteryPrizePatch), nameof(AssignOutcome))),
            new CodeInstruction(OpCodes.Stloc_S, prizeLocal)
        });
        return code;
    }

    private static PrizeEntry AssignOutcome(PrizeEntry prize)
    {
        if (prize == null || !SemiFunc.IsMasterClientOrSingleplayer() ||
            !Outcomes.TryGetValue(prize, out AssignedPrize[] assigned))
            return prize;

        Outcome outcome = RollOutcome();
        UpgradeDropConfig.LogDetailed($"Mystery Prize host selected {outcome}.");
        return assigned[(int)outcome];
    }

    private static Outcome RollOutcome()
    {
        if (UpgradeDropConfig.IncludeMysteryDeath.ActiveValue() && Random.Range(0, 4) == 0)
            return Outcome.Death;

        return Random.Range(0, 3) switch
        {
            0 => UpgradeDropConfig.IncludeMysteryMonster.ActiveValue() && Random.value >= 0.5f
                ? Outcome.Monster : Outcome.Grenades,
            1 => Random.value < 0.5f ? Outcome.Upgrade : Outcome.ShopItem,
            _ => Outcome.Cash
        };
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(EnvironmentPlacementPatch.HandleWheelPrize))]
    private static bool ApplyAssignedOutcome(ref PrizeEntry prize, Transform parent, PlayerAvatar avatar)
    {
        if (prize is not AssignedPrize assigned)
            return true;

        if (assigned.Result is Outcome.Death or Outcome.Upgrade)
        {
            // Let the original player-specific branches target the spinner,
            // including the RC's existing upgrade-pool transpiler.
            string name = assigned.Result == Outcome.Death ? "Death" : "Upgrade";
            prize = new PrizeEntry(name, assigned.angle, 0f);
            return true;
        }

        prize = new PrizeEntry(MysteryPrize, assigned.angle, 0f);
        bool host = SemiFunc.IsMasterClientOrSingleplayer();
        switch (assigned.Result)
        {
            case Outcome.Grenades:
                if (host)
                {
                    MysteryPrizeHazards.SpawnGrenades(parent);
                    WheelAudio.Play(GamblingSound.Death, parent);
                }
                MysteryPrizeHazards.AnnounceGrenades(avatar);
                break;
            case Outcome.Monster:
                if (host)
                    MysteryPrizeHazards.AwardMonster(parent, avatar);
                break;
            case Outcome.ShopItem:
                if (host)
                {
                    Item item = MysteryShopItemPatch.AwardItem();
                    if (item != null)
                        MysteryPrizeMessageRelay.Deliver(parent, avatar, MysteryPrizeMessageRelay.Message.Item, item.name);
                }
                break;
            case Outcome.Cash:
                if (host)
                {
                    WheelCashPayoutPatch.AwardMysteryCash();
                    WheelAudio.Play(GamblingSound.Win, parent);
                }
                WheelCashPayoutPatch.AnnounceCash(avatar);
                break;
        }
        return false;
    }
}
