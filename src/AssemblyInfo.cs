using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Title/description/version are generated from FFXI.Memory.csproj properties.
[assembly: ComVisible(false)]

// FFXI.Hooks builds detours on top of the engine internals (GameMemory/Instance).
// Compile-time dependency is one-way only: FFXI.Hooks -> FFXI.Memory.
[assembly: InternalsVisibleTo("FFXI.Hooks")]
