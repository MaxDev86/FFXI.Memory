// GameMemory: process attach + read/write helpers for a 32-bit FFXI (pol.exe) process.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace FFXI.Memory.Engine
{
    internal sealed class GameMemory
    {
        [DllImport("kernel32", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [DllImport("kernel32", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out int read);
        [DllImport("kernel32", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out int written);
        [DllImport("kernel32")]
        private static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32", SetLastError = true)]
        private static extern int VirtualQueryEx(IntPtr h, IntPtr addr, out MEMORY_BASIC_INFORMATION mbi, int size);
        [DllImport("kernel32", SetLastError = true)]
        private static extern IntPtr VirtualAllocEx(IntPtr h, IntPtr addr, int size, uint allocType, uint protect);
        [DllImport("kernel32", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr h, IntPtr addr, int size, uint freeType);
        [DllImport("kernel32", SetLastError = true)]
        private static extern IntPtr CreateRemoteThread(IntPtr h, IntPtr attr, uint stack, IntPtr start, IntPtr param, uint flags, IntPtr tid);
        [DllImport("kernel32")]
        private static extern uint WaitForSingleObject(IntPtr h, uint ms);

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress, AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State, Protect, Type;
        }

        public readonly int Pid;
        public readonly IntPtr Handle;
        public readonly uint FxBase;    // FFXiMain.dll base
        public readonly uint LuaBase;   // LuaCore.dll base (0 when not running under Windower)

        // ---- target setter (resolved by signature scan at attach; 0 = unavailable) ----
        /// <summary>
        /// Absolute VA of the game's own target setter (thiscall: ecx = target object P,
        /// stack args = target-wrapper ptr, 1, 0; wrapper 0 clears the target). Found by
        /// scanning FFXiMain for the Ashita v4 [target.settarget] call-site pattern; all
        /// sites must agree on one function and one P global or this stays 0 (fail-safe).
        /// </summary>
        public readonly uint SetTargetFn;
        /// <summary>Absolute VA of the dword global holding the target object P.</summary>
        public readonly uint TargetObjGlobal;
        /// <summary>
        /// Absolute VA of the head of the game's targetable-entity wrapper list
        /// (next link at node+0x54, entity struct ptr at node+0x70; the entity's own
        /// +0xA0 points back at its wrapper). The setter takes these wrapper objects,
        /// not raw entity pointers.
        /// </summary>
        public readonly uint WrapListHead;

        /// <summary>
        /// Absolute VA of the target-picker core (cdecl: pick(a, b, mode) -> wrapper in
        /// eax). Every "which entity do I target next" decision flows through it, so it
        /// is the single detour point for replacing the client's autotarget logic.
        /// Found by the unique prologue signature 83EC5C B9???????? 56 E8.
        /// </summary>
        public readonly uint PickerFn;

        /// <summary>
        /// Absolute VA of the instruction AFTER the strategy dispatcher's tail call to
        /// the target setter (i.e. the return address seen by the setter when the game's
        /// on-death autotarget / command strategies pick a target). A detour on the
        /// setter can compare its caller's return address against this value to filter
        /// autotarget-initiated target changes from manual (tab-key) ones. 0 when the
        /// dispatcher tail signature did not resolve uniquely or its call target did
        /// not match <see cref="SetTargetFn"/> (fail-safe).
        /// </summary>
        public readonly uint DispatcherRetAddr;

        /// <summary>
        /// RVA of LuaCore's ctx-global (the dword there points at the ctx struct all
        /// LuaCore-backed reads hang off). Located by signature scan at attach so a
        /// Windower rebuild of LuaCore.dll does not break every LuaCore-backed read;
        /// falls back to the last known RVA when the scan finds nothing.
        /// </summary>
        public readonly uint LuaCtxRva;

        /// <summary>Resolved client buff block and its 0x63 type-9 ready-flag byte.</summary>
        public readonly uint BuffBlock;
        public readonly uint BuffReadyFlags;

        /// <summary>
        /// Absolute VA of the client's first-person camera flag (u8, 1 = first person), taken
        /// from the client's own setter. 0 when the signature did not resolve uniquely.
        /// </summary>
        public readonly uint FirstPersonFlag;

        /// <summary>Size of the loaded FFXiMain.dll image, for range checks on pointers read from it.</summary>
        public readonly uint FxSize;

        /// <summary>Window, inventory, fish and dialog addresses resolved at attach.</summary>
        public readonly ClientAnchors Anchors;

        private GameMemory(int pid, IntPtr h, uint fx, uint lua, uint luaCtxRva,
            uint setTargetFn, uint targetObjGlobal, uint wrapListHead, uint pickerFn, uint dispatcherRetAddr,
            uint buffBlock, uint buffReadyFlags, uint firstPersonFlag, uint fxSize, ClientAnchors anchors)
        {
            Pid = pid; Handle = h; FxBase = fx; LuaBase = lua; LuaCtxRva = luaCtxRva;
            SetTargetFn = setTargetFn; TargetObjGlobal = targetObjGlobal; WrapListHead = wrapListHead;
            PickerFn = pickerFn; DispatcherRetAddr = dispatcherRetAddr;
            BuffBlock = buffBlock; BuffReadyFlags = buffReadyFlags;
            FirstPersonFlag = firstPersonFlag;
            FxSize = fxSize;
            Anchors = anchors ?? new ClientAnchors();
        }

        /// <summary>Win32 error from the last failed Attach; 0 on success, -1 when FFXiMain.dll was not found.</summary>
        internal static int LastAttachError;

        public static GameMemory Attach(int pid)
        {
            LastAttachError = 0;
            IntPtr h = OpenProcess(0x1F0FFF, false, pid); // PROCESS_ALL_ACCESS
            if (h == IntPtr.Zero)
            {
                LastAttachError = Marshal.GetLastWin32Error();
                return null;
            }
            uint fx = 0, lua = 0, luaSize = 0, fxSize = 0;
            try
            {
                Process p = Process.GetProcessById(pid);
                foreach (ProcessModule m in p.Modules)
                {
                    if (m.ModuleName.Equals("FFXiMain.dll", StringComparison.OrdinalIgnoreCase))
                    {
                        fx = (uint)m.BaseAddress.ToInt64();
                        fxSize = (uint)m.ModuleMemorySize;
                    }
                    else if (m.ModuleName.Equals("LuaCore.dll", StringComparison.OrdinalIgnoreCase))
                    {
                        lua = (uint)m.BaseAddress.ToInt64();
                        luaSize = (uint)m.ModuleMemorySize;
                    }
                }
            }
            catch { }
            if (fx == 0) { CloseHandle(h); LastAttachError = -1; return null; }

            uint luaCtxRva = lua != 0 ? FindLuaCtxRva(h, lua, luaSize) : 0;
            if (luaCtxRva == 0)
            {
                luaCtxRva = Instance.LUACORE_CTX; // last known good (LuaCore build of 2025-11)
            }

            uint setTargetFn, targetObjGlobal, wrapListHead, pickerFn, dispatcherRetAddr;
            ResolveTargetFns(h, fx, fxSize, out setTargetFn, out targetObjGlobal, out wrapListHead, out pickerFn, out dispatcherRetAddr);
            ResolveBuffBlock(h, fx, fxSize, out uint buffBlock, out uint buffReadyFlags);

            return new GameMemory(pid, h, fx, lua, luaCtxRva, setTargetFn, targetObjGlobal, wrapListHead, pickerFn, dispatcherRetAddr,
                buffBlock, buffReadyFlags, FindFirstPersonFlag(h, fx, fxSize),
                fxSize, ClientAnchors.Resolve(h, fx, fxSize));
        }

        // mov ebx, [ctxGlobal]; mov eax, [ebx+0x40]; cmp byte ptr [eax], 0
        // (from LuaCore's get_player; ctx+0x40 is the zone/logged-in struct).
        // The ctx-global VA sits in the first instruction's operand. Unique in
        // LuaCore's .text — verified 2025-11 against the on-disk DLL: exactly one
        // hit, operand == image base + 0x1CB710.
        private static readonly byte[] LuaCtxPattern =
            { 0x8B, 0x1D, 0, 0, 0, 0, 0x8B, 0x43, 0x40, 0x80, 0x38, 0x00 };

        private static uint FindLuaCtxRva(IntPtr h, uint luaBase, uint luaSize)
        {
            if (luaSize < 0x1000) return 0;

            const int chunk = 0x10000;
            const int tail = 11; // pattern length - 1, to catch cross-chunk matches
            byte[] carry = new byte[tail];
            int carryLen = 0;

            for (uint off = 0; off < luaSize; off += chunk)
            {
                int want = (int)Math.Min(chunk, luaSize - off);
                byte[] buf = new byte[want];
                int got;
                if (!ReadProcessMemory(h, (IntPtr)(luaBase + off), buf, want, out got) || got <= 0)
                {
                    carryLen = 0;
                    continue;
                }

                byte[] scan = new byte[carryLen + got];
                Array.Copy(carry, 0, scan, 0, carryLen);
                Array.Copy(buf, 0, scan, carryLen, got);

                for (int i = 0; i + LuaCtxPattern.Length <= scan.Length; i++)
                {
                    if (scan[i] != 0x8B || scan[i + 1] != 0x1D
                        || scan[i + 6] != 0x8B || scan[i + 7] != 0x43 || scan[i + 8] != 0x40
                        || scan[i + 9] != 0x80 || scan[i + 10] != 0x38 || scan[i + 11] != 0x00)
                    {
                        continue;
                    }

                    uint va = BitConverter.ToUInt32(scan, i + 2);
                    if (va <= luaBase || va - luaBase >= luaSize) continue; // operand must point inside the module
                    uint rva = va - luaBase;
                    if (rva < 0x10000) continue; // ctx global lives in .data, past .text
                    return rva;
                }

                carryLen = Math.Min(tail, got);
                Array.Copy(scan, scan.Length - carryLen, carry, 0, carryLen);
            }

            return 0;
        }

        public void Dispose() { if (Handle != IntPtr.Zero) CloseHandle(Handle); }

        // ---------- target setter resolution (signature scan of FFXiMain) ----------

        // Call site shared by the game's four target-picker wrappers (Ashita v4
        // ashita.pointers.ini [target.settarget]): the wrappers pick a target, load the
        // target object P, and tail-call the real setter with (target, 1, 0).
        //   8B0D???????? 83C408 85C9 74?? 85C0 74?? 6A00 6A01 50 E8
        // The dword operand at +2 is the P global; the E8 rel32 at +23 resolves to the
        // setter function. Verified against the current client: exactly 4 sites, all
        // agreeing on P = Fx+0x579924 and the same setter function.
        private static readonly byte?[] SetTargetSitePattern =
        {
            0x8B, 0x0D, null, null, null, null,   // mov ecx, [Pglobal]
            0x83, 0xC4, 0x08,                     // add esp, 8
            0x85, 0xC9,                           // test ecx, ecx
            0x74, null,                           // jz
            0x85, 0xC0,                           // test eax, eax
            0x74, null,                           // jz
            0x6A, 0x00,                           // push 0
            0x6A, 0x01,                           // push 1
            0x50,                                 // push eax
            0xE8                                  // call setter (rel32 follows)
        };

        // First-element iterator of the targetable-entity wrapper list; the dword operand
        // at +3 is the list-head global (next link at node+0x54, entity at node+0x70).
        // Verified against the current client: exactly 1 hit, head global = Fx+0x47E728.
        private static readonly byte?[] WrapListIterPattern =
        {
            0x56,                                 // push esi
            0x8B, 0x35, null, null, null, null,   // mov esi, [headGlobal]
            0x85, 0xF6,                           // test esi, esi
            0x74, null,                           // jz
            0x68, null, null, null, null,         // push typeinfo
            0x8B, 0xCE,                           // mov ecx, esi
            0xE8, null, null, null, null,         // call typecheck
            0x84, 0xC0,                           // test al, al
            0x74, null,                           // jz
            0x8B, 0x76, 0x54                      // mov esi, [esi+0x54]
        };

        // Strategy-dispatcher tail call to the setter (the on-death autotarget path):
        //   53 32DB 85FF 74?? 6A00 6A00 57 8BCE E8????????
        // push ebx; xor bl,bl; test edi,edi; jz; push 0; push 0; push edi; mov ecx,P; call setter
        // Verified against the current client: exactly 1 hit at Fx+0x159FCC; the E8 at
        // match+0x0E targets the setter; the setter's caller return address for this
        // path is match+0x13.
        private static readonly byte?[] DispatcherTailPattern =
        {
            0x53,                                 // push ebx
            0x32, 0xDB,                           // xor bl, bl
            0x85, 0xFF,                           // test edi, edi
            0x74, null,                           // jz
            0x6A, 0x00,                           // push 0
            0x6A, 0x00,                           // push 0
            0x57,                                 // push edi
            0x8B, 0xCE,                           // mov ecx, esi
            0xE8                                  // call setter (rel32 follows)
        };

        // Setter prologue (current client): mov eax, [esp+4]; sub esp, 8; push ebx.
        private static readonly byte[] SetTargetPrologue = { 0x8B, 0x44, 0x24, 0x04, 0x83, 0xEC, 0x08, 0x53 };

        // Picker-core prologue: sub esp, 0x5C; mov ecx, [manager global]; push esi; call.
        // Unique in the current client (exactly 1 hit at Fx+0x83F20); the B9 operand is
        // the picker manager global, which must point inside the module.
        private static readonly byte?[] PickerCorePattern =
        {
            0x83, 0xEC, 0x5C,                     // sub esp, 0x5C
            0xB9, null, null, null, null,         // mov ecx, managerGlobal
            0x56,                                 // push esi
            0xE8                                  // call getManagerCtx
        };

        // Getter for the incoming 0x63 type-9 block. Its two absolute operands name
        // the ready flags and the 0xC0-byte id/timestamp buffer. Unique in the
        // unpacked current client at Fx+0x99230.
        private static readonly byte?[] BuffGetterPattern =
        {
            0xA0, null, null, null, null,
            0x24, 0x10,
            0xF6, 0xD8,
            0x1B, 0xC0,
            0x25, null, null, null, null,
            0xC3,
        };

        // First-person setter: stores its argument in the flag, then clears a bit on the local
        // player's wrapper when the flag is now 0. Both operands name the flag. Unique in the
        // unpacked client at Fx+0xA8CC0.
        private static readonly byte?[] FirstPersonSetterPattern =
        {
            0x53,                                 // push ebx
            0x8A, 0x5C, 0x24, 0x08,               // mov bl, [esp+8]
            0xB9, null, null, null, null,         // mov ecx, managerGlobal
            0x88, 0x1D, null, null, null, null,   // mov [flag], bl
            0xE8, null, null, null, null,         // call getLocalPlayer
            0x85, 0xC0,                           // test eax, eax
            0x74, 0x11,                           // jz
            0x8A, 0x0D, null, null, null, null,   // mov cl, [flag]
            0x84, 0xC9,                           // test cl, cl
            0x75, 0x07,                           // jnz
            0x80, 0xA0, 0xB2, 0x00, 0x00, 0x00, 0xFB, // and byte ptr [eax+0xB2], 0xFB
            0x8A, 0xC3,                           // mov al, bl
            0x5B, 0xC3                            // pop ebx; ret
        };

        private static uint FindFirstPersonFlag(IntPtr h, uint fx, uint fxSize)
        {
            if (fxSize < 0x100000) return 0;
            List<uint> hits = FindPattern(h, fx, fxSize, FirstPersonSetterPattern);
            if (hits.Count != 1) return 0;
            byte[] written = ReadRaw(h, hits[0] + 12, 4);
            byte[] tested = ReadRaw(h, hits[0] + 27, 4);
            if (written == null || tested == null) return 0;
            uint flag = BitConverter.ToUInt32(written, 0);
            if (flag != BitConverter.ToUInt32(tested, 0)) return 0;
            return flag >= fx && flag < fx + fxSize ? flag : 0;
        }

        private static void ResolveBuffBlock(IntPtr h, uint fx, uint fxSize,
            out uint buffBlock, out uint buffReadyFlags)
        {
            buffBlock = fx + Instance.BUFF_BLOCK;
            buffReadyFlags = fx + Instance.BUFF_READY_FLAGS;
            if (fxSize < 0x100000) return;
            List<uint> hits = FindPattern(h, fx, fxSize, BuffGetterPattern);
            if (hits.Count != 1) return;
            byte[] flagBytes = ReadRaw(h, hits[0] + 1, 4);
            byte[] blockBytes = ReadRaw(h, hits[0] + 12, 4);
            if (flagBytes == null || blockBytes == null) return;
            uint flags = BitConverter.ToUInt32(flagBytes, 0);
            uint block = BitConverter.ToUInt32(blockBytes, 0);
            if (flags >= fx && flags < fx + fxSize && block >= fx && block + 0xC0 <= fx + fxSize)
            {
                buffBlock = block;
                buffReadyFlags = flags;
            }
        }

        internal static byte[] ReadRaw(IntPtr h, uint addr, int size)
        {
            byte[] b = new byte[size];
            int r;
            return ReadProcessMemory(h, (IntPtr)addr, b, size, out r) && r == size ? b : null;
        }

        /// <summary>Chunked wildcard scan of a module's memory; returns absolute VAs of every match.</summary>
        internal static List<uint> FindPattern(IntPtr h, uint modBase, uint size, byte?[] pattern)
        {
            var hits = new List<uint>();
            const int chunk = 0x100000;
            int tail = pattern.Length - 1;
            byte[] carry = new byte[tail];
            int carryLen = 0;
            for (uint off = 0; off < size; off += chunk)
            {
                int want = (int)Math.Min(chunk, size - off);
                byte[] buf = new byte[want];
                int got;
                if (!ReadProcessMemory(h, (IntPtr)(modBase + off), buf, want, out got) || got <= 0)
                {
                    carryLen = 0;
                    continue;
                }
                byte[] scan = new byte[carryLen + got];
                Array.Copy(carry, 0, scan, 0, carryLen);
                Array.Copy(buf, 0, scan, carryLen, got);
                for (int i = 0; i + pattern.Length <= scan.Length; i++)
                {
                    bool m = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (pattern[j].HasValue && scan[i + j] != pattern[j].Value) { m = false; break; }
                    }
                    if (m) hits.Add(modBase + off + (uint)i - (uint)carryLen);
                }
                carryLen = Math.Min(tail, scan.Length);
                Array.Copy(scan, scan.Length - carryLen, carry, 0, carryLen);
            }
            return hits;
        }

        /// <summary>
        /// Resolves the game's target setter + the target-wrapper list head by signature
        /// scan. Fail-safe: any disagreement between call sites, a missing/invalid
        /// prologue, or an ambiguous list head leaves the outputs 0 (SetTarget disabled).
        /// </summary>
        private static void ResolveTargetFns(IntPtr h, uint fx, uint fxSize,
            out uint setTargetFn, out uint targetObjGlobal, out uint wrapListHead, out uint pickerFn, out uint dispatcherRetAddr)
        {
            setTargetFn = 0; targetObjGlobal = 0; wrapListHead = 0; pickerFn = 0; dispatcherRetAddr = 0;
            if (fxSize < 0x100000) return;

            List<uint> sites = FindPattern(h, fx, fxSize, SetTargetSitePattern);
            if (sites.Count > 0)
            {
                uint fn = 0, pglob = 0;
                bool ok = true;
                foreach (uint site in sites)
                {
                    byte[] pb = ReadRaw(h, site + 2, 4);
                    byte[] rb = ReadRaw(h, site + 23, 4);
                    if (pb == null || rb == null) { ok = false; break; }
                    uint pg = BitConverter.ToUInt32(pb, 0);
                    uint f = site + 27 + (uint)BitConverter.ToInt32(rb, 0);
                    if (fn == 0) { fn = f; pglob = pg; }
                    else if (fn != f || pglob != pg) { ok = false; break; }
                }
                if (ok)
                {
                    byte[] pro = ReadRaw(h, fn, SetTargetPrologue.Length);
                    ok = pro != null;
                    if (ok)
                    {
                        for (int i = 0; i < SetTargetPrologue.Length; i++)
                        {
                            if (pro[i] != SetTargetPrologue[i]) { ok = false; break; }
                        }
                    }
                }
                if (ok) { setTargetFn = fn; targetObjGlobal = pglob; }
            }

            List<uint> iters = FindPattern(h, fx, fxSize, WrapListIterPattern);
            uint head = 0;
            foreach (uint m in iters)
            {
                byte[] hb = ReadRaw(h, m + 3, 4);
                if (hb == null) continue;
                uint v = BitConverter.ToUInt32(hb, 0);
                if (v < fx || v >= fx + fxSize) continue; // global must live inside the module
                if (head == 0) head = v;
                else if (head != v) { head = 0; break; } // ambiguous -> disabled
            }
            wrapListHead = head;

            List<uint> pickers = FindPattern(h, fx, fxSize, PickerCorePattern);
            if (pickers.Count == 1)
            {
                byte[] mb = ReadRaw(h, pickers[0] + 4, 4);
                if (mb != null)
                {
                    uint mgr = BitConverter.ToUInt32(mb, 0);
                    if (mgr >= fx && mgr < fx + fxSize) pickerFn = pickers[0];
                }
            }

            if (setTargetFn != 0)
            {
                List<uint> tails = FindPattern(h, fx, fxSize, DispatcherTailPattern);
                if (tails.Count == 1)
                {
                    byte[] rb = ReadRaw(h, tails[0] + 0x0F, 4);
                    if (rb != null)
                    {
                        uint site = tails[0] + 0x0E; // the E8 itself
                        uint target = site + 5 + (uint)BitConverter.ToInt32(rb, 0);
                        if (target == setTargetFn) dispatcherRetAddr = site + 5;
                    }
                }
            }
        }

        // NB: code patching (Patch/AllocCave) lives in FFXI.Hooks — FFXI.Memory only
        // reads memory and calls game functions; it never modifies target code.

        // ---------- remote-thread call ----------

        /// <summary>
        /// Calls a thiscall-style game function in the target process via a scratch
        /// thunk + CreateRemoteThread (the long-standing EliteAPI/Ashita technique):
        /// pushes <paramref name="args"/> right-to-left, loads ecx, calls, captures al.
        /// Returns false when the thread could not be run; <paramref name="al"/> is the
        /// function's al return (0 can still mean success for the target-clear path).
        /// </summary>
        public bool CallRemote(uint fn, uint ecx, out byte al, params uint[] args)
        {
            al = 0;
            if (fn == 0) return false;
            var t = new List<byte>();
            for (int i = args.Length - 1; i >= 0; i--)
            {
                t.Add(0x68);
                t.AddRange(BitConverter.GetBytes(args[i]));   // push imm32
            }
            t.Add(0xB9); t.AddRange(BitConverter.GetBytes(ecx)); // mov ecx, imm32
            t.Add(0xB8); t.AddRange(BitConverter.GetBytes(fn));  // mov eax, imm32
            t.AddRange(new byte[] { 0xFF, 0xD0 });               // call eax
            int resultOff = t.Count + 8;                         // A2+imm32 (5) + xor eax,eax (2) + ret (1)
            t.Add(0xA2);                                         // mov [imm32], al
            int addrPatch = t.Count;
            t.AddRange(new byte[] { 0, 0, 0, 0 });
            t.AddRange(new byte[] { 0x31, 0xC0, 0xC3 });         // xor eax,eax; ret
            t.Add(0);                                            // result byte slot
            byte[] thunk = t.ToArray();

            IntPtr cave = VirtualAllocEx(Handle, IntPtr.Zero, thunk.Length, 0x3000, 0x40); // COMMIT|RESERVE, RWX
            if (cave == IntPtr.Zero) return false;
            try
            {
                BitConverter.GetBytes((uint)(cave.ToInt64() + resultOff)).CopyTo(thunk, addrPatch);
                if (!WriteProcessMemory(Handle, cave, thunk, thunk.Length, out _)) return false;
                IntPtr th = CreateRemoteThread(Handle, IntPtr.Zero, 0, cave, IntPtr.Zero, 0, IntPtr.Zero);
                if (th == IntPtr.Zero) return false;
                WaitForSingleObject(th, 5000);
                CloseHandle(th);
                byte[] rb = ReadRaw(Handle, (uint)(cave.ToInt64() + resultOff), 1);
                if (rb == null) return false;
                al = rb[0];
                return true;
            }
            finally
            {
                VirtualFreeEx(Handle, cave, 0, 0x8000); // MEM_RELEASE
            }
        }

        public bool IsAlive
        {
            get
            {
                try { Process.GetProcessById(Pid); return true; }
                catch { return false; }
            }
        }

        public byte[] Read(uint addr, int size)
        {
            if (addr == 0 || size <= 0) return null;
            byte[] b = new byte[size];
            int r;
            if (!ReadProcessMemory(Handle, (IntPtr)addr, b, size, out r) || r != size) return null;
            return b;
        }

        public uint Read32(uint addr)
        {
            byte[] b = Read(addr, 4);
            return b == null ? 0 : BitConverter.ToUInt32(b, 0);
        }

        public bool Write(uint addr, byte[] data)
        {
            if (addr == 0 || data == null) return false;
            int w;
            return WriteProcessMemory(Handle, (IntPtr)addr, data, data.Length, out w) && w == data.Length;
        }

        public bool Write32(uint addr, uint v) { return Write(addr, BitConverter.GetBytes(v)); }

        /// <summary>Scan all committed readable memory for a value at a fixed stride (used to re-locate the player struct).</summary>
        public uint ScanForU32(uint needle, int stride, Func<byte[], int, bool> extraCheck)
        {
            return Scan(stride, (buf, p, a) =>
                BitConverter.ToUInt32(buf, p) == needle && extraCheck(buf, p) ? a : 0);
        }

        /// <summary>
        /// Walks all committed readable memory in <paramref name="step"/>-byte increments,
        /// invoking cb(buffer, position, absoluteAddress). A nonzero return from cb stops
        /// the walk and becomes the result; 0 means no hit. Buffers carry 0x100 bytes of
        /// overlap so the callback may read a little past the position.
        /// </summary>
        public uint Scan(int step, Func<byte[], int, uint, uint> cb)
        {
            var mbi = new MEMORY_BASIC_INFORMATION();
            int mbiSize = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
            byte[] buf = new byte[0x400000 + 0x100];
            long addr = 0x10000;
            while (addr < 0x7FFF0000)
            {
                if (VirtualQueryEx(Handle, new IntPtr(addr), out mbi, mbiSize) == 0) break;
                long rbase = mbi.BaseAddress.ToInt64();
                long rsize = mbi.RegionSize.ToInt64();
                if (rsize <= 0) break;
                bool ok = mbi.State == 0x1000 && (mbi.Protect & 0x101) == 0; // committed, not NOACCESS/GUARD
                if (ok && rsize < 0x10000000)
                {
                    for (long off = 0; off < rsize; off += 0x400000)
                    {
                        int want = (int)Math.Min(0x400000 + 0x100, rsize - off);
                        if (want < 0x100) continue;
                        int got;
                        if (!ReadProcessMemory(Handle, new IntPtr(rbase + off), buf, want, out got) || got < 0x100) continue;
                        for (int p = 0; p + 0x100 <= got; p += step)
                        {
                            uint hit = cb(buf, p, (uint)(rbase + off + p));
                            if (hit != 0) return hit;
                        }
                    }
                }
                addr = rbase + rsize;
                if (addr <= rbase) break;
            }
            return 0;
        }
    }
}
