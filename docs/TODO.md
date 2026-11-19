# TODO

Planned work, roughly in priority order. Move entries to CHANGELOG.md when done.

## Open issues
- Instanced content: wrapper back-pointer (entity +A0) reads 0 for every entity
  in the wave battlefield, so wrapper-based targeting is fully passive there.
  First probe: SmokeTest "alive" before/after tab-targeting, normal zone vs
  instance. See docs/autotarget-research.md (OPEN section).

## Hybrid architecture (break the Windower dependency, after Cure-Please ships)
- Native sources to replace LuaCore-anchored reads, in priority order: buffs,
  recasts, spell/ability masks, inventory bags, SendString. Split readers behind
  a provider interface once a second source exists. Full plan:
  docs/windower-dependency.md.

## Research backlog
- Re-evaluate atom0s' 2015 unpacking-FFXiMain article against the current client
  (over 10 years old; may no longer be relevant).

## Low
- XML doc coverage sweep (per-function summary/param/returns).
