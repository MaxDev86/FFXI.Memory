// Chat: in-process chat feed. Replaces the EliteFeed.exe UDP listener.
// The CurePlease Windower addon forwards 'incoming text' events to UDP 127.0.0.1:19770
// as "CUREPLEASE_chat_<name>_<mode>_<color>_<text>"; we turn those into the
// 22-field CSV lines the managed ChatTools parser expects (same format EliteFeed used,
// which matches the native GetChatLineRaw output).
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace FFXI.Memory.Engine
{
    internal static class Chat
    {
        private sealed class Ring
        {
            public readonly LinkedList<string> Lines = new LinkedList<string>();
            public uint Counter;
        }

        private static readonly Dictionary<string, Ring> Rings =
            new Dictionary<string, Ring>(StringComparer.OrdinalIgnoreCase);
        private static readonly object Sync = new object();
        private static int _started;

        public static void EnsureStarted()
        {
            if (Interlocked.Exchange(ref _started, 1) != 0) return;
            try
            {
                var t = new Thread(UdpLoop);
                t.IsBackground = true;
                t.Start();
            }
            catch { }
        }

        private static void UdpLoop()
        {
            UdpClient udp;
            try { udp = new UdpClient(new IPEndPoint(IPAddress.Any, 19770)); }
            catch { return; }
            while (true)
            {
                try
                {
                    IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);
                    string msg = Encoding.GetEncoding(1252).GetString(udp.Receive(ref ep));
                    if (!msg.StartsWith("CUREPLEASE_chat_")) continue;
                    string rest = msg.Substring(16);
                    int u1 = rest.IndexOf('_'); if (u1 <= 0) continue;
                    string name = rest.Substring(0, u1);
                    string r2 = rest.Substring(u1 + 1);
                    int u2 = r2.IndexOf('_'); if (u2 <= 0) continue;
                    int mode; int.TryParse(r2.Substring(0, u2), out mode);
                    string r3 = r2.Substring(u2 + 1);
                    int u3 = r3.IndexOf('_'); if (u3 <= 0) continue;
                    int color; int.TryParse(r3.Substring(0, u3), out color);
                    string text = r3.Substring(u3 + 1).Replace("\r", " ").Replace("\n", " ");
                    if (text.Length == 0 || text.Length > 500) continue;
                    lock (Sync)
                    {
                        Ring ring;
                        if (!Rings.TryGetValue(name, out ring)) { ring = new Ring(); Rings[name] = ring; }
                        ring.Counter++;
                        string csv = string.Format(
                            "{0:x2},00,00,ff{1:x6},{2:x8},{3:x8},00,00,00,00,00,00,00,00,00,00,00,00,00,00,00,{4}",
                            mode & 0xFF, color & 0xFFFFFF, ring.Counter, ring.Counter, text);
                        ring.Lines.AddLast(csv);
                        while (ring.Lines.Count > 50) ring.Lines.RemoveFirst();
                    }
                }
                catch { }
            }
        }

        private static string PlayerName(Instance inst)
        {
            byte[] pb = inst.ReadPlayer();
            if (pb == null) return null;
            int len = 0;
            while (len < 16 && pb[8 + len] != 0) len++;
            return len > 0 ? Encoding.ASCII.GetString(pb, 8, len) : null;
        }

        private static Ring RingFor(Instance inst)
        {
            string name = PlayerName(inst);
            if (name == null) return null;
            lock (Sync)
            {
                Ring ring;
                return Rings.TryGetValue(name, out ring) ? ring : null;
            }
        }

        public static int GetChatLineCount(Instance inst)
        {
            EnsureStarted();
            Ring ring = RingFor(inst);
            if (ring == null) return 0;
            lock (Sync) { return ring.Lines.Count; }
        }

        /// <summary>index 0 = newest line (matches native semantics the wrapper expects).</summary>
        public static bool GetChatLineRaw(Instance inst, int index, byte[] buffer, int size)
        {
            EnsureStarted();
            Ring ring = RingFor(inst);
            if (ring == null || index < 0) return false;
            string line = null;
            lock (Sync)
            {
                int pos = ring.Lines.Count - 1 - index;
                if (pos < 0) return false;
                var node = ring.Lines.First;
                for (int i = 0; i < pos && node != null; i++) node = node.Next;
                if (node != null) line = node.Value;
            }
            if (line == null) return false;
            byte[] bytes = Encoding.GetEncoding(1252).GetBytes(line);
            int n = Math.Min(bytes.Length, size - 1);
            Array.Clear(buffer, 0, Math.Min(size, buffer.Length));
            Array.Copy(bytes, buffer, n);
            return true;
        }
    }
}
