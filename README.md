# Lab Rats

*Hyland Point is your laboratory.*

Sell a customer a batch of **Infected** and they'll turn up for work tomorrow green, groaning and still happy to do business. They'll stay that way until you get them to take **Antidote**.

You can try your own supply, too. Players get the zombie look. Only NPCs get the voice. Infection leaves movement and daily routines alone, and it doesn't spread by touch.

## Install

Lab Rats 1.0.0 targets **Schedule I 0.4.9 on Windows**. Pick the download for your Steam branch. If you're unsure, look for `Game Type` in `MelonLoader/Latest.log`.

| Steam branch | Download |
| --- | --- |
| Default (IL2CPP) | [LabRats-1.0.0-Il2cpp.zip](packages/LabRats-1.0.0-Il2cpp.zip) |
| Alternate (Mono) | [LabRats-1.0.0-Mono.zip](packages/LabRats-1.0.0-Mono.zip) |

1. Back up your save. Install [MelonLoader](https://github.com/LavaGang/MelonLoader) and run the game once, then close it.
2. Extract [S1API.Forked 3.3.0](https://github.com/ifBars/S1API/releases/tag/v3.3.0) into the folder containing `Schedule I.exe`. Keep the supplied `Mods`, `Plugins` and `UserLibs` folders together. On IL2CPP, check for `UserLibs/S1Interop.Runtime.dll`.
3. Remove any older `LabRats_*.dll` from `Mods`. Extract **one** Lab Rats ZIP beside `Schedule I.exe`. You should have a single Lab Rats DLL in `Mods`.

On startup, look for `[Lab_Rats] Hyland Point is your laboratory.` in `MelonLoader/Latest.log`.

## Mix a batch

Already making **Zombifying**? Add **Gasoline** to get **Infected**. Set half aside, then add **Paracetamol** to the rest for **Antidote**. That last step replaces Infected, so keep the batches separate.

<details>
<summary>Full recipe from OG Kush</summary>

Start with OG Kush at a regular mixing station. Use the result of each row as the input for the next.

| Step | Add | Check the label for |
| --- | --- | --- |
| 1 | Chili | Spicy |
| 2 | Energy Drink | Euphoric |
| 3 | Battery | Zombifying |
| 4 | Gasoline | Infected |
| 5 | Paracetamol | Antidote |

This route uses the default mixing map. Randomized maps, saved recipes and other mixing mods can change the result. Check the label before you sell.

</details>

## Give someone the cure

**Hand over just the Antidote.** The game picks the first item in a deal for the customer to consume. If you put something else first, they may walk away with the cure still in their pocket.

Samples, direct sales, scheduled deals and dealer sales can all deliver a dose. The effect kicks in when the customer consumes it. Just stocking a dealer's inventory won't infect anyone.

Infection survives sleep, other products and save reloads. Repeat doses don't stack. One cure clears one person's infection.

**Still green?** The game's own Zombifying effect runs on a timer. Antidote clears the Lab Rats infection, and any active Zombifying effect wears off on its usual schedule. Other effects can temporarily change eye color or voice pitch. Check up close, since distant NPCs can look normal.

## Saves and co-op

You can use an existing save. Each slot keeps its own infections. **Co-op is experimental.** The host saves everyone's infections. Use the same Lab Rats and S1API versions on every machine.

**Before uninstalling**, back up the slot, cure anyone you want to keep healthy and clear out your stock. Close the game and remove the Lab Rats DLL. Saved recipes and product definitions can still reference the custom effects. Saving again without the mod can permanently strip those effects. Restoring a pre-mod backup is the safest way back.

---

Lab Rats by **sxmxc** · [Changelog](CHANGELOG.md) · [Build from source](docs/development.md) · [How it works](docs/implementation-notes.md) · [Playtesting](docs/testing.md)
