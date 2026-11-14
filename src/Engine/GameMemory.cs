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

        private GameMemory(int pid, IntPtr h, uint fx, uint lua)
        {
            Pid = pid; Handle = h; FxBase = fx; LuaBase = lua;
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
            uint fx = 0, lua = 0;
            try
            {
                Process p = Process.GetProcessById(pid);
                foreach (ProcessModule m in p.Modules)
                {
                    if (m.ModuleName.Equals("FFXiMain.dll", StringComparison.OrdinalIgnoreCase)) fx = (uint)m.BaseAddress.ToInt64();
                    else if (m.ModuleName.Equals("LuaCore.dll", StringComparison.OrdinalIgnoreCase)) lua = (uint)m.BaseAddress.ToInt64();
                }
            }
            catch { }
            if (fx == 0) { CloseHandle(h); LastAttachError = -1; return null; }
            return new GameMemory(pid, h, fx, lua);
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
