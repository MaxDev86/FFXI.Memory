# Native output maps (extracted via unicorn marker-emulation, Dism\emulate_*.py)

> Note: this project was renamed from EliteMMO.Managed to **FFXI.Memory** (2026-11-13).
> References below to the original EliteMMO.API product are historical attribution and remain as-is.

Convention: `out+X <- src+Y` means the native getter copies source bytes at Y into
the output buffer at X. Source addresses are relative to the source struct base.

LIVE CORRECTIONS (2024-11-12, verified against running client):
- The 0x8B8 party block is INLINE at gb+0x664C90 (not behind a pointer);
  own entity index dword at gb+0x664C90+0x1C.
- The entity pointer array is INLINE at gb+0x481CA0 (element 0 is null);
  E = *(gb+0x481CA0 + index*4).
- Party member jobs are at rec+0x69..0x6C (one byte earlier than first emulation pass).
- Entity HealthPercent = byte E+0xEC, ManaPercent = byte E+0xED,
  Type = byte E+0xEE, Race = byte E+0xEF (sentinel-verified; MPP byte is junk
  for PCs in practice, matches original behavior).
- Zone id = member 0 zone word of the party block (rec0+0x2E).

## GetPartyMembers -> PartyMember[18], 56 bytes each (verified vs live data)

Source: party block 0x8B8 bytes inline at gb+0x664C90; record(i) at +0x04+i*0x7C.
The block ends 4 bytes before the nominal end of record 17 (0x840 + 0x7C = 0x8BC), so bounds checks must
use the bytes actually read (through +0x76), not the record size.

| out off | field            | source            |
|---------|------------------|-------------------|
| 0x00    | Index (u8)       | rec+0x00          |
| 0x01    | MemberNumber(u8) | loop index i      |
| 0x02    | Name[18]         | rec+0x02          |
| 0x14    | ID u32           | rec+0x14          |
| 0x18    | TargetIndex u32  | rec+0x18          |
| 0x1C    | CurrentHP u32    | rec+0x20          |
| 0x20    | CurrentMP u32    | rec+0x24          |
| 0x24    | CurrentTP u32    | rec+0x28          |
| 0x28    | CurrentHPP u8    | rec+0x2C          |
| 0x29    | CurrentMPP u8    | rec+0x2D          |
| 0x2A    | Zone u16         | rec+0x2E          |
| 0x2C    | FlagMask u32     | rec+0x34          |
| 0x30    | MainJob u8       | rec+0x69          |
| 0x31    | MainJobLvl u8    | rec+0x6A          |
| 0x32    | SubJob u8        | rec+0x6B          |
| 0x33    | SubJobLvl u8     | rec+0x6C          |
| 0x34    | Active u8        | rec+0x76          |

## GetEntity -> EntityEntry, 0xBC bytes

Source: entity pointer array inline at gb+0x481CA0; E = element[index];
0x238-byte struct at E.

| out off | field             | source   |
|---------|-------------------|----------|
| 0x00    | TargetID u32      | E+0x74   |
| 0x04    | ServerID u32      | E+0x78   |
| 0x08    | ClaimID u32       | E+0x188  |
| 0x0C    | TargetingIndex u16| E+0x1F8  |
| 0x0E    | Name[25]          | E+0x7C (25-byte field, null-trimmed) |
| 0x27    | HealthPercent u8  | E+0xEC (sentinel-verified) |
| 0x28    | ManaPercent u8    | E+0xED (sentinel-verified; junk for PCs) |
| 0x2C    | X f32             | E+0x04   |
| 0x30    | Y f32             | E+0x08   |
| 0x34    | Z f32             | E+0x0C   |
| 0x38    | H f32             | E+0x18   |
| 0x3C    | Distance f32      | E+0xD8   |
| 0x40    | Speed f32         | E+0x15C  |
| 0x44    | SpeedAnimation f32| E+0x9C   |
| 0x48    | Status u32        | E+0x16C  |
| 0x4C    | WarpPointer u32   | E+0xA0   |
| 0x50    | PetOwnerID u32    | resolved local-pet owner; zero when unavailable |
| 0x54    | PetIndex u16      | E+0x1FA  |
| 0x56    | Type u8           | E+0xEE   |
| 0x58    | SpawnFlags i32    | E+0x1D0  |
| 0x5C    | Race u8           | E+0xEF   |
| 0x5E    | Face u16          | E+0xFC   |
| 0x60    | Head u16          | E+0xFE   |
| 0x62    | Body u16          | E+0x100  |
| 0x64    | Hands u16         | E+0x102  |
| 0x66    | Legs u16          | E+0x104  |
| 0x68    | Feet u16          | E+0x106  |
| 0x6A    | Main u16          | E+0x108  |
| 0x6C    | Sub u16           | E+0x10A  |
| 0x6E    | Ranged u16        | E+0x10C  |
| 0x70    | ModelSize f32     | E+0x204  |
| 0x74    | CostumeID u16     | E+0x166  |
| 0x78    | Render0000 u32    | E+0x120  |
| 0x7C    | Render0001 u32    | E+0x124  |
| 0x80    | Render0002 u32    | E+0x128  |
| 0x84    | Render0003 u32    | E+0x12C  |
| 0x88    | Render0004 u32    | E+0x130  |
| 0x8C    | ActionTimer1 u16  | E+0x11C  |
| 0x8E    | ActionTimer2 u16  | E+0x11E  |
| 0x90    | FishingTimer u16  | E+0x1DC  |
| 0x92    | Animations[40]    | E+0x190  |

