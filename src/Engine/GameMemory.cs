// GameMemory: process attach + read/write helpers for a 32-bit FFXI (pol.exe) process.
using System;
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

        /// <summary>
        /// RVA of LuaCore's ctx-global (the dword there points at the ctx struct all
        /// LuaCore-backed reads hang off). Located by signature scan at attach so a
        /// Windower rebuild of LuaCore.dll does not break every LuaCore-backed read;
        /// falls back to the last known RVA when the scan finds nothing.
        /// </summary>
        public readonly uint LuaCtxRva;

        private GameMemory(int pid, IntPtr h, uint fx, uint lua, uint luaCtxRva)
        {
            Pid = pid; Handle = h; FxBase = fx; LuaBase = lua; LuaCtxRva = luaCtxRva;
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
            uint fx = 0, lua = 0, luaSize = 0;
            try
            {
                Process p = Process.GetProcessById(pid);
                foreach (ProcessModule m in p.Modules)
                {
                    if (m.ModuleName.Equals("FFXiMain.dll", StringComparison.OrdinalIgnoreCase)) fx = (uint)m.BaseAddress.ToInt64();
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

            return new GameMemory(pid, h, fx, lua, luaCtxRva);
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
