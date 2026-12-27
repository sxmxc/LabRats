using S1API.Internal.Abstraction;
using S1API.Saveables;

namespace LabRats;

// S1API discovers direct Saveable subclasses and can reuse the instance between saves.
internal sealed class LabRatsSave : Saveable
{
    private static LabRatsSave? instance;
    private static InfectionState pending = new();

    [SaveableField("infections")]
    private InfectionState data = pending;

    internal LabRatsSave() => instance = this;

    internal static InfectionState Current => instance?.data ?? pending;

    internal static void Reset()
    {
        pending = new();
        if (instance is { } active) active.data = pending;
    }

    protected override void OnLoaded()
    {
        data ??= new();
        data.Normalize();
        Core.Trace($"Loaded {data.Consumers.Count} infected consumers.");
    }
}
