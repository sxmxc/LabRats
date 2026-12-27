using System;
using System.Collections.Generic;

namespace LabRats;

internal sealed class InfectionState
{
    public HashSet<string> Consumers { get; set; } = new();

    internal static string Key(string kind, string id) =>
        string.IsNullOrWhiteSpace(id) ? "" : kind + "/" + id.ToLowerInvariant();

    internal bool Apply(string key, bool infected, bool antidote)
    {
        if (key.Length == 0) return false;
        if (antidote) return Consumers.Remove(key);
        return infected && Consumers.Add(key);
    }

    internal void Normalize()
    {
        var ids = new HashSet<string>();
        if (Consumers != null)
        {
            foreach (var id in Consumers)
            {
                if (string.IsNullOrWhiteSpace(id)) continue;
                int split = id.IndexOf('/');
                if (split <= 0) continue;
                string kind = id.Substring(0, split);
                if (kind != "npc" && kind != "player") continue;
                var key = Key(kind, id.Substring(split + 1));
                if (key.Length > 0) ids.Add(key);
            }
        }
        Consumers = ids;
    }
}
