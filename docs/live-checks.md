# Live checks

In-game checks for changes that have only been tested against the client's code and saved memory
snapshots. Remove an entry once it has passed, and update "Not yet live-verified" in `docs/maps.md`
and the XML docs. Added 2026-12-24.

## Setup

Windower running, character logged in, and an **administrator** terminal in the repository folder.

```powershell
Get-Process pol | Select-Object Id, MainWindowTitle     # find the pid
dotnet build FFXI.Memory.sln -c Release
$st = ".\test\bin\Release\net10.0-windows\win-x64\SmokeTest.exe"
& $st <pid> known
```

Each run overwrites `SmokeTest.log` next to the executable. Copy it if a check fails.

## 1. Reading (nothing is written to the game)

Passed on 2026-12-24 (BRD with NIN sub): weapon skills, abilities and traits including a weapon swap, bag
sizes and item counts, dialogs including a hidden option, NPC trade (one slot), synthesis, item description,
quantity, fishing (eleven fights), and pet commands on PUP, SMN and BST. Nothing else is open here.

Open: the 18th alliance member (added 2026-12-28). In an alliance whose third party has six members, run
`& $st <pid> party` and check that `member#17` shows the right name, ID, HP and entity slot.

Open: 64-bit programs (added 2027-01-01). SmokeTest is now 64-bit, so these runs check it: `& $st <pid>` attaches
and shows the right character, zone and buffs, and `& $st <pid> party` shows the right members. Then check one
action that calls a game function: `& $st <pid> settarget=<index>` with a nearby entity. It changes the target
in game.


## 2. Writing

These change a value in the open window. Nothing is confirmed until a key is pressed in game.
Use cheap items. Stop if the window shows something other than what was written.

Passed on 2026-12-24: shop quantity (three bought), bazaar price (listed), first trade slot and first
synthesis slot (shown, then cancelled), all four refused with the windows closed, and a synthesis carried out
with an ingredient placed by `write-craft`. An NPC trade filled by `write-trade` was shown correctly but has
not been confirmed with an NPC. Nothing else is open here.

Writing fish stamina and time is refused by the API (docs/maps.md, "Fish record"), so there is nothing to check.

## 3. First person

Passed on 2026-12-24: `viewmode=1`, the camera key, and an EasyFarm route started in third person.
