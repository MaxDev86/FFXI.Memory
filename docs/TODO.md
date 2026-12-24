# TODO

Planned work, roughly in priority order. Move entries to CHANGELOG.md when done.

## Open issues
- Not live-tested: confirming an NPC trade filled by `SetTradeItem`, clearing a trade or
  synthesis slot, and writing an entity's X/Y/Z.
- Instanced content: wrapper back-pointer (entity +A0) reads 0 for every entity
  in the wave battlefield, so wrapper-based targeting is fully passive there.
  First probe: SmokeTest "alive" before/after tab-targeting, normal zone vs
  instance. See docs/autotarget-research.md (OPEN section).

## Hybrid architecture (break the Windower dependency, after Cure-Please ships)
- Native sources to replace LuaCore-anchored reads, in priority order: buffs,
  recasts, spell/ability masks, inventory bags, SendString. Candidates for the ability mask
  (Fx+0x9E0A2C) and bags (P+0x9868) are in docs/maps.md. Split readers behind
  a provider interface once a second source exists. Full plan:
  docs/windower-dependency.md.

## Still missing compared with EliteMMO.API
- Writing fish stamina and time: refused until the fish record can be protected from being freed.
- `FightFish`: target field not proven, see docs/maps.md "Fish record".
- `GetString` / `GetStringIndex`, the on-screen text objects and `FlushCommands`: no source yet.
- Auction house listings: left out by decision (docs/maps.md).
- Login status only reports 0 and 2; `LimitMode` is a best guess; the resources lack the newest items.
- `GetSpellRecast` returns the client's raw counter; its unit is not confirmed.

## Research backlog
- Read equipment from the inventory block (P+0x19A54) instead of scanning memory for it.
- Re-evaluate atom0s' 2015 unpacking-FFXiMain article against the current client
  (over 10 years old; may no longer be relevant).

## Low
- XML doc coverage sweep (per-function summary/param/returns).
