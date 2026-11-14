# FFXI.Memory

Fully managed .NET API for reading live game state from the Final Fantasy XI client process. API-compatible successor to EliteMMO.API for the current retail client — every offset documented and verified against the live game.

## What it is

FFXI.Memory attaches to a running FFXI client by process ID and exposes player, party, target, entity, inventory, chat, menu, fishing and other live game state as plain .NET objects. It reads the client process's memory directly — no native DLL, no injection, no game modification.

```csharp
using FFXI.Memory;

using (var api = new EliteAPI(processId))
{
    Console.WriteLine(api.Player.Name);
    Console.WriteLine(api.Player.HPPCurrent);
    Console.WriteLine(api.Target.Name);
}
```

## Attribution

FFXI.Memory is an independent, clean-room reimplementation that is API-compatible with the EliteMMO.API library originally created by Wiccaan (atom0s) / EliteMMO Network. It contains no original EliteMMO code. Class and member names are kept identical so existing consumers can migrate easily. All credit for the original API design goes to its author.

## Migrating from EliteMMO.API

1. Replace the `EliteMMO.API.dll` reference with `FFXI.Memory.dll`.
2. Change `using EliteMMO.API;` to `using FFXI.Memory;`.

That is all — every class, property and method keeps its original name and signature.

## Design principles

- **Memory-first.** Everything the API reports comes from the client process's own memory. No packet decryption, no external scripts.
- **Documented and verifiable.** Every memory offset is recorded in [docs/maps.md](docs/maps.md) with how it was found, and validated against the live game via the SmokeTest harness in `test/`.
- **Honest about scope.** Members that cannot be sourced from memory today are documented as stubs rather than silently returning plausible-looking data.

## Requirements

- x86 process (the FFXI client is 32-bit; the library is compiled x86-only)
- Consumers: **.NET Framework 4.8** or **.NET 10** — the library multi-targets both (`net48` and `net10.0-windows` builds are produced side by side)
- Building from source: .NET 10 SDK (`dotnet build FFXI.Memory.sln`)
- Current retail FFXI client (offsets are version-specific)
- **Windower 4 loaded in the game process.** Most player state — buffs, inventory, recasts, known-spell/ability masks, zone/weather/time — is anchored to LuaCore.dll structures that exist only under Windower, and `SendString` uses Windower's shared-memory handlers. Without Windower only the FFXiMain-anchored features work (entities, party, target, cast bar, follow). The LuaCore anchor is signature-scanned at attach, so Windower rebuilds of LuaCore.dll do not break it. See [docs/windower-dependency.md](docs/windower-dependency.md) for the full dependency map and the plan to lift this requirement.
- Administrator rights to read the game process's memory

## Repository layout

- `src/Engine/` — process attach, memory read/write primitives, chat buffer, resource tables
- `src/Wrapper/` — the public API (`EliteAPI` and the `*Tools` classes)
- `src/resources.dat` — item/spell/ability name tables, embedded into the assembly at build time
- `docs/maps.md` — memory offset maps with provenance and live-verification notes
- `test/` — SmokeTest console harness used to validate offsets against a live client

## License

GPL v3 — see [LICENSE](LICENSE).
