# Lab Rats

*Hyland Point is your laboratory.*

A Schedule I product-effect mod by **sxmxc**. Mix **Infected** to give consumers a persistent zombie appearance. NPCs also get the native zombie voice. They keep working, trading and following their schedules. Mix **Antidote** to cure one consumer at a time.

## Recipes

Use a standard mixing station. Start with **OG Kush** and feed each result into the next step.

| Add | Look for |
| --- | --- |
| Chili | Spicy |
| Energy Drink | Euphoric |
| Battery | Zombifying |
| Gasoline | **Infected** replaces Zombifying |
| Paracetamol | **Antidote** replaces Infected |

Set some product aside after Gasoline if you want both batches. The last two rules also work with other products when the precursor survives the game's mix calculation. Native reactions can change other effects. The normal eight-effect limit applies.

This sequence was simulated twice with the installed 0.4.8f10 default map and ingredient data. The compiled rules were checked in both DLLs. Gameplay and automated production still need playtesting. Randomized maps, previously discovered recipes and other mixing mods can change results.

## Who gets infected

- NPCs receive the effect on consumption. Samples, direct sales, scheduled contracts and dealer deliveries can lead to consumption. Native handovers use the **first item**. Offer a single product when targeting a cure. Rejected deals, inventory transfers and supplying a dealer alone do nothing.
- Players with a platform ID can consume both products. The player transformation is visual. There is no speed penalty, new combat behavior or contact spread.
- Infection belongs to the save. It survives normal effect expiry, other products, sleep and reload. Repeated doses do not stack. Antidote wins if both effects are present.
- Vanilla Zombifying keeps its native duration and consequences. Antidote removes only the persistent infection. A separate vanilla effect can keep someone looking zombified until it expires. Temporary eye tints and voice pitch changes can take priority.

## Install

Target **Schedule I 0.4.8** on Windows. IL2CPP is the primary runtime. Mono is also built. This is an alpha with no in-game validation yet.

1. Back up your save and install [MelonLoader](https://github.com/LavaGang/MelonLoader) for your branch.
2. Extract [S1API.Forked 3.3.0](https://github.com/ifBars/S1API/releases/tag/v3.3.0) into the game directory with its supplied Mods, Plugins and UserLibs. IL2CPP requires `UserLibs/S1Interop.Runtime.dll`.
3. Extract **one** ZIP from [packages](packages/) into the game directory. Choose `Il2cpp` for the default branch or `Mono` for alternate. Check that the matching `LabRats_*.dll` is in `Mods`. Remove older Lab Rats DLLs.

**Multiplayer is experimental.** Install matching Lab Rats and S1API versions on every peer. Host saves, live consumption and late join restoration need a real multiplayer test. A missing NPC wrapper or platform ID can prevent application. Distant impostors may still show normal textures.

**Saves and removal.** Existing slots without Lab Rats data start clear. The host stores infection IDs under `Modded/Saveables/LabRatsSave/` in each save. Before uninstalling, back up your slot, cure consumers and retire affected stock. Custom IDs can remain in product definitions and known recipes even after stock is gone. Loading without the mod can drop properties and re-saving can make that loss permanent. Restoring a pre-mod backup is safest. Remove the Lab Rats DLL with the game closed.

## Development

Use Windows, PowerShell 7, Git, just, .NET 10 SDK, .NET 8 runtime for the pinned S1Interop 0.1.0 tool, and VS Code with C# Dev Kit. The generated S1API project targets .NET Standard 2.1 and .NET 6. Local references must match the game patch.

Copy [example.build.props](example.build.props) to ignored `local.build.props` and edit your paths. Both loader roots can point to the active IL2CPP game if it contains MelonLoader net35 and net6. Set `MonoAssembliesPath` to the separate Mono Managed directory. Keep its matching `globalgamemanagers` next to Managed. Use the active game's generated `MelonLoader/Il2CppAssemblies`. Keep `AutomateLocalDeployment=false`.

Run `just setup` to restore and prepare editor references. Existing overrides are preserved. Open `LabRats.sln` with **DualRuntime / Any CPU**. One `dotnet build .\LabRats.csproj -c DualRuntime` builds both DLLs from shared Mono-style C#.

| Command | Purpose |
| --- | --- |
| `just` | List commands |
| `just setup` / `just build` | Prepare references / build both runtimes |
| `just clean` | Remove build and staging output, keeping packages and editor references |
| `just version` | Print the authoritative `VERSION` |
| `just bump major`, `minor` or `patch` | Increment the core version. Optionally append `alpha` or `beta` to start at .1 |
| `just bump alpha`, `beta` or `stable` | Increment a prerelease, promote alpha to beta, or remove the suffix. From stable, alpha or beta starts the next patch |
| `just package` | Rebuild, stage both DLLs and create one ZIP per runtime |
| `just verify` | Rebuild and compare existing packages without updating them. Run automated checks |
| `just ci` | Check syntax, metadata, packages and tests without game references |
| `just release` | With explicit authorization, verify the current version, tag HEAD and push branch and tag atomically |

Use `major.minor.patch` with optional `-alpha.N` or `-beta.N`. Bumps only edit `VERSION`. For a release, add the matching [changelog](CHANGELOG.md) section, run packaging, verification and [playtests](docs/testing.md), and review the two DLLs and two ZIPs for version control. Release requires a clean branch, a single origin push URL and an unused `v<VERSION>` tag. It creates an annotated tag. It does not publish a GitHub release. If the push fails, inspect both remote refs and HEAD before using the printed recovery command. Keep the local tag.

See [implementation notes](docs/implementation-notes.md) for lifecycle, mixing, networking and compiler limitations. Enable `LabRats / DebugLogs` in MelonPreferences for diagnostics.
