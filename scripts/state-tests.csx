// Appended to InfectionState.cs by the PowerShell test runner.
public static class StateTests
{
    public static void Run()
    {
        var first = new InfectionState();
        string a = InfectionState.Key("npc", "Alice"), b = InfectionState.Key("npc", "Bob");
        string player = InfectionState.Key("player", "Alice");
        if (a != "npc/alice" || a == player || first.Apply("", true, false)) throw new Exception("Identity");
        if (!first.Apply(a, true, false) || first.Apply(a, true, false)) throw new Exception("Repeated infection");
        first.Apply(b, true, false);
        first.Apply(player, true, false);
        if (!first.Apply(a, true, true) || first.Apply(a, false, true)) throw new Exception("Cure precedence");
        if (!first.Consumers.SetEquals(new[]{b, player})) throw new Exception("Isolation");
        var json = Newtonsoft.Json.JsonConvert.SerializeObject(first);
        var loaded = Newtonsoft.Json.JsonConvert.DeserializeObject<InfectionState>(json);
        loaded.Normalize();
        if (!loaded.Consumers.SetEquals(new[]{b, player})) throw new Exception("Round trip");
        if (!loaded.Apply(a, true, false) || first.Consumers.Contains(a)) throw new Exception("Reinfection");
        if (loaded.Apply(a, false, false) || !loaded.Consumers.Contains(a)) throw new Exception("Other product");
        foreach (var text in new[]{"{}", "{\"Consumers\":null}", "{\"Consumers\":[null,\"\",\"npc/\",\"unknown/x\"]}"})
        {
            var empty = Newtonsoft.Json.JsonConvert.DeserializeObject<InfectionState>(text);
            empty.Normalize();
            if (empty.Consumers.Count != 0 || loaded.Consumers.Count != 3) throw new Exception("Empty save");
        }
    }
}
