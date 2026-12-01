using System;
using System.Linq;
using HarmonyLib;
using REPOGambling;
using REPOLib.Modules;
using UnityEngine;
using Random = UnityEngine.Random;

namespace repo_gambling_configure_nezzy;

internal static class MysteryPrizeHazards
{
    private static readonly Action<Transform> GrenadePrize =
        AccessTools.MethodDelegate<Action<Transform>>(
            AccessTools.Method(typeof(EnvironmentPlacementPatch), "SpecialPrize"));

    private static readonly string[] GrenadeLines =
    {
        "FRAG OUT!!!",
        "THERE IS 5 OF THEM",
        "ITS BOOM TIME!!!",
        "RUUUUUNNN",
        "RUN BOY!!! RUNNNN!!!",
        "WHO SENT THIS PACKAGE"
    };

    internal static void SpawnGrenades(Transform wheel)
    {
        if (wheel != null)
            GrenadePrize(wheel);
    }

    internal static void AnnounceGrenades(PlayerAvatar spinner)
    {
        MysteryPrizeVoice.QueueRandom(spinner, "grenade", GrenadeLines, Color.red);
    }

    internal static void AwardMonster(Transform wheel, PlayerAvatar spinner)
    {
        var truck = TruckSafetySpawnPoint.instance;
        var enemies = Enemies.AllEnemies;
        if (truck == null || enemies.Count == 0)
        {
            UpgradeDropConfig.LogDetailed("Mystery Prize could not spawn a monster: no truck spawn point or enemy pool.");
            return;
        }

        EnemySetup enemy = enemies[Random.Range(0, enemies.Count)];
        var spawned = Enemies.SpawnEnemy(enemy, truck.transform.position, Quaternion.identity, false);
        if (spawned == null || spawned.Count == 0)
            return;

        string name = spawned.FirstOrDefault(monster => monster != null)?.enemyName ?? string.Empty;
        UpgradeDropConfig.LogDetailed($"Mystery Prize spawned a monster at the truck: {name}.");
        AudioScare.instance?.PlaySoft();
        MysteryPrizeMessageRelay.Deliver(wheel, spinner, MysteryPrizeMessageRelay.Message.Monster, name);
    }
}
