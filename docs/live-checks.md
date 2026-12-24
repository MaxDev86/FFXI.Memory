# Live checks

In-game checks for changes that have only been tested against the client's code and saved memory
snapshots. Remove an entry once it has passed, and update "Not yet live-verified" in `docs/maps.md`
and the XML docs. Added 2026-12-24.

## Setup

Windower running, character logged in, and an **administrator** terminal in the repository folder.

```powershell
Get-Process pol | Select-Object Id, MainWindowTitle     # find the pid
dotnet build FFXI.Memory.sln -c Release
$st = ".\test\bin\Release\net10.0-windows\win-x86\SmokeTest.exe"
& $st <pid> known
```

Each run overwrites `SmokeTest.log` next to the executable. Copy it if a check fails.

## 1. Reading (nothing is written to the game)

Passed on 2026-12-24 (BRD with NIN sub): weapon skills, abilities and traits including a weapon swap, bag
sizes, dialogs including a hidden option, NPC trade (one slot), synthesis, item description and quantity. Still open:

- [ ] Run `bags`: the count now equals the number shown in game (it was one too high until 2026-12-24).
- [ ] With a pet out (BST, SMN, DRG or PUP), `known` lists the pet commands.
- [ ] **Fish**: run `windows` and hook a fish. Stamina falls with correct arrows, the time left counts down in
      real seconds, and everything returns to `-` after the catch. Two fish of the same kind give the same
      four parameters.

## 2. Writing

These change a value in the open window. Nothing is confirmed until a key is pressed in game.
Use cheap items. Stop if the window shows something other than what was written.

Passed on 2026-12-24: shop quantity (three bought), bazaar price (listed), first trade slot and first
synthesis slot (shown, then cancelled), and all four refused with the windows closed. Still open:

- [ ] Confirm an NPC trade or synthesis whose slots were filled with `write-trade` / `write-craft`. This uses
      up the items.

Fish stamina and time can be written through the API, but there is no probe for that: a wrong result is sent
to the server.

## 3. First person

Passed on 2026-12-24: `viewmode=1`, the camera key, and an EasyFarm route started in third person.
