using System;
using HarmonyLib;
using Photon.Pun;
using REPOGambling;
using UnityEngine;

namespace repo_gambling_configure_nezzy;

public sealed class MysteryPrizeMessageRelay : MonoBehaviourPun
{
    internal enum Message { Item, Monster }

    private static readonly Action<string, PlayerAvatar> AnnounceItemName =
        AccessTools.MethodDelegate<Action<string, PlayerAvatar>>(
            AccessTools.Method(typeof(EnvironmentPlacementPatch), "AnnounceItemName"));

    [HarmonyPatch(typeof(EnvironmentPlacementPatch), "EnsurePhotonComponents")]
    private static class AttachToWheel
    {
        private static void Postfix(GameObject obj)
        {
            if (!SemiFunc.IsMultiplayer() || !obj.TryGetComponent(out WheelMachineRPCHandler _) ||
                obj.TryGetComponent(out MysteryPrizeMessageRelay _))
                return;

            obj.AddComponent<MysteryPrizeMessageRelay>();
            if (PhotonNetwork.UseRpcMonoBehaviourCache && obj.TryGetComponent(out PhotonView view))
                view.RefreshRpcMonoBehaviourCache();
        }
    }

    internal static void Deliver(Transform wheel, PlayerAvatar spinner, Message message, string payload)
    {
        if (MysteryPrizeVoice.IsLocalSpinner(spinner))
        {
            Announce(spinner, message, payload);
            return;
        }

        if (spinner == null || wheel == null || !wheel.TryGetComponent(out MysteryPrizeMessageRelay relay))
            return;

        var owner = spinner.GetComponent<PhotonView>()?.Owner;
        if (owner != null)
            relay.photonView.RPC(nameof(RC_ReceiveMysteryAnnouncement), owner, (int)message, payload);
    }

    [PunRPC]
    private void RC_ReceiveMysteryAnnouncement(int message, string payload, PhotonMessageInfo info)
    {
        if (!SemiFunc.MasterOnlyRPC(info))
            return;

        PlayerAvatar spinner = SemiFunc.PlayerAvatarLocal();
        if (MysteryPrizeVoice.IsLocalSpinner(spinner))
            Announce(spinner, (Message)message, payload);
    }

    private static void Announce(PlayerAvatar spinner, Message message, string payload)
    {
        switch (message)
        {
            case Message.Item:
                StatsManager stats = StatsManager.instance;
                if (stats != null && stats.itemDictionary.TryGetValue(payload, out Item item) && item != null)
                    AnnounceItemName(MysteryShopItemPatch.GetDisplayName(item), spinner);
                break;
            case Message.Monster:
                if (!SemiFunc.IsMasterClientOrSingleplayer())
                    AudioScare.instance?.PlaySoft();
                MysteryPrizeVoice.TryQueue(MonsterVoiceConfig.GetLine(payload), Color.red);
                break;
        }
    }
}
