# Playtesting Lab Rats

Start on the default IL2CPP branch, then repeat on alternate Mono. Use a backed-up save and the [ZIP for that branch](../README.md#install). For a clean test, load only MelonLoader, S1API and Lab Rats.

## Two customers and one cure

Keep one customer infected as a control. That makes it easy to spot a cure that clears the whole save or a reload that loses every infection.

1. **Start the game.** Check `MelonLoader/Latest.log` for `[Lab_Rats] Hyland Point is your laboratory.` and any patch warnings. Load a slot that has never used Lab Rats. Everyone should look normal.
2. **Make both products.** On the default mixing map, start with OG Kush. Add Chili, Energy Drink and Battery in order. Check for Zombifying. Add Gasoline and check that Infected replaces it. Split the batch. Add Paracetamol to one half and check that Antidote replaces Infected.
3. **Infect two customers.** Give one an accepted sample and sell to the other. Watch each consume the product. Inspect their skin, expression, pupils and voice up close. Both should walk at normal speed and keep their schedules.
4. **Wait it out.** Give one customer an unrelated product. Let the temporary effects expire, sleep and save. Quit the game completely and reload. Both customers should still look and sound infected. Check the stored products and discovered recipes too.
5. **Cure one customer.** Hand over Antidote alone. After consumption, that customer's usual appearance and voice should return. The second customer should stay infected. Save again.
6. **Change slots.** Load another save without leaving the game. Neither customer should inherit the infection. Return to the first slot. Only the second customer should still be infected.
7. **Try it yourself.** Consume Infected, check your reflection, sleep and reload. Your appearance should persist without a movement penalty. Take Antidote and check the mirror again.

## Cases worth repeating

| Try this | What to watch for |
| --- | --- |
| Reject an offer, stock a dealer, then complete a dealer sale and a scheduled deal | Only consumption changes the customer. In a mixed handover, the first item determines the dose. |
| Repeat a dose, cure twice, then reinfect | One cure clears repeated infections. An extra cure does nothing. Reinfection still works. |
| Compare ordinary Zombifying with Infected | Vanilla slowdown and appearance expire normally. Antidote leaves any active vanilla Zombifying effect to run its course. |
| Combine infection with Bright-Eyed, Electrifying or Shrinking | Check tint and pitch during use, after cure and after expiry. Watch for unwanted resets. |
| Change clothing, knock out and revive an NPC, or leave and return to the area | The active avatar recovers its infection. Hair, outfit and unrelated effects should survive. |
| Repeat the recipe with automated stations, saved recipes and other product types | Compare labels before and after packaging, naming, selling and reloading. Record the mixing map if results differ. |
| Mix at the eight-effect limit or add Zombifying to an Antidote batch and mix again | A new result should never contain both custom effects. If another mod supplies both, Antidote wins in either order. |

## Co-op

Use matching versions on the host and client. Compare both screens at each step.

- [ ] Join before the first sale. Have each player infect and cure a customer. Check that both players see and hear the same changes.
- [ ] Infect both players, then cure only one. Compare local reflections with the other player's view.
- [ ] Disconnect a client. Infect one customer and cure another while they're away. Reconnect and check both customers, including one outside the spawn area.
- [ ] Save on the host, quit both games and reconnect. Check the same customers and players again. Have the former client host a separate slot and check for leaked infections.

## Check the distribution

Run `just verify` on the [build machine](development.md). On another IL2CPP installation, let MelonLoader generate its own wrappers. Install the **same ZIP** and repeat the two-customer test. A rebuild on the second machine can hide a portability problem. Check the log for `S1IC040`, module initialization errors and failed Harmony patches.

## Reporting a failure

Include the game patch, Steam branch, Lab Rats, MelonLoader and S1API versions, other active mods, and the first step that differed. For co-op, say who hosted, who handed over the product and when the client joined.

For more detail, enable `DebugLogs` under `LabRats` in MelonPreferences before launching. Capture the relevant lines from `MelonLoader/Latest.log` before restarting. Redact player IDs and personal paths before sharing.
