# Implementation notes

## Evidence and boundaries

Inspected Schedule I 0.4.8f10 Mono method bodies with ILSpy, the generated IL2CPP wrapper signatures, local serialized ingredient and map data, both S1API.Forked 3.3.0 assemblies, HarmonyX and both compiled mod DLLs. The native field names here are version-sensitive. Static inspection and simulation cannot prove Unity timing, rendering, network delivery or successful patch installation.

## From mixer to product

`GameLifecycle.OnPreLoad` follows scene creation and precedes native save loading. `EffectCreator.CreateBuilder()` creates each `CustomEffect` once per process. S1API uses a Refreshing ScriptableObject with inert native behavior, literal display text, an ID, and callbacks keyed by that ID. Its registry inserts these into the current catalog and maps, then reapplies entries at `ProductManager.Awake`, pre-load and load completion. The guards in `Effects.cs` prevent duplicate rules. The mod never clears global rules.

`ProductDefinition.GetSaveData` and product creation messages carry property IDs. For example, `WeedProductLoader.Load` passes these to the game creation path and `ProductManager.GetEffectsFromIDs` resolves them through the active catalog. Products use the native inspection, naming, storage, packaging, sales and save paths. Unresolvable IDs can disappear on load. Keep a backup before removing the mod.

| Effect ID | Tier | Product / label RGB | Base price addition | Addictiveness |
| --- | --- | --- | --- | --- |
| `labrats_infected` | 5 | 111,153,48 / 177,224,77 | 62% | 0.598 |
| `labrats_antidote` | 5 | 35,163,219 / 87,231,255 | 42% | 0 |

Vanilla Zombifying is tier 5 with a 58% base addition and 0.598 addictiveness. Infected keeps the same contribution to addiction and adds four percentage points for the extra mix. Antidote remains saleable without adding dependence. Both use zero flat change and a 1× value multiplier. Native value calculation adds the base contributions before applying multipliers. Native addictiveness sums contributions and clamps to 0–1.

### Reproducing the recipe check