`PetOwnerID` is resolved read-only from the local-pet struct at Fx+0x4840D0, not copied from E+0xE8. Live inspection disproved the earlier owner-pointer assumption: Player 1's E+0xE8 pointed to a record named Home Point #1, while Carbuncle's was zero. Resolution requires the pet struct's pet index (+0x10) and pet server ID (+0x18) to match the requested entity, then validates the owner entity index (+0x0A), owner server ID (+0x0C), and owner's reverse PetIndex at E+0x1FA. Other players' pets and failed/stale reads return zero; packet capture remains the authoritative cross-client ownership source.

LIVE-VERIFIED 2026-11-26: Carbuncle at entity index 2246/server ID 16914886 returned PetOwnerID 65507 (Player 1), matching incoming 0x068. Player 1 returned zero, and a full 2,303-slot scan found only Carbuncle with an owner ID. No memory writes were performed.

Setters (from getter_semantics.md): SetSpeed -> WPM float E+0x15C;
the position setters are described below.

### Position setters
Q=*(E+0xA0), the entity's wrapper object (see autotarget-research.md). Fields:
+0x34 X, +0x38 Y (height), +0x3C Z, +0x48 H, **+0x54 next wrapper in the list**, +0x70 E.

- Provenance: the unpacked client's sync routine at Fx+0x8B22D copies Q+0x34/38/3C/48 to
  E+0x04/08/0C/18. The old EliteAPI.dll SetHPosition (RVA 0x6ABC0) also writes Q+0x48.
- Heading live-verified 2026-12-23 through EasyFarm (the character runs and acts without a
  crash). X/Y/Z are NOT yet live-verified. `SmokeTest <pid> position` compares both sides without writing.
- Earlier revisions wrote X/Y/Z/H to +0x48/4C/50/54: getter_semantics.md mislabels
  SetHPosition as SetXPosition (RVA 0x6B4D8) and the rest was extrapolated. The heading
  landed in the next pointer and crashed the client at Fx+0x82EA8 (dump, 2026-12-23).

## GetTargetInfo -> TargetInfo, 0x50 bytes

Source: P = *(gb+0x579924). CURRENT CLIENT (live-verified 2026-11-12 targeting another player):
main target triple at P+0x00/P+0x04/P+0x08; untargeted state is index=0, id=0x04000000.
v8 read the main target at Q+0x28 of the sub-struct - that is stale (sentinel 0x80FFFFFF).
Q = *(P+0x2F4) is now treated as the SUB-target struct only; sentinel 0x80FFFFFF = none.

| out off | field                  | source   |
|---------|------------------------|----------|
| 0x00    | TargetIndex u32        | P+0x00   |
| 0x04    | TargetId u32           | P+0x04   |
| 0x08    | TargetEntryPointer u32 | P+0x08   |
| 0x0C    | TargetName[25]         | from entity record lookup of TargetId (engine: via entity array) |
| 0x25    | TargetHealthPercent u8 | same lookup |
| 0x28    | SubTargetIndex u32     | Q+0x00   |
| 0x2C    | SubTargetId u32        | Q+0x04   |
| 0x30    | SubTargetEntryPointer  | Q+0x08   |
| 0x34    | SubTargetName[25]      | entity record lookup |
| 0x4D    | SubTargetHealthPercent | entity record lookup |
| 0x4E    | HasSubTarget bool      | sub index valid (not 0, not 0x80FFFFFF) |
| 0x4F    | LockedOn bool          | TODO: lock-on flag location unknown on current client (always 0) |

## GetPlayerInfo -> PlayerInfo, 0x10E bytes (from emulate_playerinfo.py)

Fill from LuaCore player struct pb (see src\Engine\Instance.cs):
HPMax=pb+0x60, MPMax=pb+0x6C, jobs=pb+0x94/0x98/0x9C/0xA0,
Buffs short[32] @out+0xCE = pb+0x1C (32 x u16, 0x00FF=empty).
VERIFIED LIVE 2026-11-13: full-memory scan anchored on in-game buffdump ground truth
(Protect=40/Shell=41 + 20 more) located the array at pb+0x1C exactly; marshal layout
of out+0xCE confirmed via reflection.

Player-record resolution cross-checks entity index, main/sub job, character ID, and
name against party slot 0 (jobs at record +0x69/+0x6B). This rejects stale lookalike
records with a matching entity index and plausible vitals. VERIFIED LIVE 2026-11-21
on PID 92524: the initial ctx+0x3C record reported SAM10/SAM13, HPMax 1285 and
entity-index-like buff values while party slot 0 reported WHM99/SCH59; job validation
redirected the scan to the real record with HPMax 4273 and valid buffs. Direct, cached,
and content-scanned records now receive full identity validation before being returned
or cached, and reads on one attachment are serialized. Dead players (HP 0) and transient
HP/MP-above-max gear transitions do not invalidate an otherwise verified record. A failed
`Player.GetPlayerInfo()` read returns null rather than a zero-filled `PlayerInfo`.

