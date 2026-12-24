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
  - Dialog VISIBLE text ("Allow yourself to be revived?") is NOT ASCII-resident
    (DAT-encoded); only title/help strings are. FFXiMain+0x579498 is a static
    inline text buffer seen holding stale dialog text.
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
  0 in the other sessions with dumps. Live check of both states still pending.
- SetPlayerViewMode(1) writes the flag, which is all the client's setter does on entry. The
  key handler additionally sets the field of view (280.0 at *(Fx+0x457AAC)+0x2F8); that is
  not replicated. 0 is refused: leaving also clears bit 2 of the player wrapper's +0xB2 and
  restores the field of view. Write NOT yet live-verified.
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
- Element table also has sibling gauge elements: Fx+0x5793B8 (id 0x88019500),
  Fx+0x579410 (id 0x88019400) - purpose unknown (gauge frame/background?).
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

Fight elapsed timer (implemented as FishTools.FightTime):
- dword at **Fx+0x4890A8**: zeroed at fight start, +1 per update tick (~30/s),
  frozen at catch/escape. Verified: 258 ticks = 8.6s fight; 532 ticks = 17.7s.

NOT FOUND (documented dead ends, do not retry blindly):
- Fish stamina / max stamina: not in the static image, not in the fsh element
  records, not in the gauge-element table (Fx+0x579200..0x579800 +0x1C floats),
  not at the old-EliteAPI struct layout (heap pair scans, 3 strategies).
  Old-layout fields (max+0/cur+4/ids+0x14/time+0x20) do not exist on this client.
- Fish id: packet 0x0115 carries no item id; identity is server-side until the
  catch message. Address Fx+0x15BD6C held 688 (Arrowwood Log) through entire
  sessions but never updated to 5129 (Lik) across 6 Lik catches — unrelated field.
- The waiting-window menu object (*(Fx+0x622A44)) goes to 0 during the fight and
  its heap record is not updated during the fight — it is not the minigame state.
- FightFish / SetFishStamina / FishId1-4: stubs return 0/false by design.

Addon confirmation (Windower4/addons/fisher, reviewed 2026-11-13): the fisher
addon identifies hooked fish by reading INCOMING PACKET 0x115 parameters and
computing a lookup uid (stamina_base + arrow fields + size) against its own
item database — i.e. fish identity is never stored in client memory. It fights
fish by INJECTING OUTGOING PACKET 0x110 with a computed stamina_percent; the
client computes stamina locally only to report it back to the server. This
confirms: FishId* cannot be implemented from memory (packet-only), and stamina
is a transient fight-computation value, not a persistent struct field.
