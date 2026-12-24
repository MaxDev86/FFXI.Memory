// Chat: in-process chat feed. Replaces the EliteFeed.exe UDP listener.
// The CurePlease Windower addon forwards 'incoming text' events to UDP 127.0.0.1:19770
// as "CUREPLEASE_<token>_chat_<name>_<mode>_<color>_<text>" (CurePlease3 addon) or without
// the token (older addons); we turn those into the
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

        private const string Prefix = "CUREPLEASE_";
        private const int TokenLength = 64;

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
            try { udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 19770)); }
            catch { return; }
            while (true)
            {
                try
                {
                    IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);
                    Handle(udp.Receive(ref ep));
                }
                catch { }
            }
        }

        /// <summary>Stores one addon datagram; anything that is not a chat message is ignored.</summary>
        internal static void Handle(byte[] datagram)
        {
            string msg = GameText.Raw.GetString(datagram);
            if (!msg.StartsWith(Prefix, StringComparison.Ordinal)) return;
            string payload = WithoutToken(msg.Substring(Prefix.Length));

            // chat_<name>_<mode>_<color>_<text>; the text may itself contain underscores.
            string[] fields = payload.Split(new[] { '_' }, 5);
            if (fields.Length != 5 || fields[0] != "chat" || fields[1].Length == 0) return;
            int mode; int.TryParse(fields[2], out mode);
            int color; int.TryParse(fields[3], out color);
            string text = fields[4].Replace("\r", " ").Replace("\n", " ");
            if (text.Length == 0 || text.Length > 500) return;

            lock (Sync)
            {
                Ring ring;
                if (!Rings.TryGetValue(fields[1], out ring)) { ring = new Ring(); Rings[fields[1]] = ring; }
                ring.Counter++;
                string csv = string.Format(
                    "{0:x2},00,00,ff{1:x6},{2:x8},{3:x8},00,00,00,00,00,00,00,00,00,00,00,00,00,00,00,{4}",
                    mode & 0xFF, color & 0xFFFFFF, ring.Counter, ring.Counter, text);
                ring.Lines.AddLast(csv);
                while (ring.Lines.Count > 50) ring.Lines.RemoveFirst();
            }
        }

        /// <summary>
        /// Drops the CurePlease3 session token. The token is a secret between that addon and its
        /// application, so it is only recognized here, not verified.
        /// </summary>
        private static string WithoutToken(string payload)
        {
            if (payload.Length <= TokenLength || payload[TokenLength] != '_') return payload;
            for (int i = 0; i < TokenLength; i++)
            {
                if (!Uri.IsHexDigit(payload[i])) return payload;
            }
            return payload.Substring(TokenLength + 1);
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
            byte[] bytes = GameText.Raw.GetBytes(line);
            int n = Math.Min(bytes.Length, size - 1);
            Array.Clear(buffer, 0, Math.Min(size, buffer.Length));
            Array.Copy(bytes, buffer, n);
            return true;
        }
    }
}
