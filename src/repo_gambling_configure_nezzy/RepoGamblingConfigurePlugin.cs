using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[BepInPlugin("nezzy.RepoGamblingConfigure", "REPO Gambling Configure", "0.1.0")]
[BepInDependency(/*Could not decode attribute arguments.*/)]
[BepInDependency(/*Could not decode attribute arguments.*/)]
[BepInDependency(/*Could not decode attribute arguments.*/)]
[BepInDependency(/*Could not decode attribute arguments.*/)]
public class RepoGamblingConfigurePlugin : BaseUnityPlugin
{
	internal static RepoGamblingConfigurePlugin Instance { get; private set; }

	internal static ManualLogSource Logger => Instance._logger;

	private ManualLogSource _logger => ((BaseUnityPlugin)this).Logger;

	private void Awake()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		((Component)this).gameObject.transform.parent = null;
		((Object)((Component)this).gameObject).hideFlags = (HideFlags)61;
		new Harmony(((BaseUnityPlugin)this).Info.Metadata.GUID).PatchAll();
		Logger.LogInfo((object)$"{((BaseUnityPlugin)this).Info.Metadata.GUID} v{((BaseUnityPlugin)this).Info.Metadata.Version} loaded.");
	}

	private void Start()
	{
		UpgradeDropConfig.Bind(((BaseUnityPlugin)this).Config);
	}
}
