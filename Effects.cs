using LabRats.Utils;
using S1API.Products;
using S1API.Properties;
using UnityEngine;

namespace LabRats;

internal static class Effects
{
    private static CustomEffect? infected;
    private static CustomEffect? antidote;
    private static bool infectionRule;
    private static bool cureRule;

    internal static void Register()
    {
        infected ??= EffectCreator.CreateBuilder()
            .WithBasicInfo(Constants.Infected, "Infected", "Causes persistent zombification until cured.")
            .WithColors(new Color32(111, 153, 48, 255), new Color32(177, 224, 77, 255))
            .WithTier(5).WithValue(0, 1f, 0.62f).WithAddictiveness(0.598f)
            .WithMixMapPlacement(new Vector2(12f, 0f), 0.01f)
            .WithNpcBehavior(npc => Core.Guard("NPC infection failed", () => Infections.Consume(npc.ToS1(), false)))
            .WithBehavior(player => Core.Guard("Player infection failed", () => Infections.Consume(player.ToS1(), false)))
            .Build();
        antidote ??= EffectCreator.CreateBuilder()
            .WithBasicInfo(Constants.Antidote, "Antidote", "Cures persistent zombification.")
            .WithColors(new Color32(35, 163, 219, 255), new Color32(87, 231, 255, 255))
            .WithTier(5).WithValue(0, 1f, 0.42f).WithAddictiveness(0f)
            .WithMixMapPlacement(new Vector2(-12f, 0f), 0.01f)
            .WithNpcBehavior(npc => Core.Guard("NPC cure failed", () => Infections.Consume(npc.ToS1(), true)))
            .WithBehavior(player => Core.Guard("Player cure failed", () => Infections.Consume(player.ToS1(), true)))
            .Build();
        Core.Trace("Infected and Antidote registered with the product catalog.");

        if (!infectionRule)
        {
            MixReactions.AddRule(Property.Toxic, Property.Zombifying, infected, replaceMatched: true);
            infectionRule = true;
            Core.Trace("Registered Gasoline + Zombifying.");
        }
        if (!cureRule)
        {
            MixReactions.AddRule(Property.Sneaky, infected, antidote, replaceMatched: true);
            cureRule = true;
            Core.Trace("Registered Paracetamol + Infected.");
        }
    }
}
