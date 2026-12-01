using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[BepInPlugin("nezzy.RepoGamblingConfigure", "REPO Gambling Configure", "0.1.0")]
[BepInDependency("DirtyGames.REPOGambling", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("nickklmao.menulib", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("nickklmao.repoconfig", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("REPOLib", BepInDependency.DependencyFlags.HardDependency)]
public class RepoGamblingConfigurePlugin : BaseUnityPlugin
{
	internal static RepoGamblingConfigurePlugin Instance { get; private set; }

	internal new static ManualLogSource Logger => Instance._logger;

	private ManualLogSource _logger => base.Logger;

	private void Awake()
	{
		Instance = this;
		base.gameObject.transform.parent = null;
		base.gameObject.hideFlags = HideFlags.HideAndDontSave;
		new Harmony(base.Info.Metadata.GUID).PatchAll();
		Logger.LogInfo($"{base.Info.Metadata.GUID} v{base.Info.Metadata.Version} loaded.");
	}

	private void Start()
	{
		UpgradeDropConfig.Bind(base.Config);
	}
}
