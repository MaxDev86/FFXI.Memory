// Mmf: Windower shared-memory channels.
// Windower's Hook.dll (injected in the game) creates one named section per
// channel per game pid; the original EliteAPI.dll only ever OPENED them
// (OpenFileMappingA + MapViewOfFile, verified via IAT hooks) and wrote
// records into the mapped views. We do exactly the same.
//
// Keyboard section (SendString/SetKey):
//   +0x00 dword pending   (1 = new record for the consumer)
//   +0x04 byte  ready     (1 while consumer is idle; writer waits for it)
//   +0x08 dword type      (1 = key, 3 = string)
//   +0x0C byte  key code            (type 1)
//   +0x14 byte  down flag           (type 1)
//   +0x2C char  string[0x800]       (type 3)
//   Write order: type + payload, then dword[+0]=1, then byte[+4]=0.
//   Windower consumes the record and sets byte[+4] back to 1.
//
// Console section (Console*):
//   +0x00 dword new-command counter
//   +0x04 dword argc
//   +0x08 char  args[][0x800], null-terminated
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace FFXI.Memory.Engine
{
    internal static class Mmf
    {
        private const uint SECTION_ALL_ACCESS = 0xF001F;
        private const int STR_SLOT = 0x800;        // string slot size (incl. NUL)
        private const int STR_OFF = 0x2C;          // string payload offset (keyboard)
        private const int ARG_OFF = 0x08;          // args base offset (console)

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern IntPtr OpenFileMappingA(uint dwDesiredAccess, bool bInheritHandle, string lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr MapViewOfFile(IntPtr hFileMappingObject, uint dwDesiredAccess,
            uint dwFileOffsetHigh, uint dwFileOffsetLow, UIntPtr dwNumberOfBytesToMap);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        /// <summary>Opens and maps a whole named section; Zero when it does not exist.</summary>
        public static IntPtr Open(string name)
        {
            IntPtr h = OpenFileMappingA(SECTION_ALL_ACCESS, false, name);
            if (h == IntPtr.Zero) return IntPtr.Zero;
            IntPtr view = MapViewOfFile(h, SECTION_ALL_ACCESS, 0, 0, UIntPtr.Zero);
            CloseHandle(h);
            return view;
        }

        public static void Close(IntPtr view)
        {
            if (view != IntPtr.Zero) UnmapViewOfFile(view);
        }

        // ---------------- keyboard channel ----------------

        private static bool WaitReady(IntPtr kb)
        {
            // v8: up to 10 polls, Sleep(10) between them, while byte[+4] == 0.
            for (int i = 0; i < 10; i++)
            {
                if (Marshal.ReadByte(kb, 4) != 0) return true;
                Thread.Sleep(10);
            }
            return false;
        }

        public static void SendString(IntPtr kb, string str)
        {
            TrySendString(kb, str, out _);
        }

        public static bool TrySendString(IntPtr kb, string str, out string error)
        {
            error = null;
            if (kb == IntPtr.Zero)
            {
                error = "Windower keyboard channel is unavailable";
                return false;
            }

            if (string.IsNullOrEmpty(str))
            {
                error = "Command is empty";
                return false;
            }

            byte[] bytes = Encoding.Default.GetBytes(str);
            if (bytes.Length > STR_SLOT - 1)
            {
                byte[] truncated = new byte[STR_SLOT - 1];
                Array.Copy(bytes, truncated, STR_SLOT - 1);
                bytes = truncated;
            }

            if (!WaitReady(kb))
            {
                error = "Windower keyboard channel remained busy for 100 ms; command was not queued";
                return false;
            }

            Marshal.WriteInt32(kb, 8, 3);                       // type = string
            Marshal.Copy(bytes, 0, IntPtr.Add(kb, STR_OFF), bytes.Length);
            Marshal.WriteByte(kb, STR_OFF + bytes.Length, 0);   // NUL terminate
            Marshal.WriteInt32(kb, 0, 1);                       // pending
            Marshal.WriteByte(kb, 4, 0);                        // busy
            return true;
        }

        public static void SetKey(IntPtr kb, byte key, bool down)
        {
            TrySetKey(kb, key, down, out _);
        }

        public static bool TrySetKey(IntPtr kb, byte key, bool down, out string error)
        {
            error = null;
            if (kb == IntPtr.Zero)
            {
                error = "Windower keyboard channel is unavailable";
                return false;
            }

            if (!WaitReady(kb))
            {
                error = "Windower keyboard channel remained busy for 100 ms; key event was not queued";
                return false;
            }

            Marshal.WriteInt32(kb, 8, 1);                       // type = key
            Marshal.WriteByte(kb, 0x0C, key);
            Marshal.WriteByte(kb, 0x14, down ? (byte)1 : (byte)0);
            Marshal.WriteInt32(kb, 0, 1);                       // pending
            Marshal.WriteByte(kb, 4, 0);                        // busy
            return true;
        }

        // ---------------- console channel ----------------

        /// <summary>True when the counter changed since the previous call (cache is updated).</summary>
        public static bool IsNewCommand(IntPtr con, ref int lastCounter)
        {
            if (con == IntPtr.Zero) return false;
            int current = Marshal.ReadInt32(con, 0);
            if (current == lastCounter) return false;
            lastCounter = current;
            return true;
        }

        public static int GetArgCount(IntPtr con)
        {
            return con == IntPtr.Zero ? 0 : Marshal.ReadInt32(con, 4);
        }

        /// <summary>Copies arg[index] into buffer (zeroed first); returns its length, 0 on failure.</summary>
        public static int GetArg(IntPtr con, int index, byte[] buffer, int size)
        {
            if (con == IntPtr.Zero || buffer == null || index < 0 || size <= 0) return 0;
            int argc = Marshal.ReadInt32(con, 4);
            if (index >= argc) return 0;
            Array.Clear(buffer, 0, Math.Min(size, buffer.Length));
            IntPtr slot = IntPtr.Add(con, ARG_OFF + index * STR_SLOT);
            int len = 0;
            while (len < STR_SLOT - 1 && Marshal.ReadByte(slot, len) != 0) len++;
            if (len > size - 1) len = size - 1;
            if (len <= 0) return 0;
            Marshal.Copy(slot, buffer, 0, len);
            return len;
        }
    }
}
