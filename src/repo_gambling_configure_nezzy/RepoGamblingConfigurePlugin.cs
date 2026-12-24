using BepInEx;
using BepInEx.Logging;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[BepInPlugin("nezzy.RepoGamblingConfigureRC", "REPO Gambling Configure", "0.3.1")]
[BepInDependency("DirtyGames.REPOGambling", "1.8.2")]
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
	}

	private void Start()
	{
		// Wait for other plugins to register upgrades before binding the pool.
		var harmony = new Harmony(Info.Metadata.GUID);
		try
		{
			UpgradeDropConfig.Bind(Config);
			MonsterVoiceConfig.Bind(Config);
			MysteryShopRewardConfig.Bind(Config);
			LevelConfig.Initialize(Config);
			var gambling = (REPOGambling.REPOGambling)Chainloader.PluginInfos["DirtyGames.REPOGambling"].Instance;
			harmony.PatchAll(typeof(RepoGamblingConfigurePlugin).Assembly);
			UpgradeDropRollTranspiler.LogPatchCounts();
			MysteryPrizePatch.RegisterOutcomes(gambling.prizeEntries);
		}
		catch (System.Exception error)
		{
			Logger.LogError($"Configure startup failed. Removing Configure patches. {error}");
			harmony.UnpatchSelf();
			return;
		}
		Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} loaded.");
	}
}
