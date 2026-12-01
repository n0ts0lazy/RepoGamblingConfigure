using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

internal static class WheelDeathPatch
{
	private static readonly FieldInfo IsDisabledField = AccessTools.Field(typeof(PlayerAvatar), "isDisabled") ?? throw new MissingFieldException(typeof(PlayerAvatar).FullName, "isDisabled");

	private static readonly PropertyInfo GamblingInstance = AccessTools.Property(typeof(global::REPOGambling.REPOGambling), "Instance") ?? throw new MissingMemberException(typeof(global::REPOGambling.REPOGambling).FullName, "Instance");

	private static readonly MethodInfo DelayedDeath = AccessTools.Method(typeof(EnvironmentPlacementPatch), "DelayedDeath", new Type[3]
	{
		typeof(PlayerAvatar),
		typeof(int),
		typeof(float)
	}) ?? throw new MissingMethodException(typeof(EnvironmentPlacementPatch).FullName, "DelayedDeath");

	internal static void AnnounceAndKill(PlayerAvatar avatar)
	{
		if (avatar == null)
		{
			return;
		}
		object value = IsDisabledField.GetValue(avatar);
		if (value is bool && (bool)value)
		{
			return;
		}
		ChatManager chatManager = ChatManager.instance ?? throw new InvalidOperationException("ChatManager was unavailable for wheel death.");
		global::REPOGambling.REPOGambling rEPOGambling = (GamblingInstance.GetValue(null) as global::REPOGambling.REPOGambling) ?? throw new InvalidOperationException("REPOGambling instance was unavailable for wheel death.");
		if (rEPOGambling.deathLines == null || rEPOGambling.deathLines.Count == 0)
		{
			throw new InvalidOperationException("REPOGambling death lines were unavailable.");
		}
		string text = rEPOGambling.deathLines[UnityEngine.Random.Range(0, rEPOGambling.deathLines.Count)];
		try
		{
			chatManager.PossessChatScheduleStart(-1);
			chatManager.PossessChat(ChatManager.PossessChatID.SelfDestruct, text, 2f, Color.red, 0f, sendInTaxmanChat: true, 2);
			chatManager.PossessChatScheduleEnd();
			if (!(DelayedDeath.Invoke(null, new object[3] { avatar, text.Length, 2f }) is IEnumerator routine))
			{
				throw new InvalidOperationException("Wheel death coroutine was unavailable.");
			}
			rEPOGambling.StartCoroutine(routine);
			UpgradeDropConfig.LogDetailed("Sunstone wheel death voice line played and original delayed death scheduled.");
		}
		catch (Exception arg)
		{
			RepoGamblingConfigurePlugin.Logger.LogError($"Wheel death failed: {arg}");
			throw;
		}
	}
}
