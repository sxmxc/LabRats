# Building Lab Rats

If you just want to play, [install one of the ZIPs](../README.md#install). Building from source requires files from both Steam branches, even if you only play on one.

## Set up a Windows checkout

Install Git, PowerShell 7, [just](https://github.com/casey/just), the .NET 10 SDK and the .NET 8 runtime. The [tool manifest](../.config/dotnet-tools.json) pins S1Interop 0.1.0. NuGet supplies S1API.Forked 3.3.0.

Both branches must be on the same **Schedule I 0.4.9 patch**. With one Steam install, collect the files in this order.

1. On the alternate branch, copy `Schedule I_Data/Managed` and `Schedule I_Data/globalgamemanagers` to a private folder outside Steam. Keep them side by side so the build can read the Mono game version.
2. Switch back to the default branch. Launch the game with MelonLoader once and let it finish generating `MelonLoader/Il2CppAssemblies`. Exit the game.
3. Copy [example.build.props](../example.build.props) to `local.build.props`. Set `MonoAssembliesPath` to your copy of `Managed` and `LocalIl2CppDeploymentPath` to the folder containing `Schedule I.exe`. Both loader paths can use that installation if it contains `MelonLoader/net35` and `MelonLoader/net6`. Leave `AutomateLocalDeployment` set to `false`.

Keep the settings, game files and generated references local. After a game update, repeat the first two steps. A version mismatch means one branch is out of date. A generator hash mismatch means MelonLoader needs to regenerate its assemblies.

## Build and check a change

Run these from the repository root in PowerShell.

```powershell
just setup
just build
```

`just setup` restores the tools and prepares editor references. It preserves an existing `local.build.props`. Open `LabRats.sln` with **DualRuntime / Any CPU**. Edit the shared Mono-style C# files. S1Interop translates them for IL2CPP during the build.

`just build` runs `dotnet build LabRats.csproj -c DualRuntime` with deployment disabled. Look under `bin/DualRuntime` for `Mono/netstandard2.1/LabRats_Mono.dll` and `Il2Cpp/net6.0/LabRats_Il2cpp.dll`.

| Command | When to use it |
| --- | --- |
| `just clean` | Clear generated build and staging files. This keeps the packages and editor references. |
| `just package` | Rebuild both DLLs and replace the distributions for the current version. |
| `just verify` | Rebuild and compare both DLLs against the existing packages. Stale packages fail this check. |
| `just ci` | Check the changelog, scripts, packages and tests on a machine without the game. |

## Prepare a version

[VERSION](../VERSION) sets the assembly metadata, MelonLoader version and ZIP names. `just version` prints it. A bump edits only that file.

- `just bump patch`, `just bump minor` and `just bump major` start a new version. Add `alpha` or `beta` to start a prerelease, as in `just bump minor beta`.
- `just bump alpha` and `just bump beta` advance prereleases. From stable, either starts the next patch. `just bump stable` drops the prerelease suffix.

Add a matching heading such as `## 1.0.0` to the [changelog](../CHANGELOG.md) and update the [download links](../README.md#install). Run `just package`, retire the previous ZIPs, then run `just verify` and `just ci`. Keep only the two DLLs under `packages/mods` and their two versioned ZIPs under `packages`. Each ZIP should contain a single `mods/LabRats_*.dll`. [Playtest the packaged builds](testing.md) before tagging.

## Publish a GitHub Release

Run `just release` only when ready to publish the committed version. It requires a clean local branch, one push URL for `origin` and an unused `v<VERSION>` tag. It verifies the packages, creates an annotated tag at HEAD and pushes the branch and tag atomically.

Pushing a version tag such as `v1.0.0` starts the [Release workflow](../.github/workflows/release.yml). It runs CI on the tagged commit, checks that the tag still points there and publishes the matching changelog section with the IL2CPP and Mono ZIPs. Alpha and beta tags produce prereleases and leave the latest stable release in place.

If the push fails, the tag stays local. Compare HEAD and both remote refs with the values in the error before retrying the printed push command. Use a disposable checkout and a local bare remote to test this workflow.

If the push succeeds but publishing fails, check the Release run in GitHub Actions and look for an existing release or partial draft. For a transient failure with no release or draft, rerun the failed job on the same tag.
