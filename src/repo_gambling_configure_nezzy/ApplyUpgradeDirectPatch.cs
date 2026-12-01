using HarmonyLib;
using REPOGambling;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "ApplyUpgradeDirect")]
internal static class ApplyUpgradeDirectPatch
{
	private static bool Prefix(int upgradeIndex, string steamID)
	{
		return upgradeIndex < 8 || !UpgradeDropConfig.Apply(upgradeIndex, steamID);
	}
}
