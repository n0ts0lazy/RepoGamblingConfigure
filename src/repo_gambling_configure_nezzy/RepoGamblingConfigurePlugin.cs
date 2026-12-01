using BepInEx;
using BepInEx.Logging;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[BepInPlugin("nezzy.RepoGamblingConfigureRC", "REPO Gambling Configure", "0.3.0")]
[BepInDependency("DirtyGames.REPOGambling", "1.8.0")]
[BepInDependency("nickklmao.menulib")]
[BepInDependency("nickklmao.repoconfig")]
[BepInDependency("REPOLib")]
public class RepoGamblingConfigurePlugin : BaseUnityPlugin
{
	internal static RepoGamblingConfigurePlugin Instance { get; private set; }

	internal static new ManualLogSource Logger => Instance._logger;

	private ManualLogSource _logger => base.Logger;

	private void Awake()
	{
		Instance = this;
		gameObject.transform.parent = null;
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		new Harmony(Info.Metadata.GUID).PatchAll();
		Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} loaded.");
	}

	private void Start()
	{
		UpgradeDropConfig.Bind(Config);
		MonsterVoiceConfig.Bind(Config);
		MysteryShopRewardConfig.Bind(Config);
		LevelConfig.Initialize(Config);
		var gambling = (REPOGambling.REPOGambling)Chainloader.PluginInfos["DirtyGames.REPOGambling"].Instance;
		MysteryPrizePatch.RegisterOutcomes(gambling.prizeEntries);
		UpgradeDropRollTranspiler.LogPatchCounts();
	}
}