1. Inspect the active scene's ProductManager, its four map references, the shared radius-4 map with 35 entries, and the ingredient definitions. The four slots reference the same map in this build. OG Kush starts with Calming. Gasoline supplies Toxic, Paracetamol supplies Sneaky. None of the 16 mixers supplies Refreshing.
2. `EffectMixCalculator.MixProperties(List<Effect>, Effect, EDrugType)` checks known recipes first. For a new mix it offsets every existing map point by the incoming direction times magnitude. Randomized maps rotate this vector by the seed. It takes the first region strictly containing each destination within the map, applies replacements without duplicates, then appends the mixer if new and below eight effects.
3. [S1API MixReactions](https://ifbars.github.io/S1API/api/S1API.Products.MixReactions.html) post-processes that result. Both rules use `replaceMatched: true`, across all supported drugs. Gasoline replaces surviving Zombifying with Infected. Paracetamol replaces Infected with Antidote. The two custom positions (12, 0) and (−12, 0), radius 0.01, are beyond native reach even after another vanilla mixer. This avoids randomized string-hash placement and accidental captures.
4. A temporary local simulation read the installed serialized map, actual ingredient references and vectors. Two fresh runs produced the table below. Both custom points survived all 16 vanilla offsets. This checks the default map algorithm, separate from the compiled rule checks in `just verify`. Cached station recipes, randomization, UI, discovery and automated production need gameplay tests.

| Starting with OG Kush, add in order | Simulated result |
| --- | --- |
| Chili | Calming, Spicy |
| Energy Drink | Calming, Euphoric, Athletic |
| Battery | Calming, Zombifying, Athletic, Bright-Eyed |
| Gasoline | Calming, Infected, Athletic, Bright-Eyed, Toxic |
| Paracetamol | Slippery, Antidote, Athletic, Bright-Eyed, Tropic Thunder, Sneaky |

A late Harmony postfix handles a newly introduced Zombifying precursor on an Antidote batch. It copies only conflicting results and drops Infected, leaving cached product lists untouched. A typed by-reference list translated into `S1InteropList<Effect>`, incompatible with Harmony's native result slot. `ref object` binds the actual returned reference. Casting it inside the method produces the compiler's native list view. A new instance of the original concrete list type is used for a replacement.

## Delivery and expiry

- Accepted offers and contracts reach `Customer.ProcessHandover`. The server schedules consumption of the first submitted item after 1.5 seconds. `DealerAttendDealBehaviour` passes actual removed contract items through `OfferDealItems`. Rejected items return to dealer inventory. A sample uses the first item through `ProcessSampleServerSide`. A sample can deliver a cure when the game permits the offer and consumption finishes.
- `NPCBehaviour.ConsumeProduct_Server` starts `ConsumeProductBehaviour`. The server drives the animation sequence and observer application. The behavior sets `_appliedProduct` before `ProductItemInstance.ApplyEffectsToNPC(NPC)`. The game handles inventory removal when requested. Neither stock transfer nor quantity independently triggers exposure. Special customer consumption that follows this path is eligible.
- Weed, meth, cocaine and shroom instances call the shared base methods after their own changes. S1API's `ProductEffectPatches` intercepts the four base apply/clear methods in both assemblies. It resolves distinct IDs and invokes NPC callbacks for resolved wrappers and player callbacks for the local player. Unhandled properties fall through to native behavior. Lab Rats uses `WithNpcBehavior` and `WithBehavior`. It inspects the whole active product for Antidote before infecting, independent of callback order.
- Product replacement, NPC sleep-end cleanup, deinitialization and the server's product duration can clear temporary effects. `Player.ConsumeProductInternal` clears the old product, sets `ConsumedProduct` and applies the new one. Minute updates expire it. No Lab Rats clear callback cures infection. Postfixes on `ClearEffectsFromNPC` and `ClearEffectsFromPlayer` restore only infected consumers after native cleanup.

## Transformation and recovery

`Zombifying.ApplyToNPC` calls `AvatarEffects.SetZombified(true)`, sets half runtime voice pitch, swaps the VO database without writing the default, plays a grunt and sets speed to 0.6×. The player version changes the avatar only. No attack behavior, schedule replacement or locomotion animation swap occurs in those methods. Native clear removes the shared Zombified overrides, enables pupils, resets eye color, and resets NPC voice and speed.

Lab Rats uses native color and emotion modifiers with a separate label. `ColorSmoother.AddOverride` and `AvatarEmotionManager.AddEmotionOverride` update by label. The priority-10 skin tint (117,122,92) and Zombie expression also apply to mirrors. Eye tint (159,129,129) with emission 0.115 applies only over default eyes. The pupil toggle is separate. Bright-Eyed, Electrifying and drug tints can keep their colors. Glowie emission, Balding hair, Long Faced proportions, outfit and inverted skin have independent controls. The tagged skin layer can visually mask lower priorities until cure.

NPC voice uses the catalog's `Zombifying.zombieVODatabase` without changing the emitter's default. Only normal pitch is changed, preserving Shrinking's 1.5× pitch. Cure releases the tagged layers and checks current eye color, database and pitch before resetting them. Simultaneous vanilla Zombifying retains its native eyes and voice. Native product replacement can itself clear an older effect. Lab Rats never changes movement, timers, materials, NPC templates or AI. Unlabelled eye and voice fields are shared with other mods, so identical third-party overrides cannot be distinguished.

`NPC.InitializeNPC` supplies identity, appearance, outfit and voice. A prefix on `DeinitializeNPC` detaches the visual changes before identity is cleared. Postfixes on initialization, `NPCHealth.Revive`, `AvatarEffects.OnNakedAppearanceChanged`, `Player.OnStartClient`, player identity and `Player.SetAppearance` handle late or rebuilt avatars. Normal outfit changes do not replace the skin layer. Native smoothing updates the avatar. No mod update loop or avatar snapshots are needed. Missing components can delay restoration. Exceptions are isolated with deduplicated warnings.

## Slots and networking

S1API discovers direct `Saveable` subclasses and caches instances. `LabRatsSave` uses the default `AfterBaseGame` order, loaded from the NPC loader postfix. `[SaveableField("infections")]` stores one set of qualified IDs in `Modded/Saveables/LabRatsSave/infections.json` under the current slot. `OnLoaded` normalizes the set. The pre-scene transition clears session data and pre-load resets even a reused saveable when the next slot lacks a file. `OnLoadComplete` resolves available consumers. Missing IDs remain available for later initialization.

`NPC.GetNPCData()` saves `NPC.ID`, and `NPCManager.GetNPC(string)` resolves case-insensitively. `PlayerCode` comes from `PlatformUser.GetUserID()` on Steam. The native host folder is Player_0, while other player folders use the code. The mod uses platform IDs throughout and skips empty identities.

The host owns persistence. Observers maintain a session-only set from native consumption RPCs. The native player path applies locally and to non-owner observers. S1API skips remote players, so an `ApplyEffectsToPlayer` postfix covers only those players. Product creation replicates effect IDs. The avatar and VO setters have no persistent network replication of their own.

For late joins, `JoinSync` uses the existing reliable `VariableDatabase.ReceiveValue` target RPC on `OnSpawnServer` to send one namespaced true marker per infected ID to that connection. The receiver accepts targeted markers on clients only. No native variable or second save file is created. A narrow prefix blocks client forwarding of that namespace at the native SendValue RPC logic. Generated logic methods are resolved by unique prefix. No additional networking library is required. All peers need matching content. Ordering during spawn, reconnects, conflicting mods and genuine client delivery remain untested.

## DualRuntime and portability

The template imports the pinned 0.1.0 local compiler. As in OnMyTerms v1.0.1, custom layouts validate the actual reference assemblies, loader files, GameAssembly hash against the generator config and adjacent version metadata. Standard layouts retain the compiler installation check. Design-time builds use the Mono snapshot in `obj/authoring`. Path mapping, deterministic compilation and disabling distribution PDBs and Source Link keep builds comparable across Git revisions.

The baseline IL2CPP module reproduced [S1Interop issue #5](https://github.com/ifBars/S1Interop/issues/5). It initialized 184 unrelated Unity event accessor repairs with local wrapper hashes and MVIDs. Lab Rats subscribes only to managed S1API lifecycle events. `ExcludeUnusedEventRepairs` removes only the generated event repair source after lowering. The standard runtime contract check remains. Cecil checks both the initializer and type references. A baseline DLL with repairs was rejected.

Revisit this exclusion before adding native subscriptions. Remove it when a tested compiler omits unrelated repairs or makes required repairs portable. Recheck the compiled module and launch on independently generated wrappers before claiming portability.
