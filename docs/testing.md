# Lab Rats validation

## Evidence so far

| Check | Status for 0.1.0-alpha.1 |
| --- | --- |
| Local code and data | Inspected both 0.4.8f10 reference sets, default mixer data, S1API 3.3.0 and generated source |
| Recipe simulation | Two complete OG Kush runs and all 16 mixer offsets against each custom position passed outside Unity |
| Compilation | Mono compilation, S1Interop translation, IL2CPP compilation and MSBuild design-time checks passed |
| Automation | State, JSON, version, compiled reaction, package and portability checks passed. A separate local Git fixture exercised release |
| Actual game | Single-player, multiplayer, runtime patching, save reloads and independent-wrapper launches pending |

Run `just setup`, `just build`, `just package`, then `just verify` on the development machine. Use `just ci` to inspect existing packages without game files. Verification compares a fresh build with both staged DLLs and their ZIP entries. It must fail on stale output. `just package` intentionally replaces distributions. Test release commands only inside disposable repositories with local bare remotes.

## Gameplay checklist

Use a backed-up slot and record branch, patch, loader, S1API, mod version and any warnings. Check the same scenarios on IL2CPP first and Mono second. DebugLogs is optional.

### Installation and recipes

- [ ] Start with only MelonLoader, S1API including UserLibs, and the matching ZIP. Confirm each ZIP has only its matching `mods/LabRats_*.dll`. Check the log for missing methods, Harmony failures, duplicate IDs, S1IC040 and module initialization errors.
- [ ] Test a fresh machine or separate installation with independently generated IL2CPP wrappers. Use the identical packaged DLL. Confirm startup, callbacks, load and cure with different wrapper MVIDs.
- [ ] Load an existing slot with no mod data. Start a fresh slot. Return to menu and load each twice. Verify exactly one Infected and Antidote registration and that vanilla Zombifying remains available.
- [ ] With default maps and fresh recipes, mix OG Kush → Chili → Energy Drink → Battery. Verify Zombifying. Add Gasoline to one batch for Infected, then Paracetamol to part of that batch for Antidote. Compare all intermediate properties with [the simulation](implementation-notes.md).
- [ ] Repeat manually and with automated stations. Try other supported product families. Check cached recipes separately. Verify ordinary vanilla recipes still work and unrelated effects follow native transformations.
- [ ] Test a full eight-effect batch, repeated mixers, a batch carrying Antidote that gains Zombifying again, and randomized maps. No newly produced result should contain both custom properties. On an externally provided conflicting product, test both property orders for cure precedence.
- [ ] Inspect label colors, prices and names. Name, store, package, list and sell both results. Save, quit the process, reload and inspect properties and known recipes again.

### Consumers, persistence and recovery

- [ ] Give a free sample to an eligible NPC. Check the actual consumption animation, skin, expression, pupils and voice. Try Antidote on another eligible infected customer. Record whether the offer is permitted.
- [ ] Test direct sales, scheduled contracts, mixed item handovers, dealers, and any special customer or inventory routine that actually consumes a product. Track the first submitted item, stacked quantities and rejected offers. Supplying dealer stock alone must have no effect.
- [ ] Infect three NPCs. Repeat infection, let temporary effects expire, give an unrelated product, sleep across multiple days, save and load, return to menu and restart. Check appearance and voice each time.
- [ ] Cure just one NPC. Verify ordinary skin, eyes, expression and voice immediately, after expiry and after saving and reloading. Check that the other two remain infected. Repeat cure, cure an unaffected NPC and reinfect the first.
- [ ] Load a second slot and a new game. Confirm no infection leaks. Return to the original slot and check independent records. Include a temporarily absent NPC, late initialization and a missing NPC ID.
- [ ] Observe work, walking speed, schedule transitions, buying, deal requests, dialogue and relationships. Test clothing changes, culling, avatar reconstruction, knockout, revival and deinitialization followed by reuse.
- [ ] Test ordinary Zombifying alone, while infected, and on the same product as Antidote. Let vanilla effects expire. Confirm only persistent infection survives and only when uncured.
- [ ] Mix or overlap Balding, Glowie, Bright-Eyed, Electrifying, Long Faced, Tropic Thunder and Shrinking. Compare against vanilla during exposure, cure, product replacement and expiry. Check clothing, hair, gaze, emission and pitch.
- [ ] As a player, consume both effects, repeat doses, use unrelated products, sleep, save, reload and restart. Inspect the visible avatar and mirrors. Check normal movement and the absence of a new overlay.

### Multiplayer

- [ ] Use the same mod and API versions on host and client. Observe product ID resolution and the same mix outputs, then infect and cure an NPC through each peer. Compare both screens and voices during expiry and after sleep.
- [ ] Infect host and client separately. Inspect local and remote avatars. Cure one, reconnect and verify identity and independent state.
- [ ] Join after infection and after cure. Include an unavailable NPC and a player whose identity arrives late. Look for missing or duplicated changes, patch errors and repeated network traffic.
- [ ] Save on host, exit both processes and reconnect. Check host restoration, late join visibility and client slot isolation. Repeat with the client hosting a different save. Confirm the original host remains authoritative.
