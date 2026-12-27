using MelonLoader;
using LabRats.Utils;
using S1API.Lifecycle;

[assembly: MelonInfo(typeof(LabRats.Core), Constants.ModName, Constants.ModVersion, Constants.ModAuthor)]
[assembly: MelonGame("TVGS", "Schedule I")]

namespace LabRats;

public sealed class Core : MelonMod
{
    private static MelonPreferences_Entry<bool>? debug;
    private static readonly HashSet<string> warnings = new();

    public override void OnInitializeMelon()
    {
        debug = MelonPreferences.CreateCategory(Constants.PreferencesCategory)
            .CreateEntry("DebugLogs", false, "Enable Debug Logs");
        GameLifecycle.OnPreSceneChange += Reset;
        GameLifecycle.OnPreLoad += Prepare;
        GameLifecycle.OnLoadComplete += Loaded;
        Patches.Install(HarmonyInstance);
        LoggerInstance.Msg(Constants.ModDescription);
    }

    public override void OnDeinitializeMelon()
    {
        GameLifecycle.OnPreSceneChange -= Reset;
        GameLifecycle.OnPreLoad -= Prepare;
        GameLifecycle.OnLoadComplete -= Loaded;
        Reset();
    }

    private static void Reset()
    {
        warnings.Clear();
        Infections.Reset();
    }

    private static void Prepare()
    {
        // A joining client may have already received targeted spawn data.
        Infections.Prepare();
        Guard("Product registration failed", Effects.Register);
    }

    private static void Loaded() => Guard("Infection restoration failed", Infections.RestoreAll);

    internal static void Trace(string message)
    {
        if (debug?.Value == true) MelonLogger.Msg(message);
    }

    internal static void Guard(string action, Action work)
    {
        try { work(); }
        catch (Exception error)
        {
            if (warnings.Add(action)) MelonLogger.Warning($"{action}: {error}");
        }
    }
}
