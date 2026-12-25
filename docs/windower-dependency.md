# Windower dependency — map and removal plan

Design-level rationale and phasing: **Cure-Please/docs/hybrid-architecture.md**.

Status: **Windower 4 is a hard runtime requirement today.** This document maps
exactly what depends on it, why that trade was made, and the plan to lift it.
Removal is deliberately deferred until Cure-Please reaches a releasable state;
this file is the plan so the work can start cold later.

## Why LuaCore anchoring exists (the trade)

All of the data below exists in the plain game client too (the original
EliteAPI.dll read it natively — proven by the 2020 build in the Dism folder,
which loads standalone but returns garbage today because its fixed FFXiMain
offsets went stale). Native offsets move with every monthly client update;
somebody has to re-find them. Anchoring on Windower's LuaCore.dll outsources
that treadmill: Windower re-maps the game every month, and LuaCore's ctx
layout changes only when LuaCore itself changes.

The ctx-global RVA (`0x1CB710` at time of writing) is additionally
signature-scanned at attach (`GameMemory.FindLuaCtxRva`, pattern from
LuaCore's `get_player`: `8B 1D ?? ?? ?? ?? 8B 43 40 80 38 00`, unique in
.text), so even LuaCore rebuilds do not break the anchor. The ctx sub-struct
offsets (`ctx+0x3C` player, `ctx+0x50` bags, `ctx+0x230` recasts, …) remain
fixed values — see "Remaining fragility" below.

## Dependency map

LuaCore-anchored (dead without Windower):

- Player struct: name, buffs, HP/MP, jobs (`ctx+0x3C`) — via `Instance.Ctx`
- Known-spell / known-ability / weapon-skill masks (`ctx+0x04` obj)
- Bags / inventory, and the equipment-table scan anchors on the bag struct (`ctx+0x50`)
- Ability recasts (`ctx+0x230`/`+0x234`), spell recasts (`ctx+0x238`)
- Zone/weather (`ctx+0x40`), game clock (`ctx+0x0C`), alliance info (`ctx+0x248`), menu struct (`ctx+0x38`)

Windower shared memory (dead without Windower):

- `SendString` / `TrySendString` (all `/ma` `/ja` commands) — `WindowerMMFKeyboardHandler_<pid>`.
  The latter reports unavailable channels and the 100 ms busy timeout instead of silently
  dropping the command; the original void API remains for compatibility.
- `SetKey` / `TrySetKey` (key presses) — the same section, with the same difference between the two.
- Chat feed and console capture — `WindowerMMFTextHandler` / `WindowerMMFConsoleHandler_<pid>`

Loader-independent (work on any client, incl. bare/Ashita):

- Bag capacity, dialog, trade, synthesis, quantity, selected-item and gil windows,
  and the fish record: resolved at attach in FFXiMain.dll (`ClientAnchors`).
- Entities, party struct, follow state/destination, cast bar, target, and local
  buff remaining times — anchored in FFXiMain.dll (game-version-sensitive instead).
  Buff expiry addresses are signature-resolved at attach; presence ids still use LuaCore.

## Removal plan (after Cure-Please release)

In priority order — highest value, best-documented first:

1. **Player buffs** (`Player.GetPlayerInfo().Buffs`). The client renders the
   buff bar natively; the array is one of the best-known FFXiMain structures
   (the legacy EliteAPI buff layout is in the Dism session notes). Unlocks
   Cure/Debuff/Bard presence detection on bare clients.
2. **Recasts** (spell + ability arrays). Needed by every module's gating.
3. **Known-spell / ability masks.** The client's spell menu reads these
   natively; find the native mask the menu code uses. Candidate for abilities:
   Fx+0x9E0A2C (docs/maps.md, "Known-ability mask").
4. **Bags / inventory.** Large but mechanical; the equipment-table scan can
   then drop its LuaCore anchor too. Both are located: docs/maps.md, "Inventory block".
5. **SendString without Windower.** The client has a native text-input
   buffer (the original EliteAPI wrote to it). Until this exists, casting
   stays Windower-only even with all reads native.
6. **Provider split.** Once any native source exists beside the LuaCore one,
   introduce a provider interface behind `GameMemory` (Windower / native /
   eventually AshitaCore) so consumers stop caring. Do this when the second
   provider lands, not before — no speculative abstraction.

Each port goes in `docs/maps.md` with provenance, verified live via SmokeTest
like every other offset.

## Remaining fragility (accepted, documented)

- The ctx sub-struct offsets (`+0x3C`, `+0x50`, `+0x230`, …) are still fixed
  values. A LuaCore layout change would break them all at once; the failure
  mode is reads returning null/zero, not crashes. Mitigation if it ever
  happens: derive them from LuaCore's own `get_*` function bodies (the Dism
  `luacore_re/` dumps show each field's access site — pattern-scan those
  functions the same way the ctx-global is scanned now).
- SmokeTest's standalone diagnostic modes (`equipscan`, `maskdump`) hardcode
  the old RVA by design — they are ground-truth references, not consumers of
  the library path.
- FFXiMain-anchored features (cast bar, entities, …) remain
  game-version-sensitive; that is unchanged and orthogonal.