Extended fields come from the live 0x438-byte player-info struct at
**FFXiMain+0x4867E8** (verified live on two clients; job bytes at s+0x08/0x0A must
match pb jobs as a staleness check). v8 instead read FFXiMain+0x3FB000, which the
current retail client leaves ZEROED (v8 returns zero stats — we beat parity here).
Copy map (marker-emulated from v8's copy code, offsets within the 0x438 struct):
identity for out+0x0C..0x45; Nation/Residence = s+0x4C/0x4D; Homepoint u32 = s+0x46;
CombatSkills 48xu16 = s+0x6C; CraftSkills 15xu16 = s+0xCC; LimitPoints = s+0x1EE;
**MeritPoints = s+0x1F0** (verified live: tracked 75 -> 60 after a spend; v8's s+0xF0
is stale on the current client); LimitMode = s+0x1F1 (best-guess, unverified).
Also found nearby: MasterLevel byte = s+0x61, ExemplarPoints u32 = s+0x64,
NextMLevelExp u32 = s+0x68.

| out off | field |
|---------|-------|
| 0x00 | HPMax u32 |
| 0x04 | MPMax u32 |
| 0x08-0x0B | MainJob/MainJobLevel/SubJob/SubJobLevel u8 |
| 0x0C/0x0E | ExpCurrent/ExpNeeded u16 |
| 0x10 | Stats 7xi16 |
| 0x1E | StatsModifiers 7xi16 |
| 0x2C/0x2E | Attack/Defense i16 |
| 0x30 | Elements 8xi16 |
| 0x40/0x42/0x44 | Title/Rank/RankPoints u16 |
| 0x46/0x47 | Nation/Residence u8 |
| 0x48 | Homepoint u32 |
| 0x4C | CombatSkills 48xu16 |
| 0xAC | CraftSkills 15xu16 |
| 0xCA | LimitPoints u16 |
| 0xCC | MeritPoints u8 |
| 0xCD | LimitMode u8 |
| 0xCE | Buffs short[32] |

## Allocated merit ranks (LuaCore, live-verified)

`Player.GetMeritRank(jobId, meritGroup, meritIndex)` reads allocated ranks from
**M = *(ctx+0x44)**. LuaCore's `get_player` passes this pointer to its merit-table
builder (current DLL RVA `0x92DA0`), whose named fields establish the layout. The
context global itself is still resolved by `GameMemory.FindLuaCtxRva`.

The block has 22 job records per group, 0x20 bytes each, indexed by the standard
job id (1 = WAR .. 22 = RUN). Each rank is one byte and `meritIndex` is zero-based:

| group | rank address |
|-------|--------------|
| I | M + 0xC0 + (jobId - 1) * 0x20 + meritIndex |
| II | M + 0x400 + (jobId - 1) * 0x20 + meritIndex |

Examples established directly by LuaCore's field names: BRD Group I starts at
M+0x1E0 (`lullaby_recast`, `finale_recast`, `minne_effect`, `minuet_effect`,
`madrigal_effect`); BRD Group II starts at M+0x520 with Nightingale at index 0
and Troubadour at index 1. WAR/RUN record boundaries and every other job's named
first field follow the same formulas.

VERIFIED LIVE 2026-11-20 on PID 92524: public API reads BRD Group I indices 3/4
as 5/5 and Group II Nightingale/Troubadour as 5/5. `SmokeTest.exe <pid>
merits[=jobId]` dumps both records through the public API. A return of 0 can mean
unallocated or unreadable; invalid job/group/index inputs also return 0.

## Local buff remaining times (FFXiMain, live-verified)

`Player.GetBuffTimes()` reads the client's incoming 0x63 type-9 block directly.
The unpacked client's handler at Fx+0x99270 copies 0xC0 bytes to Fx+0x486AB4;
bit 0x10 at Fx+0x4869D4 marks that data ready. `GameMemory.ResolveBuffBlock`
re-derives both addresses from the unique getter signature at Fx+0x99230 and
uses those verified offsets only as fallback.

| block off | contents |
|-----------|----------|
| 0x00 | 32 status-effect ids, u16 each |
| 0x40 | 32 expiry timestamps, u32 each, 60 Hz Vana'diel clock |

A zero timestamp terminates the populated slots. Duplicate ids retain separate
expiry times. Remaining seconds are the signed, wrapping timestamp delta divided
by 60, rounded down and clamped to zero. The client UI code at Fx+0x229200 reads
ids at the block base and timestamps at +0x40; its display routine adds 59 before
dividing by 60 to round up. Live validation on PID 92524 captured Valor Minuet IV
as buff 198 with a fixed expiry and a countdown decreasing once per second.

## Zone/weather/time/alliance/menu structs (LuaCore ctx pointers, verified live 2026-11-12)
ctx = the engine context table resolved by Instance.cs (LuaCore-relative; the
ctx-global RVA is signature-scanned at attach — GameMemory.LuaCtxRva — with the
last known RVA 0x1CB710 as fallback).
| ctx off | ptr to | verified contents |
|---------|--------|-------------------|
| +0x0C | T (time struct) | dword at T+0 == current unix time (exact match live) |
| +0x40 | S (zone/weather struct) | byte S+0 = login flag (1); zone/weather dwords nearby; weather at S+4 |
| +0x248 | ptr -> A (alliance struct) | A+0x04 = party0 leader server id (verified: own id as 2-man leader) |
| +0x38 | M (menu struct) | M+0x74 byte = menu-open flag; M+0x10/+0x18 cstrings name/help (name offsets UNVERIFIED - no menu open during test) |

GetAllianceInfo out-buffer map (managed): leaders u32 at out+0/4/8/12 = A+0x00/0x04/0x08/0x0C;
Visible (out+0x10..0x12) and Count (out+0x13..0x15) are DERIVED from the live party block
(member Active byte at rec+0x76, 6 slots per party) because the alliance struct's own
count/visible bytes read 0 on the current client.
VanaTime (VERIFIED byte-exact vs LuaCore.dll helpers at RVA 0x58A0/0x5930/0x57F0/0x5750,
cross-checked against an independent online Vana'diel clock: weekday + moon both match):
  V = unix*25 + 0x88010C10 (64-bit); days = V/86400
  weekday = days % 8 (0=Firesday); moonpos = (days+92) % 84; phase = moonpos/7;
  moon% = triangular: (min(pos,84-pos)*100+21)/42; H/M/S = (V/3600)%24 / (V/60)%60 / V%60;
  day = days%30+1; month = (days/30)%12+1; year = days/360+1 (1-based; 1516 on 2026-11-12,
  lore-consistent: 2002-01-01 UTC -> 886).
  MoonPhase is percent-threshold based (official ffxiclopedia table, verified vs the game's
  /clock: pos=4 -> pct=10% -> Waxing Crescent), NOT LuaCore's floor(pos/7).
  Waxing: pct<=5,21,38,55,71,88 -> id 0..5, else 6. Waning: pct>=95,79,62,43,26,12 -> 6..11, else 0.
  NOTE: this is NOT the classic FFACE epoch formula (unix-1024844400)*25 - that one is off
  by 322950 vana days (weekday off by 6, moon phase off by 36 positions, year off by ~897).
NOTE: v8's addr_table.json 0x3Exxxx cluster (weather/vanatime/loginstatus/castbar/jobpoints/
autofollow/keyitems) is DEAD on the current retail client (derefs to 0). Only party 0x664C90
and npcmap 0x481CA0 from that table still live.

## Job points table (VERIFIED live on two clients 2026-11-12, anchor scans + user-confirmed)
Location: stats block s + 0x1FC (s = FFXiMain+0x4867E8). 22 records, one per job id 1..22,
6 bytes each at s+0x1FC + jobId*6: CapacityPoints u16 @+0, JobPoints u16 @+2,
SpentJobPoints u16 @+4. Jobs below 99 read 0/0/0 (per game rule: JP only at 99).
Fully mastered jobs read CP=29999, JP=500, Spent=2100 (user-confirmed on 6 jobs).
Additional copies of the table exist elsewhere (e.g. near S at 0x12D55xxx) - menu copies;
the stats-block copy is the authoritative live one.

## Key-item bitmask (VERIFIED live on two clients 2026-11-12, user-confirmed anchor id 3063)
Location: FFXiMain+0x481068 (static, inside module image). 432 bytes = 27 x 16-byte blocks
(matches v8's "B*16 bytes, bit test buf[id>>5] bit id&31" recipe; B=27 covers ids 0..3455).
Bit for key item id: byte (id>>3), bit (id&7). Verified anchors on both characters:
airship pass (8), adventurer's certificate (35), job breaker (2544), rhapsodies (2884-2894),
Mog Kupon A-ASYW (3063); ids 3384+ read zero. Veteran popcount ~750 bits.

## Menu selection struct (VERIFIED live 2026-11-12 through the managed wrapper)
Static global ptr: FFXiMain+0x622A44 (= Instance.MENU_PTR; absolute 0x12732A44 that session;
NOT +0x621A44 - typo cost a round).
- NULL when no menu is open -> doubles as IsMenuOpen. (M+0x74 byte is only the mini-menu
  window visibility flag; the static ptr is the authoritative open indicator.)
- Points to a freshly allocated menu object per open - the address MOVES between opens
  (0x2A9A9828 mini, 0x2A9A9F68 main p1, 0x2AD2A9D0 main p2 in one session).
  ALWAYS chase the static ptr.
Object layout (matches v8's offsets exactly - v8 was right; index is 1-BASED which is why
the old MenuHunt 0-based scan failed):
- +0x4C u16 = selection index, 1-based. Verified: Chat=1, Trust=4, Mog House(bottom)=12.
- +0x58 u16 = item count INCL. hidden entries: 5 mini-menu, 15 both main-menu pages
  (12 visible in Mog House zone).
- +0x04 = sub-object ptr; menu NAME = 16-byte cstring at sub+0x46:
  "menu    playermo" (mini), "menu    menuwind" (main p1), "menu    socialme" (main p2).
- +0x08 = ptr into window registry table (entries ~0x68 bytes, 0x2AC72xxx region).
- SmokeTest-verified end-to-end: open=True idx=1/5 'menu    playermo' (mini),
  open=True idx=1/15 'menu    menuwind' (main), open=False idx=0/0 (closed).
- HelpName/HelpString SOLVED + LIVE-VERIFIED (2026-11-13, revival dialog open in-game:
  cursor Yes -> idx=1/2 help='Revival' desc='Accept revival.';
  cursor No  -> idx=2/2 help='Revival' desc='Decline revival.'):
  the current client keeps dialog strings in a pooled text-element system
  (pool region ~0x2AA05000+0x95000, per-session). Two FIXED .data slots point at
  the active dialog's elements:
  - FFXiMain+0x579638 -> title element. Records at +0x20, stride 0x18:
    {hash u32, id u32 (0x80xxxxxx = DAT string id), flag u32, ptr u32}.
    The record with flag==1 holds ptr -> title cstring ("Revival").
  - FFXiMain+0x5793B0 -> help element. +0x68 -> ptr -> help cstring of the
    highlighted option ("Accept revival." with Yes highlighted; options themselves
    are Yes/No).
  - Element back-ptr +0x08 -> owner window; owner+0x0C -> element.
  - Window-name registry records (0x2A88xxxx region): +0x00 window obj ptr,
    +0x18 16-byte "menu    XXXXXXXX" name; revival dialog window = "resynus",
    home-point dialog = "query".
  - NB: element offsets +0x68/+0xEC match v8's old help chain offsets exactly.
  - Slots go stale when no dialog is open; CurePlease gates on IsMenuOpen anyway.
  - Dialog VISIBLE text is also resident, as raw text in a static buffer: see
    "Event dialog" below. (An earlier note here said it was not.)
    FFXiMain+0x579498 is a static inline text buffer seen holding stale dialog text.
MAIN MENU IS TWO PAGES (user-documented), both titled "Commands"; pages are SEPARATE objects:
  page 1: Status/Equipment/Magic/Items/Synthesis/Abilities/Party/Trade/Search/Linkshell/
          Region Info/Map (12 items; in mog-house zones "Map" -> "Mog House")
  page 2: Missions/Quests/Key Items/View House/Bazaar/Macros/Config/Help Desk/Current Time/
          Communication/Shut Down/Log Out (12 items; "View House" is mog-house-specific)
Mini-menu: Chat/Magic have sub-menus (right arrow), Abilities/Trust/Items don't.
Menu contents are zone-dynamic.
UI window objects live in the 0x2Axxxxxx arena; class vtable + 8-char name at +0x34
("barpet" window class vt=0x12448BE0). WindowEnum.exe enumerates them.
Tools: SeqScan.exe (full-mem snapshot + u32/u16/u8 sequence intersect), EchoWatch.exe
(/echo signaling via managed DLL chat feed), WindowEnum.exe.

## ViewMode
First-person flag: byte at FFXiMain+0x489130, i.e. +0x28 of the AutoFollow state struct
(1 = first person). Same field as the old EliteAPI.dll (`autofollow` P+0x28).
- Provenance: in the unpacked client the camera-key handler at Fx+0xA5F92 calls the setter
  at Fx+0xA8CC0 with the inverted byte; the movement code (Fx+0xA5E31, Fx+0xA6690) branches
  on it.
- Resolved at attach by the setter's signature (GameMemory.FirstPersonSetterPattern), no
  fixed-offset fallback. Exactly one hit in the unpacked client, three module dumps and the
  2026-12-23 crash dump, always at Fx+0x489130.
- Dump evidence (2026-12-23): reads 1 in a session where numpad 5 had just been pressed,
  0 in the other sessions with dumps.
- SetPlayerViewMode(1) writes the flag, which is all the client's setter does on entry. The
  key handler additionally sets the field of view (280.0 at *(Fx+0x457AAC)+0x2F8); that is
  not replicated. 0 is refused: leaving also clears bit 2 of the player wrapper's +0xB2 and
  restores the field of view. Write LIVE-VERIFIED 2026-12-24 with
  `viewmode=1`: the view changed at once and the camera key still worked normally afterwards.
- Earlier revisions derived the mode from the float at Fx+0x456F2C (zoom steps 0..8, treated
  as first person from 7.5). It read 0.0 in the session above although the flag was 1, so
  callers that toggle until first person is reported kept flipping the view.

## CastBar (LIVE-VERIFIED 2026-11-13, Stoneskin cast polled 0.054 -> 1.000 linear ramp)
The cast bar is the "gauge" UI window's fill element, in the same static UI-element
table as the dialog title/help elements:
- FFXiMain+0x579334 -> element record; element+0x1C = fill ratio float (0..1).
- Ramps ~0.05 -> 1.00 during a cast; reads EXACTLY 1.0 when idle -> CurePlease's
  while (Percent < 1) wait loop works as-is. Count=ratio, Max=1 by construction.
- Element record id 0x88019600, owner window 0x2AD2A8E8 (owner+0x0C -> element,
  same pattern as dialog elements).
- Neighbouring globals are other windows, not gauges: Fx+0x5793B8 is the quantity window
  ("itemctrl", see "Client windows"). Fx+0x579410 is unidentified.
- CAUTION: the rendered tween float in the 0x25xxxxxx render heap (e.g. 0x25E7871C
  first capture) is a FALSE lead - tween slots are recycled per animation; the
  0x2A-arena element above is the authoritative source.
- Cast detection without chat: type-50 chat line "[Name] Spell -> Target" = cast
  START, type 56 = effect applied. EchoWatch batches under heavy RPM load - don't
  use it for sub-second timing.

## Pet info struct (LIVE-VERIFIED 2026-11-13, with a PUP automaton out)
Cooked pet struct at static **FFXiMain+0x4840D0** (not the raw mode-4 packet copy -
the raw 0x18-byte copies in the 0x3Fxxxxxx arena go stale; this static struct is the
one that tracks live). Layout relative to 0x4840D0:
| off  | field |
|------|-------|
| +0x04 | u32 = 11 (state? unverified) |
| +0x08 | u16 0x0804 (?), u16 owner entity index |
| +0x0C | u32 owner server id |
| +0x10 | u16 pet entity index |
| +0x12 | u8 pet HP% , u8 pet MP% (matches <pethp>/<petmp>) |
| +0x14 | u32 pet TP 0..3000 (tracks <pettp> exactly: 105 idle -> 210 after melee) |
| +0x18 | u32 pet server id (0 when no pet out = no-pet guard) |
| +0x1C | pet name chopped to 4 chars (XiPackets 0x0067 mode-4 copy behavior) |
| +0x20 | u32 target-shaped id (unverified; non-zero while pet idle) |
Full pet name should come from the entity record via the +0x10 index (E+0x7C), not
from this struct. GetPetTP implemented in Native.cs (guards on +0x18 != 0).
Semantics source: XiPackets world/server/0x0067 mode 4 (TP u32 0..3000).

## AutoFollow (VERIFIED live 2026-11-12 by toggling /follow + injected-follow test)
v8 field layout recovered from native EliteAPI.dll disasm (exports at RVA 0xC1F0..0xC6D4);
current-client structs located by full-memory scan while toggling /follow on a live target.
Two inline static structs (FFXiMain .bss, no pointer chase):
- State struct FFXiMain+0x489108:
  +0x04 targetIndex u32, +0x08 targetId u32 (game ORs 0x04000000 into it at times when
  inactive; raw read returned, same as v8), +0x0C/10/14 small game-maintained vector,
  +0x20 followIndex u32, +0x24 followId u32, +0x28 first-person camera byte (see
  ViewMode), +0x29 isFollowing byte (1/0).
  Flag flips 1->0 within a second of follow breaking (user moved); followIndex/followId
  mirror targetIndex/targetId while active.
- Destination struct FFXiMain+0x48712C (the auto-move waypoint; also used by manual
  movement): +0x04 idx, +0x08 id, +0x0C/10/14 dest X/Y/Z f32 (tracks followee position
  live while following), +0x18 = 1.0f, +0x1C = 0xFFFFFFFF.
Write semantics (same call pattern as v8): SetAutoFollowInfo writes the four dwords in the
state struct; SetAutoFollowCoords writes X/Y/Z into the destination struct; SetAutoFollow
writes the flag byte. Injected follow (write info+coords+flag with no user input) makes the
character run to the target; game keeps recomputing the destination while flag=1.

## Auction House (explored 2026-11-13; listing cache NOT implemented by design)
- AH menus ride the standard menu struct (Fx+0x622A44 -> obj): window names observed:
  `menu auc1` (top, 4 entries), `menu auc2` (Buy categories, 10 count = 9 visible
  + hidden), `menu aucweapo` (Weapons category), `menu auclist` (item list page).
  Menu idx/count/help text all live and correct via the managed Menu API.
- The category item listing (hundreds of entries) is NOT stored as a plain u16 id
  array or as stride-0x28 GP_AUC_BOX records with ASCII names: three independent
  scan strategies over Swords-vs-Daggers snapshot diffs all came up empty
  (diff_ah.py/diff_ah2.py/diff_ah3.py in Dism). Per XiPackets 0x004C, listings
  arrive as GP_AUC_PARAM_TRANS fragments reassembled into a packed blob; names
  resolve from DAT at render time.
- DECISION (user, 2026-11-13): the API does not expose AH listing data. No consumer
  (CurePlease 2.0.4.4 / EasyFarm) references AuctionHouseTools. Stubs return
  0/true/empty and are documented "not implemented by design".

## Blue Magic set spells (LIVE-VERIFIED 2026-11-13, BLU main on pid 40956)
- The client's 0x0044 extended-job-info buffer for the MAIN job is static at
  **FFXiMain+0x9F4938**: +0 JobId u8, +1 IsSubJob u8, +2 unk u16, Data[154] at +4.
  (Semantics per XiPackets world/server/0x0044: client copies the packet verbatim
  into one of two static buffers, main/sub.)
- For BLU (JobId 0x10) the set spell list is up to 20 bytes of (spellId-512) at
  Data+0, zero-padded to 20 slots.
- Verified by in-game spell swap (Heat Breath -> Pollen): exactly one byte at
  Data+0x11 flipped 0x4F -> 0x25; all 19 set bytes decode to valid BlueMagic ids
  (list user-confirmed via SmokeTest output).
- GetSetBlueMagicSpells gates on live MainJob==16 from the stats block so a stale
  buffer is never reported after changing off BLU.
- NOT verified: whether 0x9F4938 survives client restarts (re-check next session);
  where the sub-job 0x0044 buffer lives (unused - /BLU cannot set spells).

## Client windows (LIVE-VERIFIED 2026-12-24)

The client has its own table of windows. Each entry is 0x2C bytes: the 16-character name
("menu    handover") at +0x00 and the address of a global at +0x20. The global holds a pointer to the
window object, which is created once and reused.

`ClientAnchors.ResolveWindows` reads that table at attach, so no window offset is hard-coded. The names
also occur elsewhere in the module; an entry counts only if the records 0x2C before and after it are
entries too. An unresolved window reads as closed.

Every window object starts the same way:
- +0x00 vtable, inside FFXiMain
- +0x08 pointer to the on-screen window, 0 while closed. The rest of the object keeps its old values
  after closing, so everything below is only read or written while this is not 0.

| Window | Name | Global | Layout used |
|---|---|---|---|
| NPC trade | `handover` | Fx+0x5793A8 | +0x18 + slot*4: item id u16, bag index u8, count u8 (8 slots). Also gil slot +0x14, gil amount u32 +0x3C, target index +0x44, target id +0x48 |
| Synthesis | `tskill1` | Fx+0x664664 | crystal index u8 +0x14, item index u8 +0x15+i, crystal id u16 +0x20, item id u16 +0x22+i*2, count u8 +0x36+i (10 slots, API uses 8) |
| Quantity | `itemctrl` | Fx+0x5793B8 | maximum u8 +0x22, current u8 +0x23 |
| Item description | `iteminfo` | Fx+0x5793BC | pointer to item record +0x1C (id u16 at record+0xB0), bag index u8 +0x26 |
| Gil amount | `moneyctr` | Fx+0x579404 | maximum u32 +0x24, value u32 +0x28 |
| Event dialog | `query` | Fx+0x579618 | see "Event dialog" |

Trades between players use another window (`trade`, Fx+0x579640) with its own class; not covered.

Provenance (offsets in the unpacked client):
- Trade: builder of outgoing packet 0x36 at Fx+0x13B0D0.
- Synthesis: builder of outgoing packet 0x96 at Fx+0xE41A0, called from Fx+0x1E1D40.
- Quantity: methods of the window's vtable Fx+0x334E78, which keep the current value within 1..maximum.
- Item description: vtable Fx+0x334F20. In a snapshot, record id and index matched the item at that bag
  position. The item name is not read from memory but taken from the embedded resources by id.
- Gil amount: opener Fx+0x142190(value, maximum, callback, data).
- The trade, synthesis, fish and gil offsets are the same as in the original EliteAPI.dll.

SetTradeItem/SetCraftItem accept an all-zero slot (clear) or id 1..0xFFFE, bag index 1..80, count 1..99.
They do not check that the item really is at that bag position. None of the setters confirms a window.

Live results (2026-12-24): the game displays every written value. A written shop quantity of 3 bought exactly
three, a written bazaar price was listed, and a synthesis with one ingredient placed by SetCraftItem was
carried out normally. A written trade slot showed the item but was cancelled, so confirming a trade is
untested, as is clearing a slot. All setters refused with the windows closed.

## Event dialog (text, index and option count LIVE-VERIFIED 2026-12-24)

Window `query` (constructor Fx+0x14F300, vtable Fx+0x3363C8):
- +0x14 option list; its count is the u32 at **+0x24**
- **+0x30** u16 highlighted option, 0-based (Fx+0x14F6C0 limits it to 0..count-1)
- +0x32 u16 first visible option (three fit on screen)
- **+0x34** u16 widest line in pixels, +0x36 u16 question length. The original library returned these two
  as one dword under the name "dialog id". Kept for compatibility; it is not an id.
- +0x38 question as font glyph numbers, +0x548 result, +0x53C callback

Raw text: static buffer **Fx+0x48A2B8**, zero-terminated. Format: question, 0x07 0x0B, then options
separated by 0x07, with control codes inside. `Engine.DialogText` splits it with the client's own rules:
- A byte >= 0x80 is taken together with the byte after it. 0x7F starts a sequence of 2 bytes, or 3 when the
  second byte is 34, 35, 36, 80, 84, 86, 8C or 92 (hex), or 4 when it is 38. A 0x07 or 0x0B inside is not a separator.
- 0x7F sequences are skipped completely: nothing of them reaches the screen.
- 0x1E and 0x1F are **not** special while splitting, unlike in chat lines: a 0x07 after them does start a new option.
  The drawing step (Fx+0x129980, for the question and each option) then takes them and the next byte as a colour
  change, which shows no character.
- Empty options are numbered too.
- Provenance: jump tables at Fx+0xB2838 and Fx+0xB28CC, byte tables at Fx+0xB284C and Fx+0xB28D8. The same in the
  unpacked client and a saved memory image. Checked offline only.
- Provenance: the event code at Fx+0xB2668 walks this buffer and fills the window. Address resolved by
  signature (`ClientAnchors.DialogTextPattern`, one hit at Fx+0xB26BA).
- The client leaves out options masked off by the event, so the text can hold more options than +0x24
  counts, and the index counts only the visible ones.
- LIVE 2026-12-24: a Survival Guide held four options in the text and three on screen ("Field Support."
  hidden; towns do not offer it), so index 2 was the fourth option of the text.
- Mapping: +0x14 points to the first list node (+0 next node, +0x10 option; append at Fx+0x127910). The
  option's u16 at **+0x104** is its 1-based position in the raw text: the parser counts every option and
  passes the number to Fx+0x14F560 only for visible ones. Used by `DialogTools.GetVisibleOptions`; LIVE-VERIFIED
  2026-12-24 with that guide.
- The buffer keeps the last text after closing. Dialogs the client opens without event text (not seen in
  the snapshots) could show the previous text; check this in game.

## Known-ability mask (LuaCore; decoded from saved snapshots 2026-12-24)

obj = *(ctx+4). The client's 0x00AC packet is copied to obj+0x33778 with its 4-byte header, so the bits
start at **obj+0x3377C** (0x100 bytes). Bit numbers are the client's native command ids:

| Native ids | Kind |
|---|---|
| 0..511 | weapon skills usable now |
| 512..1023 | job abilities (Windower id + 512) |
| 1024..1535 | blood pacts and Ready moves ("pet commands") |
| 1536..2047 | traits |

- Proof: on a WHM99/SCH59 with a club, the four ranges decode to exactly the club weapon skills, the WHM/SCH
  abilities, no pet commands, and the WHM/SCH traits.
- Earlier versions started at obj+0x337BC, which is where job abilities begin. `HasAbility` was right
  because of that. `HasWeaponSkill` tested 1024 + id from there, i.e. **traits**, and the 2026-11-14 note
  calling that verified was wrong. `HasTrait` and `HasPetCommand` were wrong as well.
- `HasAbility` takes the Windower id or the native id. The original library treated ids below 512 as weapon
  skills; that differs on purpose because Cure Please passes Windower ids. The other three take the
  native id or the number within their kind.
- Commands such as Deploy, Retrieve, Fight or Assault are **job abilities** (Windower ids below 512), so they
  belong to `HasAbility`, not `HasPetCommand`. LIVE 2026-12-24 on PUP: Deploy, Deactivate, Retrieve and the
  eight maneuvers appeared there with the automaton out and were gone again without it.
- `HasPetCommand` LIVE-VERIFIED 2026-12-24: on SMN it listed the ten blood pacts of Ifrit, then the ten of Garuda,
  and none without an avatar; on BST the two Ready moves of a jug pet. The number is the Windower id minus 512.
  The Astral Flow pacts (Inferno, Aerial Blast) were not listed; Astral Flow was not active.
- The mask covers what is available now (current jobs, weapon, active Arts), not everything ever learned.
- The module holds another copy without the header at Fx+0x9E0A2C. Not used; a possible Windower-free source.

## Inventory block (FFXiMain; from client code and saved snapshots 2026-12-24)

P = *(Fx+0x4E0F48), resolved by signature (`ClientAnchors.InventoryPattern`, one hit at Fx+0xEB695).
- P+0x9868: 18 bags, 0xDEC bytes each, 81 slots of 0x2C. Item ids matched LuaCore's copy for all 18 bags in
  the snapshot. Not used yet.
- **P+0x19891 + bag**: u8 bag size including the unused slot 0. 81 for a full-size bag. `GetContainerMaxCount`
  returns this minus 1, as the original library did. It used to return 81 for every enabled bag.
- P+0x19A54: equipment table, 16 x {slot u32, position u32: low byte slot, high byte bag}. Not used yet; could
  replace the memory scan behind `GetEquippedItem`.
- **P+0x19DD4**: u32 synthesis state, 1 = request sent, 2 = running. `IsCrafting` tests for 2.
- Bag slot 0 holds a placeholder (id 0xFFFF). `GetContainerCount` leaves it out.

## Fishing minigame (live-verified 2026-11-13, ~15 real fights incl. Lik catches)

The fishing minigame is a state machine running **on the player entity object**
(discovered via disassembly of the live .text — the DLL file's .text is packed,
dump runtime memory instead). The per-frame object updater (FFXiMain+0x959A0 in
the Nov-2025 client) is dispatched over the object array at Fx+0x481CA0 and
ALWAYS services the player's own slot: loop index is compared against the word
at Fx+0x48712A, which holds the own entity index.

Entity (E) fishing fields:
- E+0x170 u32: fishing mode, mirrors the status byte (56 waiting / 57 fighting).
- E+0x13C u32: fishing state flags; sub-state = (flags>>8)&7.
- E+0x1EA u16: fight time limit, set to 0x708 (1800 ticks = 60s) at fight start.
- E+0xA0: fishing UI root element (children named "fsh0".."fsh9", 0x1C0-byte
  heap records with the name id at +0x20; fsh3-fsh6 are the four arrows).

Fight elapsed timer (FishTools.FightTime until 2026-12-24, not used any more):
- dword at **Fx+0x4890A8**: zeroed at fight start, +1 per update tick (~30/s),
  frozen at catch/escape. Verified: 258 ticks = 8.6s fight; 532 ticks = 17.7s.

### Fish record (reads LIVE-VERIFIED 2026-12-24; writes refused)

**F = *(Fx+0x489098)**, a 0x38-byte heap record. The pointer is 0 outside a fight. The handler of incoming
packet 0x0115 (Fx+0x9FD30) allocates and fills the record; the client frees it when the fight ends, so the
pointer is read again for every access. Resolved by signature (`ClientAnchors.FishPattern`, one hit at
Fx+0x9FD46).

| Offset | Meaning | API |
|---|---|---|
| +0x00 | starting stamina | MaxStamina |
| +0x04 | current stamina | Stamina |
| +0x08 | stamina shown on the bar | |
| +0x0C | arrow delay | Id3 |
| +0x10 | regeneration (packet value - 128) | |
| +0x14 | movement frequency (packet value x 20) | Id1 |
| +0x18 | stamina lost per correct arrow | Id2 |
| +0x1C | stamina regained for pressing the wrong direction | Id4 |
| +0x20 | time left in 1/60 s (packet seconds x 60), counting down | FightTime |
| +0x24 | time-out already reported | |
| +0x28, +0x2C | angler's sense flags | |
| +0x30, +0x34 | arrow direction, arrow time | |

- These are the offsets of the original EliteAPI.dll. The Id1..Id4 values are not item ids: they are the
  packet's parameters, which together identify the kind of fish. The item id itself is not sent before the
  catch.
- `FightTime` now returns the time left, as the original did. It used to return the elapsed ticks.
- LIVE: eleven fights logged with `SmokeTest windows`. In the nine fights with parameters 280,1440,3,540 each
  correct arrow took 1440 or exactly twice that, and a wrong direction gave back 540 or a quarter of it (135),
  never past the maximum, on top of the steady drain. The parameters never changed during a fight, and everything
  returned to 0 afterwards.
- Client code (Fx+0x89850): while an arrow shows, the right direction takes +0x18 and the wrong one adds +0x1C.
  When the flag at *(Fx+0x489094)+4 is set, the right one takes double and the wrong one adds only a quarter.
  Holding a direction while no arrow shows also adds stamina. Letting an arrow expire adds nothing.
- The starting stamina varies between fights with equal parameters (8448..8976), so it does not identify a fish.
- The timer ran about 3% faster than real time (seven to thirteen seconds measured per fight), so treat it as
  game ticks.
- Reads are rejected unless 0 < maximum <= 0xFFFF and the other values are in range.
- The 2026-11-13 search concluded this record did not exist. It missed it because the record lives only
  during a fight.
- `FightFish` is still a stub. The original wrote 2 at +0x14 of a second structure. A candidate is the fight
  state at Fx+0x489078 (-1..2, 2 = arrow shown), but nothing proves they are the same field.
- Writes are refused: the client can free the record between our read and write, and the write would then
  land in memory used for something else.

Other observations from 2026-11-13:
- Address Fx+0x15BD6C held 688 (Arrowwood Log) through entire sessions and never followed the catch;
  unrelated.
- The waiting-window menu object (*(Fx+0x622A44)) goes to 0 during the fight.
- The Windower addon "fisher" identifies fish from the same 0x0115 parameters and reports the result of the
  fight with outgoing packet 0x0110.
