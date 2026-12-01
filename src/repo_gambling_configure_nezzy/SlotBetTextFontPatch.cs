using HarmonyLib;
using REPOGambling;
using TMPro;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

[HarmonyPatch(typeof(EnvironmentPlacementPatch), "SetupSlotMachines")]
internal static class SlotBetTextFontPatch
{
	[HarmonyPostfix]
	private static void RepairBetTextFont()
	{
		GameObject[] array = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
		foreach (GameObject gameObject in array)
		{
			if (!gameObject.name.Contains("Slot Machine"))
			{
				continue;
			}
			Transform transform = gameObject.transform.Find("Bet Text");
			if (transform == null)
			{
				continue;
			}
			TextMeshPro component = transform.GetComponent<TextMeshPro>();
			if (!((Object)(object)component == null))
			{
				TMP_FontAsset font = component.font;
				Material fontSharedMaterial = component.fontSharedMaterial;
				Texture texture = ((font != null) ? font.atlasTexture : null);
				TMP_FontAsset defaultFontAsset = TMP_Settings.defaultFontAsset;
				UpgradeDropConfig.LogDetailed("Slot bet text before font repair: font=" + (font?.name ?? "null") + ", material=" + (fontSharedMaterial?.name ?? "null") + ", shader=" + (fontSharedMaterial?.shader?.name ?? "null") + ", " + string.Format("supported={0}, atlas={1}, ", fontSharedMaterial?.shader?.isSupported, texture?.name ?? "null") + string.Format("size={0}x{1}, gameFont={2}, ", texture?.width, texture?.height, defaultFontAsset?.name ?? "null") + "gameShader=" + (defaultFontAsset?.material?.shader?.name ?? "null") + ", text=" + component.text);
				if (defaultFontAsset == null || defaultFontAsset.material == null || !defaultFontAsset.HasCharacter('$'))
				{
					RepoGamblingConfigurePlugin.Logger.LogError("Slot bet text font repair failed: the game font, material, or dollar-sign glyph is unavailable.");
					continue;
				}
				component.font = defaultFontAsset;
				component.fontSharedMaterial = defaultFontAsset.material;
				component.ForceMeshUpdate();
				UpgradeDropConfig.LogDetailed("Slot bet text font replaced: font=" + component.font.name + ", shader=" + component.fontSharedMaterial.shader.name + ", atlas=" + component.font.atlasTexture.name + ", " + $"characters={component.textInfo.characterCount}.");
			}
		}
	}
}
