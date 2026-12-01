using HarmonyLib;
using REPOGambling;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(WheelMachineRPCHandler), "RPC_ApplyUpgrade")]
internal static class RpcApplyUpgradePatch
{
	private static bool Prefix(int upgradeIndex, string steamID)
	{
		return upgradeIndex < 8 || !UpgradeDropConfig.Apply(upgradeIndex, steamID);
	}
}
