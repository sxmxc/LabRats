using FishNet;
using FishNet.Connection;
using HarmonyLib;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Variables;

namespace LabRats;

// Live changes already travel with consumption. Send only the missing history to a joining peer.
internal static class JoinSync
{
    private const string Prefix = "labrats/infected/";

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        var methods = AccessTools.GetDeclaredMethods(typeof(VariableDatabase));
        var send = methods.Single(m => m.Name.StartsWith("RpcLogic___SendValue_", StringComparison.Ordinal));
        var receive = methods.Single(m => m.Name.StartsWith("RpcLogic___ReceiveValue_", StringComparison.Ordinal));
        // The native server RPC otherwise forwards arbitrary client-supplied variable names.
        harmony.Patch(send, prefix: new HarmonyMethod(typeof(JoinSync), nameof(AllowRelay)));
        harmony.Patch(receive, postfix: new HarmonyMethod(typeof(JoinSync), nameof(Received)));
        harmony.Patch(AccessTools.Method(typeof(VariableDatabase), nameof(VariableDatabase.OnSpawnServer)),
            postfix: new HarmonyMethod(typeof(JoinSync), nameof(Spawned)));
        var identity = AccessTools.GetDeclaredMethods(typeof(Player))
            .Single(m => m.Name.StartsWith("RpcLogic___SetPlayerNameAndId_Client_", StringComparison.Ordinal));
        harmony.Patch(identity, postfix: new HarmonyMethod(typeof(JoinSync), nameof(Identified)));
    }

    private static bool AllowRelay(string __1) => __1 == null || !__1.StartsWith(Prefix, StringComparison.Ordinal);

    private static void Spawned(VariableDatabase __instance, NetworkConnection __0)
    {
        Core.Guard("Late join snapshot failed", () =>
        {
            if (!InstanceFinder.IsServer || __0 == null || __0.IsHost) return;
            foreach (var key in LabRatsSave.Current.Consumers)
                __instance.ReceiveValue(__0, Prefix + key, "true");
        });
    }

    private static void Received(NetworkConnection __0, string __1, string __2)
    {
        if (__0 == null || __1 == null || __2 != "true" || !__1.StartsWith(Prefix, StringComparison.Ordinal)) return;
        Core.Guard("Late join snapshot ignored", () =>
        {
            var key = __1.Substring(Prefix.Length);
            if (key.StartsWith("npc/", StringComparison.Ordinal) || key.StartsWith("player/", StringComparison.Ordinal))
                Infections.Observe(key);
        });
    }

    private static void Identified(Player __instance) =>
        Core.Guard("Player identity restoration", () => Infections.Restore(__instance));
}
