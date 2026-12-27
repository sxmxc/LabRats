# How Lab Rats works

The product carries an effect ID. The save records who consumed it. Keeping those separate lets the game expire a product on schedule while the customer stays infected.

## From the mixing station to the save

[Core](../Core.cs) registers both effects during S1API's `OnPreLoad`, before the game resolves the IDs in saved products. [Effects](../Effects.cs) builds each effect once and guards each reaction against duplicate registration when the player changes slots.

| Effect ID | Mixer | Replaces | Base price addition | Addictiveness |
| --- | --- | --- | --- | --- |
| `labrats_infected` | Gasoline (Toxic) | Zombifying | 62% | 0.598 |
| `labrats_antidote` | Paracetamol (Sneaky) | Infected | 42% | 0 |

Both effects are tier 5. Infected keeps Zombifying's addiction contribution and adds four percentage points to its price contribution. The game still calculates the final price and addictiveness from the whole product.

The order of operations matters when debugging a recipe. `EffectMixCalculator.MixProperties` checks known recipes and applies the game's map rules. S1API's `MixReactions` then replaces a matching effect **if it survived that calculation**. The custom map positions at `(12, 0)` and `(-12, 0)` lie outside the normal mixing area. The game still transforms other properties and enforces its eight-effect limit.

A later mix can put Zombifying back on an Antidote batch. If the next reaction produces both custom effects, [Patches.Mixed](../Patches.cs) copies the result and removes Infected. Editing the original list could change a cached recipe. Keep the Harmony argument as `ref object`. A typed `ref List<Effect>` becomes a reference to an S1Interop list wrapper on IL2CPP, which cannot bind to the game's return slot.

## When a dose counts

`Customer.ProcessHandover` schedules consumption of the first item in an accepted deal. Dealers use the same handover path. Samples use `ProcessSampleServerSide`. These paths can stop before consumption, so recording a sale here would infect customers who never took a dose.

`ConsumeProductBehaviour` sets `_appliedProduct` before calling `ProductItemInstance.ApplyEffectsToNPC`. Players have `ConsumedProduct`. S1API calls the registered NPC and local player handlers at application time. [Infections.Consume](../Infection/Infections.cs) checks the whole product for Antidote so a conflicting product cures in either callback order. A postfix on `ApplyEffectsToPlayer` handles remote players only.

[InfectionState](../Infection/InfectionState.cs) stores a set of lowercase `npc/<NPC.ID>` and `player/<PlayerCode>` keys. Empty identities are skipped. A repeat dose can refresh the appearance without adding another record. Only Antidote removes a key during play.

## Why the mod draws its own zombie effect

Vanilla `Zombifying.ApplyToNPC` changes the avatar, halves voice pitch, switches the voice database and reduces movement speed to 60%. Its cleanup resets shared eye, voice and movement settings. Reapplying that effect indefinitely would keep the slowdown and interfere with other products.

[ZombieAppearance](../Infection/ZombieAppearance.cs) gives skin and expression overrides their own `labrats_infected` label on the avatar and its mirrors. NPCs borrow the game's zombie voice database without changing the emitter's default. Players get the visual changes only.

Eyes and voice have no ownership labels. The mod applies tint and pitch over default values and checks for its own values before resetting them. Other products can take priority. A third-party mod using identical values is indistinguishable. When the active product also contains vanilla Zombifying, the game controls eyes and voice.

| Game event | What the [Harmony patches](../Patches.cs) do |
| --- | --- |
| `ClearEffectsFromNPC` or `ClearEffectsFromPlayer` | Restore the infection after temporary product cleanup if the key still exists. |
| `NPC.DeinitializeNPC` | Detach overrides before the NPC loses its identity. Keep the saved key. |
| `NPC.InitializeNPC`, `NPCHealth.Revive` or `AvatarEffects.OnNakedAppearanceChanged` | Check the current identity and restore the rebuilt avatar. |
| `Player.OnStartClient`, `Player.SetAppearance` or player identification | Retry when the player, appearance or platform ID becomes available. |

## Save slots and late joins

The host writes [LabRatsSave](../Infection/LabRatsSave.cs) through S1API to `Modded/Saveables/LabRatsSave/infections.json` inside the slot. S1API can reuse the same saveable instance. Resetting it before load prevents a slot without a file from inheriting the previous slot's customers. Load completion restores available avatars and keeps unresolved IDs for later initialization.

Clients keep a session-only set. Normal consumption messages cover live changes. A new client missed those messages, so [JoinSync](../Infection/JoinSync.cs) sends one `labrats/infected/` marker per current key through `VariableDatabase.ReceiveValue` when the connection spawns. The server blocks client relays in that namespace. The scene change clears the client's set. Preload preserves markers that arrived early.

After a game update, check that each generated RPC prefix in `JoinSync.Install` still matches exactly one method. If reconnects differ from live play, [test late joins separately](testing.md#co-op).

## IL2CPP portability

[S1Interop issue #5](https://github.com/ifBars/S1Interop/issues/5) can put the build machine's wrapper identities into generated event repairs. Lab Rats subscribes only to managed S1API lifecycle events. `ExcludeUnusedEventRepairs` in [LabRats.csproj](../LabRats.csproj) excludes the generated repair source after translation and leaves the runtime contract check in place.

[Package verification](../scripts/packages.ps1) inspects the compiled module for repairs, embedded identities and the runtime check. Revisit the exclusion before adding native event subscriptions or upgrading the compiler. Test the same packaged DLL against independently generated wrappers.
