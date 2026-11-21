# Autotarget research — how targeting works in the FFXI client and how to hack it

Date: 2026-11-17. Status: **approach B WORKS** — the game's own target setter was
located (via the unpacked client + Ashita v4's public signature config), reverse
engineered, called via remote thread, and ported into FFXI.Memory
(`GameMemory.ResolveTargetFns` / `GameMemory.CallRemote` / `Native.SetTarget`).
Live-verified set + clear on retail (pid 17808).

## TL;DR

Targeting in FFXI is **almost entirely client-side**. The client picks targets
locally, keeps the current target in its own memory, and only tells the server what
it acts on. The strongest proof: Windower lua addons change your in-game target by
**injecting a fake incoming server packet (0x058 ASSIST)** — the client obeys it with
no server involvement at all. This means we can implement our own `SetTarget` in
FFXI.Memory (no Windower dependency) and build targeting logic far smarter than the
client's tab-cycling.

## What "autotarget" covers in the vanilla client

| Behavior | Where it runs |
|---|---|
| Tab / click selection | 100% client (cycles the entity array, sets the target struct) |
| `/targetnpc`, `/targetenemy`, `<stnpc>` etc. | 100% client (macro system picks an entity locally) |
| `/attack` with nothing targeted | Client picks the nearest enemy, then sends the action packet with that target |
| Target died → retarget | Client clears the target; vanilla does NOT auto-retarget |
| `/assist <name>` | The one server round-trip: server replies with 0x058 naming your new target |
| Config "autotarget" flags | Client config (packet 0x00DC / menu) |

## Packet evidence

- **0x058 incoming — `GP_SERV_COMMAND_ASSIST` (`RecvAssist`)**: fields Player (server
  id), Target (server id), Player Index. Tells the client "your target is now X".
  The Windower targeter addons ([xurion/ffxi-targeter](https://github.com/xurion/ffxi-targeter),
  [zpaav/AutoTarget](https://github.com/zpaav/AutoTarget)) synthesize this packet
  with `packets.inject` and the client switches targets — no outgoing traffic.
- **0x01A outgoing — `GP_CLI_COMMAND_ACTION`**: every action (attack, WS, JA, spell,
  item) carries an explicit target id chosen by the client. The server never selects
  targets for you.
- **0x0016 outgoing — `GP_CLI_COMMAND_CHARREQ`**: sent on target change to fetch
  target details for the target window.

Packet references: [atom0s/XiPackets](https://github.com/atom0s/XiPackets)
(world/server table: 0x0058 `GP_SERV_COMMAND_ASSIST` → `RecvAssist`;
world/client table: 0x001A ACTION, 0x0016 CHARREQ).

## Client memory — target struct (live-verified on the current client)

Already mapped in FFXI.Memory (`Engine/Instance.cs`, `Engine/DataSources.cs`):

- `FFXiMain.dll + 0x579924` → dword pointer **P** (target array/struct)
- Main target triple at **P+0x00** entity index (u32), **P+0x04** server id (u32),
  **P+0x08** entity pointer
- Untargeted state: index = 0, id = 0x04000000
- Sub-target: **Q = *(P+0x2F4)**; same triple at Q+0x00/+0x04/+0x08;
  sentinel 0x80FFFFFF when no sub-target
- Lock-on flag: **u32 at P+0x5C** (1 = locked on, 0 = not). Live-verified
  2026-11-17 by diffing the P block locked vs unlocked on the same target
  (pid 90616); only P+0x5C and the camera-angle/distance floats changed.
- The triple id field is the entity **ServerID (ent+0x78)**, NOT TargetID
  (ent+0x74). Live-verified: triple id 0x0106B00C == ent+0x78.

Reads are done (`GetTargetInfo`). **Raw writes to this block do NOT work and are
UNSAFE** (live-tested 2026-11-17, probe `settarget` mode):

1. Triple-only write (idx/id/entptr): lands, but the client ignores it and the
   struct reverts to the authoritative state on the next frame — this block is
   a **per-frame mirror**, not the source of truth.
2. Full-state write (triple + P+0x0C per-entity link node recorded from a real
   targeting of the same mob): reverted to the real target within a frame and
   **crashed the game client** seconds later. Do not write this block.

Confirmed by scanall experiment (2026-11-17): when the target changes, the only
locations that track it are the mirror triple (P+8), P+0x0C's node, and a heap
target-window object (vtable at Fx+0x336060; entity ptr at obj+0x50, name at
obj+0x1C, server id at obj+0x68, HPP at obj+0x6C). None of them drive the
client when written — authoritative targeting state lives elsewhere (likely in
the XiActor/player object) and is only set through the client's own code path.
`SetTarget` must therefore call game code (option B) or inject an 0x058 packet
via the addon (option C).

## SetTarget implementation options (ranked)

**A. Direct triple write.** ~~Write index/id/entity-pointer at P+0/4/8 ourselves.~~
**RULED OUT by live test (2026-11-17)**: the write lands and reads back
correctly, but the client never acts on it — no target arrow, no target window
change — and the struct is re-synced from authoritative state next frame. The
P block is a mirror produced by the targeting code, not its input.

**B. Remote-thread call into the game's own target setter.** ~~Find the
incoming-packet handler for 0x058~~ **DONE — and better than planned: we call the
target setter directly, no packet emulation needed.** The setter was found via
Ashita v4's public `ashita.pointers.ini` (`[target.settarget]`), whose pattern
matches the game's four target-picker wrappers (Tab etc.); each wrapper tail-calls
the real setter. See "The game's target setter (SOLVED)" below.

**C. Windower packet injection.** Proven and simple, but keeps the Windower
dependency we are trying to break. Fallback only (not needed — B works).

**D. Skip targeting entirely.** Send 0x01A actions with explicit targets. Fine for
spells/JA/WS, but auto-attack engage and `<t>` macros follow the client target —
and we have no native packet-send path today (the addon does this via Windower).

Recommendation: ~~A first~~ **B** (A ruled out live; B implemented and verified).

## The game's target setter (SOLVED — live-verified 2026-11-17)

Recovered from the unpacked client (`Dism\FFXiMain_unpacked.dll`, atom0s POL1
method — the 2015 unpacker still matches the current retail build byte-for-byte
modulo relocs) + Ashita v4's `config\ashita\ashita.pointers.ini`:

- **Setter** at `FFXiMain + 0x159110`: thiscall, `SetTarget(ecx = P, target, 1, 0)`,
  `ret 0xC`, al = success for the set path. `target == 0` clears (clear path returns
  al=0 even on success — verify by re-reading P+0x00 instead of trusting al).
- **Call-site signature** (Ashita's `[target.settarget]`):
  `8B0D???????? 83C408 85C9 74?? 85C0 74?? 6A00 6A01 50 E8` — 4 hits in the current
  client, all agreeing on the P global (`Fx+0x579924`) and the setter. The dword
  operand at match+2 is the P global; the rel32 at match+23 resolves the setter.
- **The setter does NOT take a raw entity pointer.** Its `target` argument is the
  game's *target-wrapper object* from the targetable-entity list:
  head global at `Fx+0x47E728`, next link at **node+0x54**, entity struct ptr at
  **node+0x70**. Validation (`Fx+0x15AC30`): `[wrapper+0x70]` (entity) must be
  non-null with a nonzero ServerID (`entity+0x78`); on success it stores the
  wrapper at slot+0xC — which is exactly what we had already observed as the
  mystery "link node" at **P+0x0C**.
- **List-iterator signature** (used to resolve the head global by scan):
  `56 8B35???????? 85F6 74?? 68???????? 8BCE E8???????? 84C0 74?? 8B7654` —
  unique hit; operand at match+3 = the head global.
- Live results (pid 17808): retarget mob A -> mob B (`al=1`, mirror triple + target
  window update instantly), clear (index 0 -> sentinel id 0x04000000), retarget
  back. No crash, no desync — the engine does all state updates itself.

## Who calls the setter (live-mapped via the setter detour's caller log)

The setter (Fx+0x159110) has 10 call sites; observed live during a kill test:

- **Fx+0x159FDA — strategy-dispatcher tail (this is the on-death AUTOTARGET path).**
  Called with flags (0,0). The dispatcher `ExecuteTargetStrategy(this=P, strategy)`
  at Fx+0x159DC0 has a 0x1C-entry jump table (Fx+0x159FFC): strategies range over
  picker-based picks (0x12-0x15, 0x1C call the picker), id-lookup (0x01 =
  assist/packet path via Fx+0x83620), direct queries, party-list picks (0x07-0x0E),
  mode-set commands (0x18-0x1B), and use-current (0x11/0x17). Its per-frame driver
  at Fx+0x159BC0 pulls pending requests from a queue (head global Fx+0x372F28
  area). NOTE: the observed on-death retargets did NOT call the picker core — the
  strategy used resolves its target another way (detouring the picker alone leaves
  autotarget untouched).
- **Fx+0x159275 — set-target-by-index** (entity array + entity+0xA0 back-pointer),
  called with flags (1,1); seen re-asserting the current target while engaged.
- Wrappers Fx+0x7A62D/0x7A66D/0x7A6AD/0x7A6ED = tab/F8 key handlers (picker +
  setter, flags (1,0)).
- Lock-on blocks retarget strategies: dispatcher guard checks P+0x5C & 3.
- **entity+0xA0 = back-pointer to the entity's target-wrapper** (verified live on
  all 11 list nodes) — O(1) wrapper resolution, no list walk needed.

## The autotarget detour (picker + setter override)

Two detours, installed/uninstalled together. **Code lives in the separate
FFXI.Hooks repo** (`src/TargetHook.cs` engine, `src/TargetHooks.cs` public API) —
FFXI.Memory only resolves the addresses and never patches game code:

1. **Picker detour** (Fx+0x83F20, unique sig `83EC5C B9???????? 56 E8`): returns
   our wrapper instead of the game's pick; passthrough when override is 0.
2. **Setter detour** (the real choke point — catches on-death autotarget too):
   logs every call (caller ring, args, flags) and swaps the wrapper argument when
   an override is set. Optional caller filter (e.g. only the dispatcher tail =
   override autotarget/commands but leave manual tab alone) — the dispatcher
   return address is resolved by signature at attach
   (`GameMemory.DispatcherRetAddr`, sig `53 32DB 85FF 74?? 6A00 6A00 57 8BCE E8`,
   unique in the current client, call target validated against the setter).

**Crash lesson (live, 2026-11-18, FFXiMain+0x15AC54):** never pin a wrapper pointer
in the override — wrappers are heap-recycled, and a stale wrapper faults the
setter's validator (`cmp [edi+0x78], 0x1000000` with edi = [staleWrapper+0x70]).
The caves instead store the entity **index + ServerID captured at SetOverride
time**; the stub resolves index -> entity -> wrapper fresh on every call and
validates (entity non-null, ServerID still matches — i.e. same spawn, slot not
recycled — wrapper non-null, wrapper+0x70 == entity). Any failure falls back to
passthrough. All of it runs on the game's own thread inside the detour, so the
resolution cannot race the game.

Harness: the standalone **AutoTarget** app in the FFXI.Hooks repo
(`AutoTarget.exe <pid> [--scope all|autotarget] [--mode nearest|off|<index>]`) —
installs both detours, keeps the override armed on the nearest eligible living mob
(SpawnFlags & 0x10, HP% > 0, coordinate-based distance with a configurable cap and
% wildcard exclusions), logs every target change, and uninstalls on exit. No eligible
candidate forces no target rather than falling back to the native picker. Default scope
is autotarget-only at both picker and setter, so manual tab targeting still works.

- The list contains the local player and NPCs too (subtype vtables differ:
  mobs/players `0x0BF51F40`, NPC `0x0BF51AA0`, plus empty nodes) — matching is by
  `node+0x70 == entity struct ptr`, no vtable/type checks needed.
- Ported into `Engine/GameMemory.cs` (`ResolveTargetFns` — sig-scan with
  all-sites-agree + prologue check, fail-safe 0 on mismatch; `CallRemote` — thunk
  + CreateRemoteThread plumbing) and `Engine/Native.cs` (`SetTarget` — wrapper
  walk + call + verify-by-result). SmokeTest mode: `SmokeTest <pid> settarget=<index>`.

## What "improved autotarget" buys us

With a native SetTarget, targeting stops being tab-cycle roulette:

- **Name-list nearest-first targeting** (what the lua targeters do) without the lua
  lag — the entity array is already read every tick, so selection is a pure C#
  filter+sort, and the set is one memory write or one remote call.
- **Real filters**: valid_target, HP% > 0, max distance, exclude slept mobs
  (status id in the entity), exclude mobs claimed outside the party (claim byte),
  prefer the monitored player's target (CurePlease GEO hate support), prefer
  closest-to-me vs closest-to-fight-center.
- **Instant retarget on kill** — vanilla leaves you untargeted until you act.
- **Stuck-target recovery** for EasyFarm-style loops: detect "engaged but out of
  range" and re-pick.

## Risks and notes

- Detection surface is low: targeting itself is invisible to the server; only the
  normal action packets (which already carry targets) go out. Injecting impossible
  targets (out of render range) is still client-local, but actions against them
  fail server-side anyway — and the wrapper list only contains entities the client
  currently considers targetable anyway.
- The remote-thread call runs on a fresh thread, not the game's main thread — this
  matches 15+ years of EliteAPI/Ashita practice and showed no instability in
  testing, but it is technically a data race with the render loop. If issues ever
  surface, queue the call onto the main thread (hook + syscall-style handoff).

## Next steps

1. ~~**Live test approach A**~~ **DONE — failed** (mirror struct, see above).
2. ~~Disassemble the 2020 EliteAPI.dll `SetTarget`~~ **DONE — not needed; the
   setter was recovered from the unpacked client + Ashita's public sig config.**
3. ~~Locate the lock-on flag~~ **DONE: u32 at P+0x5C** (wired into
   `BuildTargetOut` o[0x4F] LockedOn).
4. ~~Find a working SetTarget~~ **DONE — option B implemented in FFXI.Memory**
   (sig-scanned game setter + wrapper-list walk + remote-thread call).
5. Document exactly when CHARREQ fires (target window population).
6. Build the smarter selection layer on top (nearest/claimed/name filters) —
   C#-side, then one `SetTarget` call per pick.

## Facing / heading convention (live-calibrated 2026-11-18)

Needed by AutoTarget's "prefer facing direction" option.

- Ground plane is **X/Z**; Y is the height axis.
- Facing bearing from A to B: **`-atan2(Bz-Az, Bx-Ax)`** — i.e. the entity struct's
  `H` equals `-atan2(dZ, dX)` of the movement direction while running.
- Verified with ~10 running samples on pid 96724 (bearing of the movement vector vs
  `H` each second; errors ~0.05 rad) plus two stationary lock-on samples that matched
  exactly (0.000 and 0.04 rad).
- Note: plain targeting does NOT rotate the character; several "target acquired but
  not locked" samples showed `H` uncorrelated with the target bearing. Only actual
  lock-on/engage tracking (and movement) pins `H` to the target bearing.

SmokeTest modes added for this: `who` (login/entity sanity), `mobs` (full entity
scan by monster flag), `facing` (1 Hz bearing-formula calibration dump).

## Alive/spawned discrimination (live-verified 2026-11-18, wave battlefield)

Deathwatch probe (raw struct diffs during kills) + baseline dump + party probe:

- **Status dword at entity+0x16C** (mapped in EntityEntry as `Status`): for mobs,
  **0 = idle, 1 = engaged, 2 = dormant/inactive, 3 = dead**. Flips 1 -> 3 at the
  exact tick HP% hits 0 (observed on two kills). Dormant objects (inactive
  Incarnation Icons) sit at 2 with HP% 0 or junk >100.
- **A corpse keeps ServerID, entity pointer, wrapper, name and HP%=0 valid for
  ~3+ seconds after death** (then the struct "falls" — distance explodes — and
  despawn zeroes ServerID/+0xEE type byte/speed fields). Identity checks alone
  therefore redirect onto corpses: this was the live "autotarget picked the mob
  we just killed" bug. Fix (FFXI.Hooks TargetHook): both stubs and SetOverride
  now also require hp% (entity+0xEC) in 1..100 AND status (entity+0x16C) < 2.
- HP% (entity+0xEC) tracks live for any mob being fought nearby (smooth decline
  observed while an alliance killed it), not only for self-engaged mobs.
- SpawnFlags bit 0x10 does NOT discriminate: allies, mechanics objects and
  corpses all carry it. Type byte (+0xEE) does not split ally/enemy either
  (observed type 1 and 2 on enemies, 2 on a live ally NPC, 0 on players).
- Party/alliance member list (PartyTools): `TargetIndex` = member's own entity
  slot (live-verified, 18-member alliance incl. trusts); member `ID` is the
  character id namespace (e.g. 0xFFE3) which does NOT match instance-namespace
  entity ServerIDs (0x0112xxxx) for NPCs — match members by slot, never by ID.
- ClaimID (+0x08 in EntityEntry) on corpses = character id of whoever had claim.
- SmokeTest probes added: `deathwatch` (struct diff during kills), `alive`
  (discriminator baseline dump), `party` (member list -> entity slot check).

## OPEN: wrapper list unpopulated in instanced content (needs re-examination)

Observed 2026-11-18 in the wave battlefield (Squadron/Regiment/Volte instance):
the wrapper back-pointer (entity+0xA0) was **0 for every entity scanned** —
200+ slots including close, valid, attackable enemies. Implication: the game's
targetable-wrapper list is either not populated, range-gated differently, or
built on demand in instanced content. Since both detours validate
entity->wrapper before redirecting, the override is fully passive (always
passthrough) in such zones. SetTarget likely fails there too (same wrapper
walk). Re-examine:
- Does tab-targeting work normally in those zones? If yes, find where its
  targetable list actually lives (different head? lazy build on tab press?
  per-content list?).
- Does the back-pointer populate once an entity is tab-targeted at least once?
- If instanced zones genuinely lack the wrapper machinery, the detour design
  needs a fallback validation path for them (or accept passthrough there and
  document the limitation).
- Debug/log modes are unaffected (pure reads).
