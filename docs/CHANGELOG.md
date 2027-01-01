# Changelog

Curated, high-level entries — newest first. Update with every commit; commit
messages carry the detail, this file carries the narrative.

Repo scope (user-set): read/write memory and CALL game functions only — never
patches. All detour/patching code lives in FFXI.Hooks.

## Unreleased
- The library is no longer x86-only: 32-bit and 64-bit programs can both use it. `GetPartyMembers` and
  `GetPartyMember` no longer fail in a 64-bit program. SmokeTest is now 64-bit and needs the x64 .NET 10
  runtime. Checked against a 32-bit test process, not yet in game.
- Fixed `GetPartyMembers` and `GetPartyMember`, which always returned an empty 18th alliance member. The last
  record ends 4 bytes past the party block, and the bounds check required all of it although no field is that
  far back. `GetAllianceInfo` already counted that member. Checked offline, not yet in game.
- Chat and dialog text keeps Japanese characters whose second byte looks like a control code, such as 方, 会
  and 口. They were cut out or garbled together with their neighbours. Checked offline against every
  Shift-JIS character, not yet in game.
- New `ThirdParty.TrySetKey`: like `SetKey`, but reports when Windower's keyboard channel is unavailable or
  busy. `SetKey`, `KeyDown`, `KeyUp` and `KeyPress` still drop the event silently, as in EliteMMO.API, so
  a lost key-up could leave a key held. Checked against a simulated channel, not yet in game.
- 30 functions that did nothing now work, using addresses resolved at attach (docs/maps.md):
  event dialog, NPC trade, synthesis, selected item, quantity window, bazaar price, and fish
  stamina, parameters and time (read-only). Checked against the client's code and saved memory snapshots;
  live-verified, including a synthesis with an ingredient placed by the API, except for confirming a
  filled NPC trade (docs/live-checks.md). Fish writes are refused; `FightFish` remains a stub.
- Fixed `HasWeaponSkill`, `HasTrait` and `HasPetCommand`, which tested the wrong part of the
  ability mask. `HasWeaponSkill` in fact reported traits. `HasAbility` is unchanged.
- Behaviour change: `Fish.FightTime` is the time left in 1/60 s, as in EliteMMO.API, instead of
  the elapsed ticks.
- Behaviour change: `GetContainerMaxCount` returns the real number of usable slots (80 for a
  full-size bag) instead of 81 for every enabled bag, also for bags that are out of reach.
- Behaviour change: `GetContainerCount` no longer counts the placeholder in slot 0, so it matches the number
  shown in game. Callers must not use it as a loop limit: items can be in any slot up to 80.
- `DialogInfo` no longer throws on text without options. Options are split with the client's own rules, so a
  0x07 inside a two-byte character or control sequence no longer creates an extra option, and control
  sequences no longer leave stray characters in the question or options.
- New `DialogTools.GetVisibleOptions()`: the options as shown on screen. The game can hide options, so
  `DialogIndex` does not always match `DialogInfo.Options` (seen live with a Survival Guide).
- Read-only SmokeTest probes `known`, `bags` and `windows`, and `write-*` for the open window.
- `Player.ViewMode` reads the client's own first-person flag instead of a zoom value that
  stays at "third person" after the camera key is used. Setting it to 1 now switches to
  first person. The flag is located by signature. Live-verified.
- Fixed a client crash: the position and heading setters wrote to the wrong fields of the
  entity's wrapper object, and the heading overwrote its list pointer. Offsets now come from
  the client's own code, and nothing is written unless the wrapper matches the entity.
  Adds the read-only `SmokeTest <pid> position` probe. Heading is live-verified; X/Y/Z are not.
- Chat feed works again: accepts the CurePlease3 addon's tokenised messages as well as the
  older format, and listens on loopback only.
- Chat, menu-name and dialog text no longer throw on .NET 10; the 1252 and 932 code pages
  are taken from the code-pages provider without the host having to register it.
- `Chat.GetNextChatLine()` no longer repeats buffered lines after the player name was
  briefly unreadable.
- Player reads fail explicitly instead of returning zero-filled job data. Resolution
  verifies party identity as well as jobs, fully validates scan candidates before caching,
  serializes resolver access, and preserves valid job data through death and transient
  gear-driven HP/MP inconsistencies.
- Player-record resolution validates main/sub job against party slot 0, rejecting stale
  LuaCore lookalike records that previously produced incorrect jobs, HP/MP maxima, buffs,
  and stats; live-verified recovery from SAM10/SAM13 to WHM99/SCH59.
- Exact local buff remaining times via `Player.GetBuffTimes()`: 32 independent
  id/expiry slots from the client's 0x63 type-9 memory block, including duplicate
  song families and clock-wrap handling. The block and ready flag are resolved by
  a unique client-getter signature, with verified offsets as fallback. Adds the
  read-only `SmokeTest <pid> bufftimes` probe.
- Entity semantics documented (Structures.cs, docs/maps.md equivalents live in
  docs/autotarget-research.md): Status dword 0=idle / 1=engaged / 2=dormant /
  3=dead; corpses keep a valid ServerID for ~3 s after death; facing convention
  (ground plane X/Z, Y is height, bearing = -atan2(dZ, dX), live-calibrated);
  Type byte does not split ally/enemy; match party members to entities by slot,
  never by character ID.
- SetTarget support: signature-located target-write path for picking a target
  programmatically (no memory patching).
- SmokeTest probes: who, mobs, facing, deathwatch (struct diffs during kills),
  alive (discriminator baseline), party (member→entity slot mapping).
- docs/autotarget-research.md: full record of the targeting research incl. the
  OPEN issue — wrapper back-pointer (entity +A0) reads 0 for all entities in
  instanced wave-battlefield content, so wrapper-based targeting is passive there.
- Consolidated to .NET 10 (net10.0-windows) only; net48 target dropped.

## Committed
- Exemplar point reads for the current main job.
- IDisposable on EliteAPI for deterministic per-tab detach.
- Master level (per-job u8 array at Fx+0x9CE2C0) and job levels (player struct
  +0x7C); StatusEffect.Majesty; PartyMember field docs corrected (Index vs
  TargetIndex) — all live-verified.
- GEO-era status effects in the StatusEffect enum (508-519, 569, 584, 612).
- LuaCore ctx anchor located by signature scan at attach (a Windower LuaCore
  rebuild no longer breaks LuaCore-backed reads; fixed RVA kept as fallback).
  README now states the Windower 4 requirement honestly; docs/windower-dependency.md
  maps which features need LuaCore vs the Windower MMF vs nothing.
- Equipment table scan (content-signature, cross-validated against bags),
  HasAbility raw-id/resource-id acceptance, WS bits (wrong, see Unreleased), recast
  1/60 s units, cast-bar fast-cast semantics, enum fixes, new SmokeTest modes
  (maskdump, ability, equipscan, castbar).
- Attach failure throws a descriptive exception instead of returning null.
- Initial code commit.
