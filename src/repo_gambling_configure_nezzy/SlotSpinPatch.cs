using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Photon.Pun;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "SpinAndStop")]
internal static class SlotSpinPatch
{
	private static readonly PropertyInfo GamblingInstance = AccessTools.Property(typeof(global::REPOGambling.REPOGambling), "Instance") ?? throw new MissingMemberException(typeof(global::REPOGambling.REPOGambling).FullName, "Instance");

	private static readonly MethodInfo SmoothSpinRoll = AccessTools.Method(typeof(EnvironmentPlacementPatch), "SmoothSpinRoll", new Type[3]
	{
		typeof(Transform),
		typeof(float),
		typeof(float)
	}) ?? throw new MissingMethodException(typeof(EnvironmentPlacementPatch).FullName, "SmoothSpinRoll");

	private static readonly MethodInfo SpecialPrize = AccessTools.Method(typeof(EnvironmentPlacementPatch), "SpecialPrize", new Type[1] { typeof(Transform) }) ?? throw new MissingMethodException(typeof(EnvironmentPlacementPatch).FullName, "SpecialPrize");

	private static bool Prefix(Transform[] rolls, int[] results, float[] fruitAngles, string[] fruitNames, AudioSource audio, SlotMachineState state, Transform nadeOrigin, ref IEnumerator __result)
	{
		__result = SpinAndStopCompatible(rolls, results, fruitAngles, fruitNames, audio, state, nadeOrigin);
		return false;
	}

	private static IEnumerator SpinAndStopCompatible(Transform[] rolls, int[] results, float[] fruitAngles, string[] fruitNames, AudioSource audio, SlotMachineState state, Transform nadeOrigin)
	{
		global::REPOGambling.REPOGambling gambling = (GamblingInstance.GetValue(null) as global::REPOGambling.REPOGambling) ?? throw new InvalidOperationException("REPOGambling instance was unavailable for slot spin.");
		float elapsed = 0f;
		bool specialCombo = results.Count((int r) => fruitNames[r] == "Cherry") == 1 && results.Count((int r) => fruitNames[r] == "Spade") == 2;
		UpgradeDropConfig.LogDetailed("Sunstone slot spin coroutine started.");
		PlaySlotSound(rolls, audio, gambling, GamblingSound.Spin, 0);
		while (elapsed < 6.38f)
		{
			foreach (Transform transform in rolls)
			{
				if (transform != null)
				{
					float x = UnityEngine.Random.Range(0f, 360f);
					transform.localEulerAngles = new Vector3(x, transform.localEulerAngles.y, transform.localEulerAngles.z);
				}
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
		IEnumerator[] array = new IEnumerator[rolls.Length];
		for (int num2 = 0; num2 < rolls.Length; num2++)
		{
			if (rolls[num2] != null && results[num2] != -1)
			{
				array[num2] = (SmoothSpinRoll.Invoke(null, new object[3]
				{
					rolls[num2],
					fruitAngles[results[num2]],
					0.1f
				}) as IEnumerator) ?? throw new InvalidOperationException("Base SmoothSpinRoll did not return a coroutine.");
			}
		}
		IEnumerator[] array2 = array;
		foreach (IEnumerator enumerator in array2)
		{
			if (enumerator != null)
			{
				gambling.StartCoroutine(enumerator);
			}
		}
		yield return new WaitForSeconds(0.1f);
		bool num3 = results.All((int r) => r == results[0]) && results[0] != -1;
		bool flag = num3 && fruitNames[results[0]] == "7";
		int num4 = Mathf.RoundToInt((num3 ? MatchMultiplier(gambling, fruitNames[results[0]]) : 0f) * (float)gambling.slotBet);
		if (specialCombo)
		{
			SpecialPrize.Invoke(null, new object[1] { nadeOrigin });
		}
		if (num4 > 0)
		{
			SemiFunc.StatSetRunCurrency(SemiFunc.StatGetRunCurrency() + num4);
			if (flag)
			{
				ChatManager.instance.PossessChatScheduleStart(-1);
				ChatManager.instance.PossessChat(ChatManager.PossessChatID.SelfDestruct, $"Jackpot {num4}k from the slots!", 2f, Color.yellow, 0f, sendInTaxmanChat: true, 1);
				ChatManager.instance.PossessChatScheduleEnd();
				PlaySlotSound(rolls, audio, gambling, GamblingSound.Jackpot, 5);
			}
			else
			{
				PlaySlotSound(rolls, audio, gambling, GamblingSound.Win, 3);
			}
		}
		else
		{
			PlaySlotSound(rolls, audio, gambling, GamblingSound.Loss, 4);
		}
		state.IsSpinning = false;
		UpgradeDropConfig.LogDetailed($"Sunstone slot spin completed: payout={num4}, jackpot={flag}, special={specialCombo}.");
	}

	private static float MatchMultiplier(global::REPOGambling.REPOGambling gambling, string fruit)
	{
		return fruit switch
		{
			"7" => gambling.slotRewardJackpotMultiplier.Value, 
			"Cherry" => gambling.slotRewardCherryMatchMultiplier.Value, 
			"Strawberry" => gambling.slotRewardBerryMatchMultiplier.Value, 
			"Spade" => gambling.slotRewardSpadeMatchMultiplier.Value, 
			"Clove" => gambling.slotRewardCloveMatchMultiplier.Value, 
			_ => 0f, 
		};
	}

	private static void PlaySlotSound(Transform[] rolls, AudioSource audio, global::REPOGambling.REPOGambling gambling, GamblingSound sound, int rpcSound)
	{
		if (SemiFunc.IsMultiplayer())
		{
			rolls[0].parent.GetComponent<PhotonView>().RPC("RPC_PlaySound", RpcTarget.All, rpcSound);
		}
		else if (audio != null)
		{
			audio.PlayOneShot(gambling.GetClip(sound));
		}
	}
}
