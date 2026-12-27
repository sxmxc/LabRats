# Lab Rats

- Before gameplay work, read both local skills in `.agents/skills/`. Apply `schedule-one-modding` to local game and wrapper inspection, and `schedule-one-custom-npcs` to NPC identity, appearance and lifetime. This mod adds no NPCs.
- Target Schedule I 0.4.9 with stable S1API.Forked 3.3.0 and the local S1Interop 0.1.0 manifest. Keep the generated compiler project, shared Mono-style C#, DualRuntime and IL2CPP as the first validation runtime. Check both generated signatures and Mono behavior.
- Keep loader roots and independent `MonoAssembliesPath` in ignored `local.build.props`. Deployment stays off. Never commit or distribute private settings, proprietary files, decompiled dumps, Unity exports, generated wrappers or compiler references.
- Use native products and actual consumption. Keep host persistence in S1API's LabRatsSave, scoped to stable NPC and player IDs. Reset on slot changes. Preserve vanilla timers, voice defaults, appearance layers, movement and AI. Only Antidote cures Lab Rats infection.
- Run `just setup`, `just build` (or `dotnet build LabRats.csproj -c DualRuntime`), `just package` and `just verify`. Use `just ci` without a game. Review [manual checks](docs/testing.md) separately.
- Keep the narrow [S1Interop issue #5](https://github.com/ifBars/S1Interop/issues/5) exclusion only while native event repairs are unused. Recheck generated code and module validation whenever adding subscriptions or changing tools.
- `VERSION` controls metadata and archive names. Use `just bump` for alpha, beta or stable transitions. Track only the matching pair of staged mod DLLs and versioned one-DLL ZIPs under `packages/`. Verification must reject stale packages without refreshing them.
- No commit, tag, push, deployment, publication or release without explicit authorization. Exercise release behavior only with isolated temporary repositories and local bare remotes.
