using FishNet;
using LabRats.Utils;
using ScheduleOne.AvatarFramework;
using ScheduleOne.NPCs;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Product;

namespace LabRats;

internal static class Infections
{
    // Observers see native consumption RPCs but must never write the host's save.
    private static readonly InfectionState observed = new();
    private static InfectionState State => InstanceFinder.IsServer ? LabRatsSave.Current : observed;
    private static bool ready;

    internal static void Reset()
    {
        observed.Consumers.Clear();
        Prepare();
    }

    internal static void Prepare()
    {
        ready = false;
        LabRatsSave.Reset();
    }

    internal static void Observe(string key)
    {
        if (InstanceFinder.IsServer || !observed.Consumers.Add(key) || !ready) return;
        if (key.StartsWith("npc/", StringComparison.Ordinal))
        {
            var npc = NPCManager.GetNPC(key.Substring(4));
            if (npc != null) Restore(npc);
        }
        else RestorePlayers();
    }

    private static string Key(NPC npc) => InfectionState.Key("npc", npc.ID);
    private static string Key(Player player) => InfectionState.Key("player", player.PlayerCode);

    private static ProductItemInstance? Active(NPC npc) =>
        npc.Behaviour?.ConsumeProductBehaviour?._appliedProduct;

    private static bool Has(ProductItemInstance? product, string id)
    {
        var definition = product?.Definition as ProductDefinition;
        if (definition == null) return false;
        var properties = definition.Properties;
        for (int i = 0; i < properties.Count; i++)
            if (properties[i] != null && string.Equals(properties[i].ID, id, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    internal static void Consume(NPC npc, bool cure)
    {
        if (npc == null || !npc.HasNPCData) return;
        var product = Active(npc);
        if (Change(Key(npc), product, cure))
            ZombieAppearance.Set(npc.Avatar, npc.VoiceOverEmitter, !cure, Has(product, "zombifying"));
    }

    internal static void Consume(Player player, bool cure)
    {
        if (player == null) return;
        var product = player.ConsumedProduct;
        if (Change(Key(player), product, cure))
            ZombieAppearance.Set(player.Avatar, null, !cure, Has(product, "zombifying"));
    }

    // S1API routes player callbacks only for the local player.
    internal static void RemoteConsumption(ProductItemInstance product, Player player)
    {
        if (player == null || player.IsLocalPlayer) return;
        if (Has(product, Constants.Antidote)) Consume(player, true);
        else if (Has(product, Constants.Infected)) Consume(player, false);
    }

    private static bool Change(string key, ProductItemInstance? product, bool cure)
    {
        if (key.Length == 0 || (!cure && Has(product, Constants.Antidote))) return false;
        bool changed = State.Apply(key, !cure, cure);
        Core.Trace($"{key} consumed {(cure ? "Antidote" : "Infected")}, changed={changed}.");
        return changed || !cure;
    }

    internal static void RestoreAll()
    {
        ready = true;
        Core.Trace($"Restoring {State.Consumers.Count} infections, server={InstanceFinder.IsServer}.");
        foreach (var key in State.Consumers)
        {
            if (!key.StartsWith("npc/", StringComparison.Ordinal)) continue;
            Core.Guard($"Could not restore {key}", () =>
            {
                var npc = NPCManager.GetNPC(key.Substring(4));
                if (npc != null) Restore(npc);
                else Core.Trace($"{key} unavailable. Retaining infection until initialization.");
            });
        }
        RestorePlayers();
    }

    private static void RestorePlayers()
    {
        var players = Player.PlayerList;
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            Core.Guard("Player restoration", () => Restore(player));
        }
    }

    internal static void Restore(NPC npc)
    {
        if (ready && npc != null && npc.HasNPCData && State.Consumers.Contains(Key(npc)))
        {
            Core.Trace($"Restoring {Key(npc)}.");
            ZombieAppearance.Set(npc.Avatar, npc.VoiceOverEmitter, true, false);
        }
    }

    internal static void Restore(Player player)
    {
        if (ready && player != null && State.Consumers.Contains(Key(player)))
            ZombieAppearance.Set(player.Avatar, null, true, false);
    }

    internal static void Detach(NPC npc)
    {
        if (ready && npc != null && npc.HasNPCData && State.Consumers.Contains(Key(npc)))
            ZombieAppearance.Set(npc.Avatar, npc.VoiceOverEmitter, false, false);
    }

    internal static void Refresh(AvatarEffects effects)
    {
        if (!ready || State.Consumers.Count == 0 || effects == null) return;
        var npc = effects.GetComponentInParent<NPC>();
        if (npc != null) Restore(npc);
        else Restore(effects.GetComponentInParent<Player>());
    }
}
