using HarmonyLib;
using LabRats.Utils;
using ScheduleOne.AvatarFramework;
using ScheduleOne.Effects;
using ScheduleOne.NPCs;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Product;

namespace LabRats;

internal static class Patches
{
    internal static void Install(HarmonyLib.Harmony harmony)
    {
        void Hook(Type owner, string name, string handler, bool before = false)
        {
            Core.Guard($"Cannot patch {owner.Name}.{name}", () =>
            {
                var method = AccessTools.Method(owner, name) ?? throw new MissingMethodException(owner.FullName, name);
                var patch = new HarmonyMethod(typeof(Patches), handler) { priority = Priority.Last };
                harmony.Patch(method, prefix: before ? patch : null, postfix: before ? null : patch);
            });
        }
        Hook(typeof(NPC), nameof(NPC.InitializeNPC), nameof(Initialized));
        Hook(typeof(NPC), nameof(NPC.DeinitializeNPC), nameof(Deinitializing), true);
        Hook(typeof(NPCHealth), nameof(NPCHealth.Revive), nameof(Revived));
        Hook(typeof(AvatarEffects), "OnNakedAppearanceChanged", nameof(Refresh));
        Hook(typeof(Player), nameof(Player.OnStartClient), nameof(PlayerReady));
        Hook(typeof(Player), "SetAppearance", nameof(PlayerReady));
        Hook(typeof(ProductItemInstance), nameof(ProductItemInstance.ApplyEffectsToPlayer), nameof(PlayerApplied));
        Hook(typeof(ProductItemInstance), nameof(ProductItemInstance.ClearEffectsFromPlayer), nameof(PlayerCleared));
        Hook(typeof(ProductItemInstance), nameof(ProductItemInstance.ClearEffectsFromNPC), nameof(NpcCleared));
        Hook(typeof(EffectMixCalculator), nameof(EffectMixCalculator.MixProperties), nameof(Mixed));
        Core.Guard("Late join restoration unavailable", () => JoinSync.Install(harmony));
    }

    private static void Initialized(NPC __instance) => Core.Guard("NPC initialization", () => Infections.Restore(__instance));
    private static void Deinitializing(NPC __instance) => Core.Guard("NPC cleanup", () => Infections.Detach(__instance));
    private static void Revived(NPCHealth __instance) => Core.Guard("NPC recovery", () => Infections.Restore(__instance._npc));
    private static void Refresh(AvatarEffects __instance) => Core.Guard("Avatar refresh", () => Infections.Refresh(__instance));
    private static void PlayerReady(Player __instance) => Core.Guard("Player initialization", () => Infections.Restore(__instance));
    private static void PlayerApplied(ProductItemInstance __instance, Player __0) =>
        Core.Guard("Remote consumption", () => Infections.RemoteConsumption(__instance, __0));
    private static void PlayerCleared(Player __0) => Core.Guard("Player effect cleanup", () => Infections.Restore(__0));
    private static void NpcCleared(NPC __0) => Core.Guard("NPC effect cleanup", () => Infections.Restore(__0));

    // ref List<Effect> lowers to ref S1InteropList, which cannot bind to Harmony's native return slot.
    private static void Mixed(ref object __result)
    {
        var result = __result;
        Core.Guard("Mix conflict resolution failed", () =>
        {
            var list = result as List<Effect>;
            if (list == null) return;
            bool infected = false, antidote = false;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null) continue;
                infected |= list[i].ID == Constants.Infected;
                antidote |= list[i].ID == Constants.Antidote;
            }
            if (!infected || !antidote) return;

            // A later mix can reintroduce Zombifying on an Antidote product.
            // Copy first because the result can belong to a cached recipe.
            var copy = Activator.CreateInstance(result.GetType());
            var clean = copy as List<Effect>;
            if (clean == null) throw new InvalidOperationException("Unsupported effect list.");
            for (int i = 0; i < list.Count; i++)
                if (list[i] == null || list[i].ID != Constants.Infected) clean.Add(list[i]);
            result = copy!;
        });
        __result = result;
    }
}
