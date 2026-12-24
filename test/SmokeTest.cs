// Smoke test for the managed FFXI.Memory rewrite.
// Usage: SmokeTest.exe <pid>   (needs admin; writes SmokeTest.log next to the exe)
//        SmokeTest.exe <pid> known | bags | windows[=seconds] | write-...   see docs/live-checks.md
//        SmokeTest.exe <pid> buffscan=<id1>[,<id2>]   locate live buff array (standalone scanner)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using FFXI.Memory;

class SmokeTest
{
    static StreamWriter log;
    static EliteAPI api;
    static void L(string s)
    {
        Console.WriteLine(s);
        try { log.WriteLine(s); log.Flush(); } catch { }
    }

    /// <summary>Normalizes an angle to [-pi, pi].</summary>
    static double NormAngle(double a)
    {
        const double twoPi = Math.PI * 2.0;
        return a - twoPi * Math.Round(a / twoPi);
    }

    /// <summary>Prints the names of all commands of one kind that the library reports as available.</summary>
    static void ListKnown(EliteAPI a, string label, uint firstNativeId, Func<uint, bool> has)
    {
        var names = new List<string>();
        for (uint n = 0; n < 512; n++)
        {
            if (!has(firstNativeId + n)) continue;
            EliteAPI.IAbility res = a.Resources.GetAbility(firstNativeId + n);
            string name = res != null && res.Name != null && res.Name.Length > 0 ? res.Name[0] : null;
            names.Add(n + (string.IsNullOrEmpty(name) ? "" : " " + name));
        }
        L(label + " (" + names.Count + "): " + string.Join(", ", names));
    }

    /// <summary>One line per window or minigame, "-" when it is not open.</summary>
    static Dictionary<string, string> DescribeWindows(EliteAPI a)
    {
        var o = new Dictionary<string, string>();
        EliteAPI.DialogInfo dialog = a.Dialog.GetDialog();
        o["dialog"] = dialog.RawDialog.Length == 0 ? "-" : string.Format("id={0:X8} index={1} options on screen={2} question='{3}' options in text=[{4}] visible=[{5}]",
            a.Dialog.DialogId, a.Dialog.DialogIndex, a.Dialog.DialogOptionCount, dialog.Question, string.Join(" | ", dialog.Options),
            string.Join(" | ", a.Dialog.GetVisibleOptions()));
        var items = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            EliteAPI.TradeItem t = a.TradeMenu.GetTradeItem(i);
            items.Add(t.ItemId + "@" + t.ItemIndex + "x" + t.ItemCount);
        }
        o["trade"] = a.TradeMenu.IsTradeMenuOpen ? string.Join(" ", items) : "-";
        items.Clear();
        foreach (EliteAPI.CraftItem c in a.CraftMenu.GetCraftItems()) items.Add(c.ItemId + "@" + c.Index + "x" + c.Count);
        o["synthesis"] = a.CraftMenu.IsCraftMenuOpen ? string.Join(" ", items) : "-";
        o["crafting"] = a.CraftMenu.IsCrafting.ToString();
        o["item"] = a.Inventory.SelectedItemId == 0 ? "-" : string.Format("id={0} bag index={1} name='{2}'",
            a.Inventory.SelectedItemId, a.Inventory.SelectedItemIndex, a.Inventory.SelectedItemName);
        o["quantity"] = a.Inventory.ShopItemCountMax == 0 ? "-" : a.Inventory.ShopItemCount + " of " + a.Inventory.ShopItemCountMax;
        o["fish"] = a.Fish.MaxStamina == 0 ? "-" : string.Format("stamina={0}/{1} time left={2}s parameters={3},{4},{5},{6}",
            a.Fish.Stamina, a.Fish.MaxStamina, a.Fish.FightTime / 60, a.Fish.Id1, a.Fish.Id2, a.Fish.Id3, a.Fish.Id4);
        return o;
    }

    static int WriteWindow(EliteAPI a, string arg)
    {
        int eq = arg.IndexOf('=');
        if (eq < 0) { L("write: value missing"); return 1; }
        string kind = arg.Substring(0, eq).ToLowerInvariant();
        int[] v = Array.ConvertAll(arg.Substring(eq + 1).Split(','), int.Parse);
        bool ok;
        if (kind == "write-quantity" && v.Length == 1)
        {
            if (v[0] < 1 || (uint)v[0] > a.Inventory.ShopItemCountMax)
            {
                L("write: quantity out of range or window closed");
                return 2;
            }
            a.Inventory.ShopItemCountMax = (byte)v[0]; // sets the current amount, as in the original API
            ok = a.Inventory.ShopItemCount == v[0];
        }
        else if (kind == "write-price" && v.Length == 1) ok = a.Inventory.SetBazaarPrice(v[0]);
        else if (kind == "write-trade" && v.Length == 4)
            ok = a.TradeMenu.SetTradeItem(v[0], new EliteAPI.TradeItem { ItemId = checked((ushort)v[1]), ItemIndex = checked((byte)v[2]), ItemCount = checked((byte)v[3]) });
        else if (kind == "write-craft" && v.Length == 4)
            ok = a.CraftMenu.SetCraftItem(v[0], checked((ushort)v[1]), checked((byte)v[2]), checked((byte)v[3]));
        else { L("write: unknown value '" + arg + "'"); return 1; }
        L(arg + " -> " + (ok ? "written" : "refused (window closed or value out of range)"));
        return ok ? 0 : 2;
    }

    static int Main(string[] args)
    {
        try { log = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SmokeTest.log"), false); } catch { }
        if (args.Length < 1) { L("usage: SmokeTest <pid>"); return 1; }
        int pid = int.Parse(args[0]);
        if (args.Length >= 2 && args[1].StartsWith("buffscan=", StringComparison.OrdinalIgnoreCase))
        {
            var parts = args[1].Substring(args[1].IndexOf('=') + 1)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var ids = new ushort[parts.Length];
            for (int i = 0; i < parts.Length; i++) ids[i] = ushort.Parse(parts[i]);
            return BuffScan.Run(pid, ids);
        }
        if (args.Length >= 2 && args[1].StartsWith("equipscan=", StringComparison.OrdinalIgnoreCase))
        {
            // equipscan=<itemId>[,<equipSlotIndex>] — item must be EQUIPPED; slot index
            // is its equipment slot (2 = ranged/instrument default; 0 = main, 1 = sub...).
            var parts = args[1].Substring(args[1].IndexOf('=') + 1)
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            ushort itemId = ushort.Parse(parts[0]);
            int slotIdx = parts.Length > 1 ? int.Parse(parts[1]) : 2;
            return EquipScan.Run(pid, itemId, slotIdx);
        }
        if (args.Length >= 2 && args[1].Equals("maskdump", StringComparison.OrdinalIgnoreCase))
        {
            return MaskDump.Run(pid);
        }
        if (args.Length >= 2 && args[1].StartsWith("castbar", StringComparison.OrdinalIgnoreCase))
        {
            // castbar[=seconds]: high-frequency poller (5 ms) that watches the whole
            // window and summarizes each cast as one event line (start / min ratio /
            // duration) — NiTro-speed casts are sub-second, so per-change printing at
            // human pace would miss them. Sing/cast in-game at any point while it runs.
            // If an in-game cast bar visibly appears but no event is logged, the gauge
            // read is broken for that cast type or session.
            int seconds = 60;
            int eq = args[1].IndexOf('=');
            if (eq >= 0) seconds = int.Parse(args[1].Substring(eq + 1));
            try
            {
                var watchApi = new EliteAPI(pid);
                L("castbar: polling every 5ms for " + seconds + "s — cast in-game at any time");
                var sw = System.Diagnostics.Stopwatch.StartNew();
                bool inCast = false;
                double castStart = 0;
                float minRatio = 1f;
                int events = 0;
                while (sw.Elapsed < TimeSpan.FromSeconds(seconds))
                {
                    float v = watchApi.CastBar.Percent;
                    double t = sw.Elapsed.TotalSeconds;
                    if (!inCast)
                    {
                        if (v >= 0f && v < 0.98f)
                        {
                            inCast = true;
                            castStart = t;
                            minRatio = v;
                        }
                    }
                    else
                    {
                        if (v >= 0f && v < minRatio) minRatio = v;
                        if (v >= 0.99f)
                        {
                            events++;
                            L(string.Format("  cast #{0}: start={1,6:0.000}s  min={2:0.000}  duration={3:0.000}s",
                                events, castStart, minRatio, t - castStart));
                            inCast = false;
                        }
                    }
                    System.Threading.Thread.Sleep(5);
                }
                L("castbar: done — " + events + " cast event(s) observed");
                return 0;
            }
            catch (Exception e) { L("castbar watch failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("bufftimes", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                using var buffApi = new EliteAPI(pid);
                EliteAPI.BuffTimeRemaining[] buffs = buffApi.Player.GetBuffTimes();
                if (buffs == null)
                {
                    L("bufftimes: client buff block unavailable");
                    return 2;
                }
                L("bufftimes: " + buffs.Length + " active entr" + (buffs.Length == 1 ? "y" : "ies"));
                for (int i = 0; i < buffs.Length; i++)
                    L(string.Format("  slot {0}: buff={1} remaining={2}s ({3}m {4}s)",
                        i, buffs[i].BuffId, buffs[i].Seconds, buffs[i].Seconds / 60, buffs[i].Seconds % 60));
                return 0;
            }
            catch (Exception e) { L("bufftimes failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].StartsWith("merits", StringComparison.OrdinalIgnoreCase))
        {
            // merits[=jobId]: dump both 32-byte job merit records; defaults to BRD.
            int jobId = 10;
            int eq = args[1].IndexOf('=');
            if (eq >= 0) jobId = int.Parse(args[1].Substring(eq + 1));
            try
            {
                using var meritApi = new EliteAPI(pid);
                for (int group = 1; group <= 2; group++)
                {
                    var ranks = new string[0x20];
                    for (int i = 0; i < ranks.Length; i++)
                        ranks[i] = meritApi.Player.GetMeritRank(jobId, group, i).ToString();
                    L(string.Format("merits: job={0} group={1} ranks={2}", jobId, group, string.Join(",", ranks)));
                }
                if (jobId == 10)
                {
                    L(string.Format("BRD Group II: Nightingale={0} Troubadour={1}",
                        meritApi.Player.GetMeritRank(10, 2, 0), meritApi.Player.GetMeritRank(10, 2, 1)));
                }
                return 0;
            }
            catch (Exception e) { L("merits failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].StartsWith("settarget=", StringComparison.OrdinalIgnoreCase))
        {
            // settarget=<index>: exercises Native.SetTarget (game's own setter via
            // remote thread). index 0 clears the target.
            int idx = int.Parse(args[1].Substring(args[1].IndexOf('=') + 1));
            try
            {
                var stApi = new EliteAPI(pid);
                var before = stApi.Target.GetTargetInfo();
                L(string.Format("before: idx={0} id=0x{1:X8} name={2}", before.TargetIndex, before.TargetId, before.TargetName));
                bool ok = stApi.Target.SetTarget(idx);
                var after = stApi.Target.GetTargetInfo();
                L(string.Format("SetTarget({0}) -> {1}; after: idx={2} id=0x{3:X8} name={4}",
                    idx, ok, after.TargetIndex, after.TargetId, after.TargetName));
                stApi.Dispose();
                return ok ? 0 : 2;
            }
            catch (Exception e) { L("settarget failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("ability", StringComparison.OrdinalIgnoreCase))
        {
            // ability: exercises the wrapper resource + mask path (Resources.GetAbility ->
            // Player.HasAbility) that reports Nightingale "not learned" inside Cure-Please,
            // while raw mask reads (maskdump) show bit 163 set.
            try
            {
                var probeApi = new EliteAPI(pid);
                EliteAPI.IAbility ab = probeApi.Resources.GetAbility("Nightingale", 0);
                L(string.Format("resource Nightingale: ID={0} TimerID={1} Type={2}", ab.ID, ab.TimerID, ab.Type));
                L(string.Format("HasAbility(675)={0} HasAbility(163)={1} HasAbility(25)={2}",
                    probeApi.Player.HasAbility(675), probeApi.Player.HasAbility(163), probeApi.Player.HasAbility(25)));
                L(string.Format("HasSpell(398)={0} HasSpell(378)={1} HasSpell(3)={2}",
                    probeApi.Player.HasSpell(398), probeApi.Player.HasSpell(378), probeApi.Player.HasSpell(3)));
                return 0;
            }
            catch (Exception e) { L("ability probe failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("position", StringComparison.OrdinalIgnoreCase))
        {
            // position: read-only check of the offsets used by the position setters. Every
            // entity/wrapper pair must agree while the character runs and turns.
            try
            {
                using (var pApi = new EliteAPI(pid))
                {
                    object mem = GcTarget(TestInstance(pApi)).GetType().GetField("Mem").GetValue(GcTarget(TestInstance(pApi)));
                    var read = mem.GetType().GetMethod("Read", new[] { typeof(uint), typeof(int) });
                    for (int s = 0; s < 20; s++)
                    {
                        uint e = (uint)EliteAPI.GetEntityPointer(TestInstance(pApi), pApi.Entity.LocalPlayerIndex);
                        var eb = e == 0 ? null : (byte[])read.Invoke(mem, new object[] { e, 0xA4 });
                        uint q = eb == null ? 0 : BitConverter.ToUInt32(eb, 0xA0);
                        var qb = q == 0 ? null : (byte[])read.Invoke(mem, new object[] { q, 0x74 });
                        if (qb == null) L("position: entity or wrapper unavailable");
                        else
                            L(string.Format("wrapper->entity {0} | X {1:0.00}/{2:0.00} Y {3:0.00}/{4:0.00} Z {5:0.00}/{6:0.00} H {7:0.000}/{8:0.000} | next={9:X8}",
                                BitConverter.ToUInt32(qb, 0x70) == e ? "OK" : "MISMATCH",
                                BitConverter.ToSingle(qb, 0x34), BitConverter.ToSingle(eb, 0x04),
                                BitConverter.ToSingle(qb, 0x38), BitConverter.ToSingle(eb, 0x08),
                                BitConverter.ToSingle(qb, 0x3C), BitConverter.ToSingle(eb, 0x0C),
                                BitConverter.ToSingle(qb, 0x48), BitConverter.ToSingle(eb, 0x18),
                                BitConverter.ToUInt32(qb, 0x54)));
                        System.Threading.Thread.Sleep(500);
                    }
                }
                return 0;
            }
            catch (Exception ex) { L("position ex: " + ex); return 1; }
        }
        if (args.Length >= 2 && args[1].Equals("facing", StringComparison.OrdinalIgnoreCase))
        {
            // facing: calibrates the heading convention. Prints player H/X/Y/Z and the
            // current target's position once per second, plus every plausible bearing
            // formula. Lock onto a mob in-game (character auto-faces it): the formula
            // whose (bearing - H) stays ~0 is the correct one.
            try
            {
                var fApi = new EliteAPI(pid);
                L("facing: sampling 1/s for 60s — lock onto a mob so the character faces it");
                for (int s = 0; s < 60; s++)
                {
                    float px = fApi.Player.X, py = fApi.Player.Y, pz = fApi.Player.Z, ph = fApi.Player.H;
                    var ti = fApi.Target.GetTargetInfo();
                    string line = string.Format("player: H={0,7:0.000}  X={1,9:0.00} Y={2,9:0.00} Z={3,9:0.00}", ph, px, py, pz);
                    if (ti.TargetIndex > 0)
                    {
                        var e = fApi.Entity.GetStaticEntity((int)ti.TargetIndex);
                        double dx = e.X - px, dy = e.Y - py, dz = e.Z - pz;
                        double b1 = Math.Atan2(dz, dx), b2 = Math.Atan2(dy, dx);
                        double b3 = Math.Atan2(dx, dy), b4 = Math.Atan2(dx, dz);
                        line += string.Format(
                            "  target[{0}] {1} dX={2,7:0.00} dY={3,7:0.00} dZ={4,7:0.00} | atan2(dZ,dX)={5,7:0.000} atan2(dY,dX)={6,7:0.000} atan2(dX,dY)={7,7:0.000} atan2(dX,dZ)={8,7:0.000} | off: {9,6:0.000} {10,6:0.000} {11,6:0.000} {12,6:0.000}",
                            ti.TargetIndex, e.Name, dx, dy, dz,
                            b1, b2, b3, b4,
                            NormAngle(b1 - ph), NormAngle(b2 - ph), NormAngle(b3 - ph), NormAngle(b4 - ph));
                    }
                    L(line);
                    System.Threading.Thread.Sleep(1000);
                }
                fApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("facing probe failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("who", StringComparison.OrdinalIgnoreCase))
        {
            // who: one-shot sanity read — is the character logged in, which entity slot
            // is the local player, and what do the first slots of the entity array hold.
            try
            {
                var wApi = new EliteAPI(pid);
                int lp = wApi.Entity.LocalPlayerIndex;
                L(string.Format("LocalPlayerIndex={0}  Player.Name='{1}'", lp, wApi.Player.Name));
                var le = wApi.Entity.GetStaticEntity(lp);
                L(string.Format("player slot: name='{0}' sid=0x{1:X8} hp%={2} X={3:0.00} Y={4:0.00} Z={5:0.00} H={6:0.000} dist={7:0.0} spawn=0x{8:X8} type={9}",
                    le.Name, le.ServerID, le.HealthPercent, le.X, le.Y, le.Z, le.H, le.Distance, le.SpawnFlags, le.Type));
                L("first 32 populated slots:");
                for (int i = 0; i < 0x900 && i < 2304; i++)
                {
                    var en = wApi.Entity.GetStaticEntity(i);
                    if (en.ServerID == 0) continue;
                    if (i > 31 && en.Name != wApi.Player.Name) continue;
                    L(string.Format("  [{0}] '{1}' sid=0x{2:X8} X={3:0.00} Y={4:0.00} Z={5:0.00} H={6:0.000} spawn=0x{7:X8} type={8}",
                        i, en.Name, en.ServerID, en.X, en.Y, en.Z, en.H, en.SpawnFlags, en.Type));
                    if (i > 200) break;
                }
                wApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("who probe failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("mobs", StringComparison.OrdinalIgnoreCase))
        {
            // mobs: full entity-array scan; prints every slot with the monster flag set.
            try
            {
                var mApi = new EliteAPI(pid);
                var pe = mApi.Entity.GetStaticEntity(mApi.Entity.LocalPlayerIndex);
                L(string.Format("player[{0}] '{1}' X={2:0.00} Y={3:0.00} Z={4:0.00} H={5:0.000}",
                    mApi.Entity.LocalPlayerIndex, mApi.Player.Name, pe.X, pe.Y, pe.Z, pe.H));
                int found = 0, populated = 0;
                var typeCounts = new Dictionary<int, int>();
                for (int i = 1; i < 2304; i++)
                {
                    var en = mApi.Entity.GetStaticEntity(i);
                    if (en.ServerID == 0) continue;
                    populated++;
                    typeCounts[en.Type] = (typeCounts.ContainsKey(en.Type) ? typeCounts[en.Type] : 0) + 1;
                    if ((en.SpawnFlags & 0x10) == 0) continue;
                    found++;
                    L(string.Format("  [{0}] '{1}' sid=0x{2:X8} hp%={3} X={4:0.00} Y={5:0.00} Z={6:0.00} H={7:0.000} dist={8:0.0}",
                        i, en.Name, en.ServerID, en.HealthPercent, en.X, en.Y, en.Z, en.H, en.Distance));
                }
                var sb = new StringBuilder("populated slots: " + populated + "  types:");
                foreach (var kv in typeCounts) sb.Append(' ').Append(kv.Key).Append('=').Append(kv.Value);
                L(sb.ToString());
                L("mobs found: " + found);
                mApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("mobs scan failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].StartsWith("deathwatch", StringComparison.OrdinalIgnoreCase))
        {
            // deathwatch: snapshots every mob-flagged entity's raw struct, then logs
            // dword diffs (offsets >= 0x60) every 200ms for 120s. Kill mobs while it
            // runs — the offsets that flip at death / despawn / slot recycle identify
            // the reliable alive-or-spawned discriminator.
            try
            {
                var dApi = new EliteAPI(pid);
                const int size = 0x238;
                var idxs = new List<int>();
                for (int i = 1; i < 2304; i++)
                {
                    var en = dApi.Entity.GetStaticEntity(i);
                    if (en.ServerID != 0 && (en.SpawnFlags & 0x10) != 0)
                        idxs.Add(i);
                }
                L("deathwatch: tracking " + idxs.Count + " mob slot(s) for 120s — kill one or more now");
                var prev = new Dictionary<int, byte[]>();
                foreach (int i in idxs)
                {
                    var en = dApi.Entity.GetStaticEntity(i);
                    L(string.Format("  [{0}] '{1}' sid=0x{2:X8} hp%={3} dist={4:0.0}",
                        i, en.Name, en.ServerID, en.HealthPercent, en.Distance));
                }
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (sw.Elapsed.TotalSeconds < 120)
                {
                    foreach (int i in idxs)
                    {
                        byte[] cur = new byte[size];
                        if (!dApi.Entity.GetEntityData(i, 0, cur, size)) continue;
                        byte[] pr;
                        if (prev.TryGetValue(i, out pr))
                        {
                            var sb = new StringBuilder();
                            for (int o = 0x60; o < size; o += 4)
                            {
                                uint a = BitConverter.ToUInt32(pr, o), b = BitConverter.ToUInt32(cur, o);
                                if (a != b) sb.Append(string.Format(" +{0:X2}:{1:X8}>{2:X8}", o, a, b));
                            }
                            if (sb.Length > 0)
                                L(string.Format("t={0,6:0.0}s [{1}]{2}", sw.Elapsed.TotalSeconds, i, sb));
                        }
                        prev[i] = cur;
                    }
                    System.Threading.Thread.Sleep(200);
                }
                L("deathwatch: done");
                dApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("deathwatch failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("alive", StringComparison.OrdinalIgnoreCase))
        {
            // alive: baseline dump of the deathwatch discriminator fields for every
            // mob-flagged slot, so we can correlate values with visually alive/dead.
            try
            {
                var aApi = new EliteAPI(pid);
                L(string.Format("layout: Status=0x{0:X} WarpPointer=0x{1:X} HealthPercent=0x{2:X} Type=0x{3:X}",
                    (int)Marshal.OffsetOf(typeof(EliteAPI.EntityEntry), "Status"),
                    (int)Marshal.OffsetOf(typeof(EliteAPI.EntityEntry), "WarpPointer"),
                    (int)Marshal.OffsetOf(typeof(EliteAPI.EntityEntry), "HealthPercent"),
                    (int)Marshal.OffsetOf(typeof(EliteAPI.EntityEntry), "Type")));
                for (int i = 1; i < 2304; i++)
                {
                    var en = aApi.Entity.GetStaticEntity(i);
                    if (en.ServerID == 0 || (en.SpawnFlags & 0x10) == 0) continue;
                    byte[] raw = new byte[0x238];
                    if (!aApi.Entity.GetEntityData(i, 0, raw, raw.Length)) continue;
                    L(string.Format("  [{0}] '{1}' sid=0x{2:X8} hp%={3} type={4} spawn=0x{5:X8} claim=0x{6:X8} +16C=0x{7:X8} +170=0x{8:X8} dist={9:0.0}",
                        i, en.Name, en.ServerID, en.HealthPercent, en.Type, en.SpawnFlags, en.ClaimID,
                        BitConverter.ToUInt32(raw, 0x16C),
                        BitConverter.ToUInt32(raw, 0x170),
                        en.Distance));
                }
                aApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("alive probe failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("party", StringComparison.OrdinalIgnoreCase))
        {
            // party: dump the party/alliance member list with entity slots, to verify
            // that trusts appear and that TargetIndex maps to their entity slot.
            try
            {
                var pApi = new EliteAPI(pid);
                var members = pApi.Party.GetPartyMembers();
                L("party members: " + members.Count);
                foreach (var m in members)
                {
                    string entName = "?";
                    if (m.TargetIndex > 0 && m.TargetIndex < 2304)
                        entName = pApi.Entity.GetStaticEntity((int)m.TargetIndex).Name;
                    L(string.Format("  idx={0} member#{1} '{2}' id=0x{3:X8} entitySlot={4} -> '{5}' hp={6}/{7}",
                        m.Index, m.MemberNumber, m.Name, m.ID, m.TargetIndex, entName, m.CurrentHP, m.CurrentMP));
                }
                pApi.Dispose();
                return 0;
            }
            catch (Exception e) { L("party probe failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("known", StringComparison.OrdinalIgnoreCase))
        {
            // known: lists every weapon skill, ability, pet command and trait the library reports.
            // Read-only. Compare with the in-game Abilities menu and the Status > Job Traits list.
            try
            {
                using (var kApi = new EliteAPI(pid))
                {
                    ListKnown(kApi, "weapon skills", 0, kApi.Player.HasWeaponSkill);
                    ListKnown(kApi, "job abilities", 512, kApi.Player.HasAbility);
                    ListKnown(kApi, "pet commands", 1024, kApi.Player.HasPetCommand);
                    ListKnown(kApi, "traits", 1536, kApi.Player.HasTrait);
                }
                return 0;
            }
            catch (Exception e) { L("known failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].Equals("bags", StringComparison.OrdinalIgnoreCase))
        {
            // bags: reported count and capacity of every bag. Read-only.
            try
            {
                using (var bApi = new EliteAPI(pid))
                {
                    for (int b = 0; b < 18; b++)
                        L(string.Format("bag {0,2}: count={1,2} capacity={2}",
                            b, bApi.Inventory.GetContainerCount(b), bApi.Inventory.GetContainerMaxCount(b)));
                }
                return 0;
            }
            catch (Exception e) { L("bags failed: " + e); return 2; }
        }
        if (args.Length >= 2 && (args[1].Equals("windows", StringComparison.OrdinalIgnoreCase)
            || args[1].StartsWith("windows=", StringComparison.OrdinalIgnoreCase)))
        {
            // windows[=seconds]: prints dialog, trade, synthesis, item, quantity and fish values
            // whenever they change. Read-only.
            int eq = args[1].IndexOf('=');
            int seconds = eq >= 0 ? int.Parse(args[1].Substring(eq + 1)) : 120;
            try
            {
                using (var wApi = new EliteAPI(pid))
                {
                    L("windows: watching for " + seconds + "s");
                    var last = new Dictionary<string, string>();
                    var clock = Stopwatch.StartNew();
                    while (clock.Elapsed.TotalSeconds < seconds)
                    {
                        foreach (KeyValuePair<string, string> line in DescribeWindows(wApi))
                        {
                            string old;
                            if (last.TryGetValue(line.Key, out old) && old == line.Value) continue;
                            last[line.Key] = line.Value;
                            L(string.Format("{0,7:0.0}s {1,-9} {2}", clock.Elapsed.TotalSeconds, line.Key, line.Value));
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                }
                return 0;
            }
            catch (Exception e) { L("windows failed: " + e); return 2; }
        }
        if (args.Length >= 2 && args[1].StartsWith("write-", StringComparison.OrdinalIgnoreCase))
        {
            // Writes one value into the matching open window. Nothing is confirmed or sent; that
            // still takes a key press in game.
            //   write-quantity=N | write-price=N | write-trade=slot,itemId,bagIndex,count
            //   write-craft=slot,itemId,bagIndex,count
            try
            {
                using (var sApi = new EliteAPI(pid)) return WriteWindow(sApi, args[1]);
            }
            catch (Exception e) { L("write failed: " + e); return 2; }
        }
        string follow = null;
        if (args.Length >= 2 && args[1].StartsWith("follow=", StringComparison.OrdinalIgnoreCase))
            follow = args[1].Substring(args[1].IndexOf('=') + 1);
        if (follow != null) L("follow=" + follow);
        int? setView = null;
        if (args.Length >= 2 && args[1].StartsWith("viewmode=", StringComparison.OrdinalIgnoreCase))
            setView = int.Parse(args[1].Substring(args[1].IndexOf('=') + 1));
        //EliteAPI api;
        try { api = new EliteAPI(pid); }
        catch (Exception e) { L("ctor failed: " + e); return 2; }

        try
        {
            L("PlayerIndex=" + EliteAPI.GetPlayerIndex(TestInstance(api)));
        }
        catch (Exception e) { L("GetPlayerIndex ex: " + e.Message); }

        var pi = new EliteAPI.PlayerInfo();
        try
        {
            pi = api.Player.GetPlayerInfo();
            if (pi == null)
            {
                L("Player info is temporarily unreadable.");
                api.Dispose();
                return 2;
            }
            L(string.Format("Player: HPMax={0} MPMax={1} Job={2}/{3} Sub={4}/{5}",
                pi.HPMax, pi.MPMax, pi.MainJob, pi.MainJobLevel, pi.SubJob, pi.SubJobLevel));
            var sb = new StringBuilder();
            for (int i = 0; i < 32; i++) if (pi.Buffs[i] != 0 && pi.Buffs[i] != 255 && pi.Buffs[i] != -1) sb.Append(pi.Buffs[i]).Append(' ');
            L("Buffs: " + sb);
            var raw = new StringBuilder("raw:");
            for (int i = 0; i < 32; i++) raw.Append(' ').Append(pi.Buffs[i]);
            L(raw.ToString());
            var st = pi.Stats; var md = pi.StatsModifiers;
            L(string.Format("Stats: STR={0}{5:+0;-#} DEX={1}{6:+0;-#} VIT={2}{7:+0;-#} AGI={3}{8:+0;-#} INT={4}{9:+0;-#} ...",
                st.Strength, st.Dexterity, st.Vitality, st.Agility, st.Intelligence,
                md.Strength, md.Dexterity, md.Vitality, md.Agility, md.Intelligence));
            L(string.Format("       MND={0}{2:+0;-#} CHR={1}{3:+0;-#}  Atk={4} Def={5}  Title={6} Rank={7} Nation={8}",
                st.Mind, st.Charisma, md.Mind, md.Charisma, pi.Attack, pi.Defense, pi.Title, pi.Rank, pi.Nation));
            L(string.Format("LimitPoints={0} MeritPoints={1} LimitMode={2} Exp={3}/{4}",
                pi.LimitPoints, pi.MeritPoints, pi.LimitMode, pi.ExpCurrent, pi.ExpNeeded));
            var el = pi.Elements;
            L(string.Format("Elements: F={0} I={1} W={2} E={3} L={4} Wa={5} Li={6} D={7}",
                el.Fire, el.Ice, el.Wind, el.Earth, el.Lightning, el.Water, el.Light, el.Dark));
        }
        catch (Exception e) { L("GetPlayerInfo ex: " + e); }

        try
        {
            var pm = api.Party.GetPartyMembers();
            L("Party members: " + pm.Count);
            foreach (var m in pm)
            {
                if (m == null || string.IsNullOrEmpty(m.Name)) continue;
                L(string.Format("  [{0}] {1} HP={2}({3}%) MP={4}({5}%) TP={6} Job={7}/{8} Sub={9}/{10} Zone={11} Active={12} ID={13}",
                    m.MemberNumber, m.Name, m.CurrentHP, m.CurrentHPP, m.CurrentMP, m.CurrentMPP,
                    m.CurrentTP, m.MainJob, m.MainJobLvl, m.SubJob, m.SubJobLvl, m.Zone, m.Active, m.ID));
            }
        }
        catch (Exception e) { L("GetPartyMembers ex: " + e); }

        try
        {
            L("Zone=" + api.Player.ZoneId + " ServerId=" + api.Player.ServerId + " LoginStatus=" + api.Player.LoginStatus);
        }
        catch (Exception e) { L("zone ex: " + e); }

        // ---------- weather / vanatime / menu / alliance (newly implemented getters) ----------
        try
        {
            L("Weather=" + api.Weather.CurrentWeather + " LoginStatus=" + api.Player.LoginStatus);
        }
        catch (Exception e) { L("weather ex: " + e); }

        try
        {
            var vt = api.VanaTime;
            L(string.Format("VanaTime: raw={0} ts='{1}' {2:D2}:{3:D2}:{4:D2} day={5} month={6} year={7} weekday={8} moonPhase={9} moon%={10}",
                vt.RawTimestamp, vt.CurrentTimestamp, vt.CurrentHour, vt.CurrentMinute, vt.CurrentSecond,
                vt.CurrentDay, vt.CurrentMonth, vt.CurrentYear, vt.CurrentWeekDay, vt.CurrentMoonPhase, vt.CurrentMoonPercent));
        }
        catch (Exception e) { L("vanatime ex: " + e); }

        try
        {
            var ai = api.Party.GetAllianceInfo();
            L(string.Format("Alliance: ldr={0} p0={1} p1={2} p2={3} vis={4}/{5}/{6} cnt={7}/{8}/{9} invited={10}",
                ai.AllianceLeaderId, ai.Party0LeaderId, ai.Party1LeaderId, ai.Party2LeaderId,
                ai.Party0Visible, ai.Party1Visible, ai.Party2Visible,
                ai.Party0Count, ai.Party1Count, ai.Party2Count, ai.Invited));
        }
        catch (Exception e) { L("alliance ex: " + e); }

        try
        {
            L("Menu: open=" + api.Menu.IsMenuOpen + " idx=" + api.Menu.MenuIndex + "/" + api.Menu.MenuItemCount + " name='" + api.Menu.MenuName + "' help='" + api.Menu.HelpName + "' desc='" + api.Menu.HelpDescription + "'");
        }
        catch (Exception e) { L("menu ex: " + e); }

        try
        {
            L("CastBar: count=" + api.CastBar.Count.ToString("F3") + " max=" + api.CastBar.Max.ToString("F3") + " pct=" + api.CastBar.Percent.ToString("F3"));
        }
        catch (Exception e) { L("castbar ex: " + e); }

        try
        {
            L(string.Format("PlayerPetIndex={0} PetIndex={1} PetHPP={2}, PetTP={3}", api.Player.PetIndex, api.Player.Pet.PetIndex, api.Player.Pet.HealthPercent, api.Player.PetTP));
        }
        catch (Exception e) { L("pettp ex: " + e); }

        try
        {
            byte[] blu = api.Player.GetSetBlueMagicSpells();
            L("BlueMagic set: " + string.Join(",", blu));
            L("Status=" + api.Player.Status + " PlayerState=" + api.Player.PlayerState + " FishOnLine=" + api.Fish.HasFishOnLine + " FishFightTime=" + api.Fish.FightTime);
        }
        catch (Exception e) { L("blu ex: " + e); }

        try
        {
            if (setView.HasValue)
            {
                api.ThirdParty.SendString("/echo SmokeTest: setting ViewMode=" + setView.Value + " NOW");
                api.Player.ViewMode = setView.Value;
            }
            L("ViewMode=" + api.Player.ViewMode + (setView.HasValue ? " (set to " + setView.Value + ")" : ""));
        }
        catch (Exception e) { L("viewmode ex: " + e); }

        try
        {
            int idx = api.Entity.LocalPlayerIndex;
            L("LocalPlayerIndex=" + idx);
            IntPtr ep = TestInstance(api);
            int rawPtr = EliteAPI.GetEntityPointer(ep, idx);
            L("GetEntityPointer=" + rawPtr.ToString("X8"));
            var rawBuf = new byte[0x238];
            bool gotRaw = EliteAPI.GetEntityData(ep, idx, 0, rawBuf, rawBuf.Length);
            L("GetEntityData=" + gotRaw + (gotRaw ? " name=" + Encoding.ASCII.GetString(rawBuf, 0x7C, 16).TrimEnd('\0') + " x=" + BitConverter.ToSingle(rawBuf, 4).ToString("F1") : ""));
            var ent = api.Entity.GetEntity(idx);
            L(string.Format("Entity self: Name={0} X={1:F2} Y={2:F2} Z={3:F2} H={4:F2} Speed={5:F2} Status={6} HP%={7} Type={8} Race={9} SpawnFlags={10:X8}",
                ent.Name, ent.X, ent.Y, ent.Z, ent.H, ent.Speed, ent.Status, ent.HealthPercent, ent.Type, ent.Race, ent.SpawnFlags));
        }
        catch (Exception e) { L("entity ex: " + e); }

        try
        {
            var ti = api.Target.GetTargetInfo();
            L(string.Format("Target: idx={0} id={1} name={2} hp%={3} | sub idx={4} id={5} name={6} | hasSub={7} locked={8}",
                ti.TargetIndex, ti.TargetId, ti.TargetName, ti.TargetHealthPercent,
                ti.SubTargetIndex, ti.SubTargetId, ti.SubTargetName, ti.HasSubTarget, ti.LockedOn));
        }
        catch (Exception e) { L("target ex: " + e); }

        try
        {
            var ids = api.Recast.GetAbilityIds();
            L("Recast ability ids: " + string.Join(" ", ids));
            L("HasSpell(28 Cure)=" + api.Player.HasSpell(28) + " HasSpell(504?)=" + api.Player.HasSpell(504));
            L("HasAbility(16)=" + api.Player.HasAbility(16));
        }
        catch (Exception e) { L("recast/has ex: " + e); }

        try
        {
            L("Inv count bag0=" + api.Inventory.GetContainerCount(0) + "/" + api.Inventory.GetContainerMaxCount(0));
            var it = api.Inventory.GetContainerItem(0, 1);
            if (it != null) L(string.Format("bag0 slot1: id={0} idx={1} count={2} flag={3}", it.Id, it.Index, it.Count, it.Flag));
        }
        catch (Exception e) { L("inv ex: " + e); }

        try
        {
            var eq = new StringBuilder("Equipped:");
            for (int s = 0; s < 16; s++)
            {
                var ei = api.Inventory.GetEquippedItem(s);
                if (ei == null || ei.Id == 0 || ei.Id == 65535) continue;
                var res = api.Resources.GetItem(ei.Id);
                string nm = res != null && res.Name != null && res.Name.Length > 0 ? res.Name[0] : "?";
                eq.Append(string.Format(" {0}=#{1}({2})", ((EquipmentSlot)s).ToString(), ei.Id, nm));
            }
            L(eq.ToString());
        }
        catch (Exception e) { L("equip ex: " + e); }

        try
        {
            var sp = api.Resources.GetSpell(28);
            L("Resource spell 28: name='" + (sp.Name != null ? sp.Name[0] : null) + "' mpcost=" + sp.MPCost + " cast=" + sp.CastTime + " recast=" + sp.RecastDelay);
            var sp2 = api.Resources.GetSpell("Cure IV", 0);
            L("Resource spell 'Cure IV': index=" + sp2.Index + " id=" + sp2.ID);
            var ab = api.Resources.GetAbility(26);
            L("Resource ability 26: name='" + (ab.Name != null ? ab.Name[0] : null) + "' timerId=" + ab.TimerID);
            var abt = api.Resources.GetAbilityByTimerId(ab.TimerID);
            L("Resource ability by timerId " + ab.TimerID + ": name='" + (abt.Name != null ? abt.Name[0] : null) + "'");
            var item = api.Resources.GetItem(4096);
            L("Resource item 4096: name='" + (item.Name != null ? item.Name[0] : null) + "' stack=" + item.StackSize + " type=" + item.ItemType + " bmpLen=" + (item.Bitmap != null ? item.Bitmap.Length : -1));
            var item2 = api.Resources.GetItem("Fire Crystal", 0);
            L("Resource item 'Fire Crystal': id=" + item2.ItemID);
            var miss = api.Resources.GetSpell(9999);
            L("Resource spell 9999 (miss): name=" + (miss.Name == null ? "null" : "'" + miss.Name[0] + "'") + " mpcost=" + miss.MPCost);
        }
        catch (Exception e) { L("resource ex: " + e); }

        // ---------- keyboard / console (Windower MMF channels) ----------
        try
        {
            object eng = GcTarget(TestInstance(api));
            var it = eng.GetType();
            var kb = (IntPtr)it.GetField("KbView").GetValue(eng);
            var con = (IntPtr)it.GetField("ConsoleView").GetValue(eng);
            var txt = (IntPtr)it.GetField("TextView").GetValue(eng);
            L("MMF views: kb=" + kb.ToString("X8") + " console=" + con.ToString("X8") + " text=" + txt.ToString("X8"));

            int before = api.Chat.LineCount;
            bool queued = api.ThirdParty.TrySendString("/echo MANAGEDKBTEST", out string sendError);
            L("TrySendString queued=" + queued + (queued ? "" : "; error=" + sendError) + "; waiting 3s for chat feed...");
            System.Threading.Thread.Sleep(3000);
            int after = api.Chat.LineCount;
            L("ChatLineCount before=" + before + " after=" + after + (after > before ? " ECHO SEEN (keyboard works)" : " (no new lines - check in-game echo)"));
            // handshake state after the consumer had time to eat the record:
            // byte[+4]==1 means Windower consumed what we wrote.
            int pend = System.Runtime.InteropServices.Marshal.ReadInt32(kb, 0);
            int rdy = System.Runtime.InteropServices.Marshal.ReadByte(kb, 4);
            L("kb post-send: pending=" + pend + " ready=" + rdy + (rdy == 1 ? " (consumed by Windower)" : " (NOT consumed!)"));

            L("ConsoleIsNewCommand=" + api.ThirdParty.ConsoleIsNewCommand() +
              " ArgCount=" + api.ThirdParty.ConsoleGetArgCount() +
              " Arg0='" + api.ThirdParty.ConsoleGetArg(0) + "'");
        }
        catch (Exception e) { L("keyboard ex: " + e); }

        // ---------- follow testing ----------
        if (follow != null)
        {
            int followIdx = GetFollowEntityByName(follow);
            if (followIdx < 0) L("follow target not found: " + follow);
            else
            {
                var aft = api.AutoFollow;
                L("AutoFollow: IsAutoFollowing=" + aft.IsAutoFollowing + " TargetIndex=" + aft.TargetIndex + " TargetId=" + aft.TargetId +
                    " FollowIndex=" + aft.FollowIndex + " FollowId=" + aft.FollowId);
                float current_X = api.Player.X, current_Y = api.Player.Y, current_Z = api.Player.Z;
                float target_X, target_Y, target_Z;
                var ent = api.Entity.GetEntity(followIdx);
                if (ent != null)
                {
                    if (ent.Name == api.Player.Name) L("follow entity is self!");
                    else
                    {
                        var pent = api.Entity.GetEntity(api.Entity.LocalPlayerIndex);
                        L(string.Format("follow entity found at index {0}: name={1} x={2:F2} y={3:F2} z={4:F2}",
                            followIdx, ent.Name, ent.X, ent.Y, ent.Z));
                        target_X = ent.X; target_Y = ent.Y; target_Z = ent.Z;
                        uint tIdx = (uint)followIdx;
                        uint tId = ent.ServerID; // E+0x78 server id (E+0x74 TargetID is the own index, NOT the id)
                        L(string.Format("SetAutoFollowInfo(idx={0}, id={1}, fidx={0}, fid={1}) = {2}",
                            tIdx, tId, api.AutoFollow.SetAutoFollowInfo(tIdx, tId, tIdx, tId)));
                        api.AutoFollow.IsAutoFollowing = true;
                        L("AutoFollow after: IsAutoFollowing=" + aft.IsAutoFollowing + " TargetIndex=" + aft.TargetIndex +
                            " TargetId=" + aft.TargetId + " FollowIndex=" + aft.FollowIndex + " FollowId=" + aft.FollowId);

                    }
                    
                }
                else
                {
                    target_X = 0; target_Y = 0; target_Z = 0;
                    L("follow entity not found at index " + followIdx);
                }
            }
        }

        L("ChatLineCount=" + api.Chat.LineCount);
        L("done");
        return 0;
    }

    // helper to reach the raw instance ptr (ctor path already validated attach)
    static IntPtr TestInstance(EliteAPI api)
    {
        var f = typeof(EliteAPI).GetField("_instance", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return (IntPtr)f.GetValue(api);
    }

    static int GetFollowEntityByName(string name)
    {
        for (int i = 0; i < 2048; i++)
        {
            var ent = api.Entity.GetEntity(i);
            if (ent == null || string.IsNullOrEmpty(ent.Name)) continue;
            if (string.Equals(ent.Name, name, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    // unwrap the GCHandle to the engine Instance object
    static object GcTarget(IntPtr handle)
    {
        return System.Runtime.InteropServices.GCHandle.FromIntPtr(handle).Target;
    }
}

// Standalone live-memory buff-array locator. Independent of the API on purpose:
// it validates what the API reads against ground truth from the game client.
// Scans for a contiguous u16 buff-id sequence, and separately for the player
// struct (same anchors as the engine), then prints how the two relate.
static class BuffScan
{
    [DllImport("kernel32", SetLastError = true)]
    static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
    [DllImport("kernel32", SetLastError = true)]
    static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out int read);
    [DllImport("kernel32")]
    static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32", SetLastError = true)]
    static extern int VirtualQueryEx(IntPtr h, IntPtr addr, out MEMORY_BASIC_INFORMATION mbi, int size);

    [StructLayout(LayoutKind.Sequential)]
    struct MEMORY_BASIC_INFORMATION
    {
        public IntPtr BaseAddress, AllocationBase;
        public uint AllocationProtect;
        public IntPtr RegionSize;
        public uint State, Protect, Type;
    }

    static IntPtr hProc;
    static uint fxBase;

    static byte[] Read(uint addr, int size)
    {
        if (addr == 0 || size <= 0) return null;
        var b = new byte[size];
        int r;
        if (!ReadProcessMemory(hProc, (IntPtr)addr, b, size, out r) || r != size) return null;
        return b;
    }

    static uint Read32(uint addr)
    {
        byte[] b = Read(addr, 4);
        return b == null ? 0 : BitConverter.ToUInt32(b, 0);
    }

    static string U16List(byte[] b, int off, int count)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < count; i++)
        {
            if (off + i * 2 + 2 > b.Length) break;
            ushort v = BitConverter.ToUInt16(b, off + i * 2);
            sb.Append(' ').Append(v == 0x00FF ? "  ." : v.ToString().PadLeft(3));
        }
        return sb.ToString();
    }

    // walks all committed readable regions, invoking cb(buf, position, absoluteAddr)
    static void ForEachRegion(Func<byte[], int, uint, bool> cb)
    {
        var mbi = new MEMORY_BASIC_INFORMATION();
        int mbiSize = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
        byte[] buf = new byte[0x400000 + 0x100];
        long addr = 0x10000;
        while (addr < 0x7FFF0000)
        {
            if (VirtualQueryEx(hProc, new IntPtr(addr), out mbi, mbiSize) == 0) break;
            long rbase = mbi.BaseAddress.ToInt64();
            long rsize = mbi.RegionSize.ToInt64();
            if (rsize <= 0) break;
            bool ok = mbi.State == 0x1000 && (mbi.Protect & 0x101) == 0;
            if (ok && rsize < 0x10000000)
            {
                for (long off = 0; off < rsize; off += 0x400000)
                {
                    int want = (int)Math.Min(0x400000 + 0x100, rsize - off);
                    if (want < 0x100) continue;
                    int got;
                    if (!ReadProcessMemory(hProc, new IntPtr(rbase + off), buf, want, out got) || got < 0x100) continue;
                    for (int p = 0; p + 0x100 <= got; p += 2)
                        if (!cb(buf, p, (uint)(rbase + off + p))) return;
                }
            }
            addr = rbase + rsize;
            if (addr <= rbase) break;
        }
    }

    public static int Run(int pid, ushort[] ids)
    {
        hProc = OpenProcess(0x410, false, pid); // QUERY_INFORMATION | VM_READ
        if (hProc == IntPtr.Zero) { Console.WriteLine("OpenProcess failed"); return 2; }
        try
        {
            foreach (ProcessModule m in Process.GetProcessById(pid).Modules)
                if (m.ModuleName.Equals("FFXiMain.dll", StringComparison.OrdinalIgnoreCase))
                    fxBase = (uint)m.BaseAddress.ToInt64();
            Console.WriteLine("FFXiMain base = 0x{0:X}", fxBase);

            uint ownIdx = Read32(fxBase + 0x664C90 + 0x1C);
            Console.WriteLine("own index = {0} (0x{0:X})", ownIdx);

            // 1) player-struct candidates (engine anchors: idx@+4, mjob@+0x94, mlvl@+0x98, mhp@+0x60)
            var pbs = new List<uint>();
            ForEachRegion((buf, p, a) =>
            {
                if (BitConverter.ToUInt32(buf, p) != ownIdx) return true;
                if (p < 4) return true;
                byte mjob = buf[p + 0x94 - 4], mlvl = buf[p + 0x98 - 4];
                uint mhp = BitConverter.ToUInt32(buf, p + 0x60 - 4);
                if (mjob < 1 || mjob > 22 || mlvl < 1 || mlvl > 99 || mhp == 0 || mhp >= 100000) return true;
                pbs.Add(a - 4);
                return pbs.Count < 8;
            });
            Console.WriteLine("player-struct candidates: {0}", pbs.Count);
            foreach (uint pb in pbs)
            {
                byte[] w = Read(pb, 0xB0);
                Console.WriteLine("  pb=0x{0:X8} (fx+0x{1:X}) buffs@+0x1C:{2}", pb,
                    pb >= fxBase ? pb - fxBase : 0, w != null ? U16List(w, 0x1C, 32) : " <unreadable>");
            }

            // 2) buff-array candidates: contiguous u16 id sequence
            var hits = new List<uint>();
            ForEachRegion((buf, p, a) =>
            {
                if (BitConverter.ToUInt16(buf, p) != ids[0]) return true;
                if (ids.Length > 1 && BitConverter.ToUInt16(buf, p + 2) != ids[1]) return true;
                hits.Add(a);
                return hits.Count < 24;
            });
            Console.WriteLine("buff sequence [{0}] candidates: {1}", string.Join(",", ids), hits.Count);
            foreach (uint h in hits)
            {
                uint start = h >= 16 ? h - 16 : h;
                byte[] w = Read(start, 80);
                var delta = new StringBuilder();
                foreach (uint pb in pbs)
                {
                    long d = (long)h - (long)(pb + 0x1C);
                    if (Math.Abs(d) <= 0x100) delta.Append(string.Format(" vs pb 0x{0:X8}: {1:+0;-#}", pb, d));
                }
                Console.WriteLine("  @0x{0:X8} (fx+0x{1:X}){2}", h, h >= fxBase ? h - fxBase : 0, delta);
                if (w != null) Console.WriteLine("    ctx[-16..]:{0}", U16List(w, 0, 40));
            }
            return 0;
        }
        finally { CloseHandle(hProc); }
    }
}

// Standalone equipment-table locator. Ground truth for implementing
// InventoryTools.GetEquippedItem: Windower exposes 16 (slot, bag) pairs via
// get_items().equipment, so the client keeps an array somewhere near the bags.
// Strategy: find the given EQUIPPED item's bag-0 slot index from the known bag
// struct (LuaCore chain), then hunt for a 16-entry (slot, bag) table whose
// entry at the item's equipment-slot index matches, trying strides 2/4 and
// both byte orders. Validates all 16 entries (bag 0..17, slot 0..80, or empty).
static class EquipScan
{
    [DllImport("kernel32", SetLastError = true)]
    static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
    [DllImport("kernel32", SetLastError = true)]
    static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out int read);
    [DllImport("kernel32")]
    static extern bool CloseHandle(IntPtr h);

    const int BAG_STRIDE = 0xCA8, SLOT_STRIDE = 0x28, SLOT_COUNT = 81, BAG_COUNT = 18;

    static string SlotName(int i)
    {
        return ((EquipmentSlot)i).ToString();
    }

    static IntPtr hProc;

    static byte[] Read(uint addr, int size)
    {
        if (addr == 0 || size <= 0) return null;
        var b = new byte[size];
        int r;
        if (!ReadProcessMemory(hProc, (IntPtr)addr, b, size, out r) || r != size) return null;
        return b;
    }

    static uint Read32(uint addr)
    {
        byte[] b = Read(addr, 4);
        return b == null ? 0 : BitConverter.ToUInt32(b, 0);
    }

    static bool EntryValid(int slot, int bag)
    {
        return (slot == 0 && bag == 0) || (slot > 0 && slot < SLOT_COUNT && bag >= 0 && bag < BAG_COUNT);
    }

    // Decodes one 16-entry table at region offset off with the given geometry; null when invalid.
    static int[,] TryTable(byte[] region, int off, int stride, bool swapped)
    {
        if (off < 0 || off + 16 * stride > region.Length) return null;
        var t = new int[16, 2];
        for (int i = 0; i < 16; i++)
        {
            int a = off + i * stride, b = a + (stride == 2 ? 1 : 2);
            int first = stride == 2 ? region[a] : BitConverter.ToUInt16(region, a);
            int second = stride == 2 ? region[b] : BitConverter.ToUInt16(region, b);
            int slot = swapped ? second : first;
            int bag = swapped ? first : second;
            if (!EntryValid(slot, bag)) return null;
            t[i, 0] = slot; t[i, 1] = bag;
        }
        return t;
    }

    public static int Run(int pid, ushort itemId, int equipSlotIdx)
    {
        hProc = OpenProcess(0x410, false, pid); // QUERY_INFORMATION | VM_READ
        if (hProc == IntPtr.Zero) { Console.WriteLine("OpenProcess failed (run as admin)"); return 2; }
        try
        {
            uint luaBase = 0;
            foreach (ProcessModule m in Process.GetProcessById(pid).Modules)
                if (m.ModuleName.Equals("LuaCore.dll", StringComparison.OrdinalIgnoreCase))
                    luaBase = (uint)m.BaseAddress.ToInt64();
            if (luaBase == 0) { Console.WriteLine("LuaCore.dll not found — is Windower loaded?"); return 3; }
            Console.WriteLine("LuaCore base = 0x{0:X}", luaBase);

            uint ctx = Read32(luaBase + 0x1CB710);
            uint bagBase = Read32(ctx + 0x50);
            Console.WriteLine("ctx=0x{0:X8} bagBase=0x{1:X8}", ctx, bagBase);
            if (bagBase == 0) { Console.WriteLine("bagBase null — not logged in?"); return 4; }

            byte[] bags = Read(bagBase, 0x19560);
            if (bags == null) { Console.WriteLine("bags unreadable"); return 5; }

            // Sanity: per-bag nonzero slot counts, so we can tell whether the
            // bag struct itself is being read correctly at all.
            var counts = new StringBuilder("bag counts:");
            for (int b = 0; b < BAG_COUNT; b++)
            {
                int n = 0;
                for (int s = 0; s < SLOT_COUNT; s++)
                    if (bags[b * BAG_STRIDE + s * SLOT_STRIDE] != 0 || bags[b * BAG_STRIDE + s * SLOT_STRIDE + 1] != 0) n++;
                counts.Append(' ').Append(b).Append('=').Append(n);
            }
            Console.WriteLine(counts.ToString());

            // Sample the first occupied bag-0 slots (id/index/flag) as a layout sanity check.
            int shown = 0;
            for (int s = 0; s < SLOT_COUNT && shown < 8; s++)
            {
                int so = s * SLOT_STRIDE;
                if (bags[so] == 0 && bags[so + 1] == 0) continue;
                Console.WriteLine("  bag0 slot {0}: id={1} idx={2} flag=0x{3:X2}", s,
                    BitConverter.ToUInt16(bags, so), BitConverter.ToUInt16(bags, so + 2), bags[so + 0xC]);
                shown++;
            }

            // Candidate (bag, slot) pairs holding the item — search ALL bags, since
            // gear equipped from wardrobe does not sit in bag 0.
            var slots = new List<KeyValuePair<int, int>>(); // (slot, bag)
            for (int b = 0; b < BAG_COUNT; b++)
            {
                for (int s = 0; s < SLOT_COUNT; s++)
                {
                    int so = b * BAG_STRIDE + s * SLOT_STRIDE;
                    if (BitConverter.ToUInt16(bags, so) == itemId)
                    {
                        slots.Add(new KeyValuePair<int, int>(s, b));
                        Console.WriteLine("item {0} at bag {1} slot {2}: idx={3} flag=0x{4:X2} count={5}",
                            itemId, b, s, BitConverter.ToUInt16(bags, so + 2), bags[so + 0xC], BitConverter.ToUInt32(bags, so + 4));
                    }
                }
            }
            if (slots.Count == 0)
            {
                Console.WriteLine("item {0} not found in any bag", itemId);
                return 6;
            }

            // Everything flagged equipped (0x05) across all bags — Route A ground truth.
            var equippedIds = new HashSet<int>();
            Console.WriteLine("equipped (flag 0x05) entries:");
            for (int b = 0; b < BAG_COUNT; b++)
            {
                for (int s = 0; s < SLOT_COUNT; s++)
                {
                    int so = b * BAG_STRIDE + s * SLOT_STRIDE;
                    if (bags[so + 0xC] == 0x05)
                    {
                        Console.WriteLine("  bag {0} slot {1}: id={2}", b, s, BitConverter.ToUInt16(bags, so));
                        equippedIds.Add(BitConverter.ToUInt16(bags, so));
                    }
                }
            }

            // Search window around the bags for the 16-entry table. Read in 4 KB
            // chunks: the struct can abut an unmapped page, so one big read fails.
            var chunks = new List<KeyValuePair<uint, byte[]>>();
            for (long a = (long)bagBase - 0x4000; a < (long)bagBase + 0x1E000; a += 0x1000)
            {
                if (a < 0) continue;
                byte[] c = Read((uint)a, 0x1000);
                if (c != null) chunks.Add(new KeyValuePair<uint, byte[]>((uint)a, c));
            }
            Console.WriteLine("readable 4 KB chunks around bagBase: {0}", chunks.Count);

            int hits = 0;
            foreach (KeyValuePair<uint, byte[]> chunk in chunks)
            {
                byte[] region = chunk.Value;
                foreach (KeyValuePair<int, int> anchor in slots)
                {
                    foreach (int stride in new[] { 2, 4 })
                    {
                        foreach (bool swapped in new[] { false, true })
                        {
                            for (int off = 0; off + 16 * stride <= region.Length; off += 2)
                            {
                                int[,] t = TryTable(region, off, stride, swapped);
                                if (t == null) continue;
                                if (t[equipSlotIdx, 0] != anchor.Key || t[equipSlotIdx, 1] != anchor.Value) continue;

                                hits++;
                                uint abs = (uint)(chunk.Key + off);
                                Console.WriteLine("HIT table @0x{0:X8} (bagBase{1:+0x;-0x}) stride={2}{3} (equip slot {4}={5})",
                                    abs, (long)abs - bagBase, stride, swapped ? " swapped" : "", equipSlotIdx, SlotName(equipSlotIdx));
                                var sb = new StringBuilder();
                                for (int i = 0; i < 16; i++)
                                {
                                    int itemAt = t[i, 0] == 0 ? 0 : BitConverter.ToUInt16(bags, t[i, 1] * BAG_STRIDE + t[i, 0] * SLOT_STRIDE);
                                    sb.Append(string.Format(" {0}={1}/{2}#{3}", SlotName(i), t[i, 0], t[i, 1], itemAt));
                                }
                                Console.WriteLine("  entries:" + sb);
                            }
                        }
                    }
                }
            }

            if (hits > 0)
            {
                Console.WriteLine(hits + " candidate table(s)");
                return 0;
            }

            Console.WriteLine("no table near bagBase — hunting the whole process...");
            int rc = FullHunt(bagBase, bags, slots, equipSlotIdx);
            if (rc == 0)
            {
                return 0;
            }

            Console.WriteLine("pair hunt failed — trying id-table encodings...");
            return IdTableHunt(ctx, bags, equippedIds, itemId, equipSlotIdx);
        }
        finally { CloseHandle(hProc); }
    }

        // Process-wide hunt: the anchor pair is the user's equipped item at a known
        // equipment-slot index; a real table aligns so that entry[anchorIdx] equals it.
        // Candidates are scored by how many of the 16 entries are known equipped pairs.
        static int FullHunt(uint bagBase, byte[] bags, List<KeyValuePair<int, int>> anchors, int anchorIdx)
        {
            var known = new HashSet<int>();
            foreach (KeyValuePair<int, int> p in anchors) known.Add((p.Key << 8) | p.Value);

            int anchorSlot = anchors[0].Key, anchorBag = anchors[0].Value;
            var patterns = new[]
            {
                new[] { (byte)anchorSlot, (byte)anchorBag },                 // stride 2, (slot,bag)
                new[] { (byte)anchorBag, (byte)anchorSlot },                 // stride 2, swapped
                new[] { (byte)anchorSlot, (byte)0, (byte)anchorBag, (byte)0 }, // stride 4, (slot,bag)
                new[] { (byte)anchorBag, (byte)0, (byte)anchorSlot, (byte)0 }, // stride 4, swapped
            };

            int hits = 0;
            var seen = new HashSet<uint>();
            ForEachCommittedRegion((buf, p, a) =>
            {
                for (int pi = 0; pi < patterns.Length; pi++)
                {
                    byte[] pat = patterns[pi];
                    bool m = true;
                    for (int k = 0; k < pat.Length; k++)
                        if (buf[p + k] != pat[k]) { m = false; break; }
                    if (!m) continue;

                    int stride = pi < 2 ? 2 : 4;
                    bool swapped = (pi & 1) == 1;
                    long tableStart = (long)a - (long)anchorIdx * stride;
                    if (tableStart <= 0 || seen.Contains((uint)tableStart)) continue;
                    seen.Add((uint)tableStart);

                    byte[] raw = Read((uint)tableStart, 16 * stride);
                    if (raw == null) continue;
                    int[,] t = TryTable(raw, 0, stride, swapped);
                    if (t == null) continue;
                    if (t[anchorIdx, 0] != anchorSlot || t[anchorIdx, 1] != anchorBag) continue;

                    int score = 0;
                    for (int i = 0; i < 16; i++)
                        if (known.Contains((t[i, 0] << 8) | t[i, 1])) score++;
                    if (score < 5) continue;

                    hits++;
                    Console.WriteLine("HIT table @0x{0:X8} (bagBase{1:+0x;-0x}) stride={2}{3} score={4}/16",
                        (uint)tableStart, (long)tableStart - bagBase, stride, swapped ? " swapped" : "", score);
                    var sb = new StringBuilder();
                    for (int i = 0; i < 16; i++)
                    {
                        int itemAt = t[i, 0] == 0 ? 0 : BitConverter.ToUInt16(bags, t[i, 1] * BAG_STRIDE + t[i, 0] * SLOT_STRIDE);
                        sb.Append(string.Format(" {0}={1}/{2}#{3}", SlotName(i), t[i, 0], t[i, 1], itemAt));
                    }
                    Console.WriteLine("  entries:" + sb);
                }
                return true;
            });

            Console.WriteLine(hits == 0 ? "full hunt: no table found" : "full hunt: " + hits + " table(s)");
            return hits == 0 ? 8 : 0;
        }

        // Second encoding family: the table may store item IDS directly (32 bytes of
        // u16, or fixed-size records with the id at offset 0). Anchor: entry[anchorIdx]
        // == anchorId; every other entry must be empty (0/0xFFFF) or a known equipped id.
        static int IdTableHunt(uint ctx, byte[] bags, HashSet<int> equippedIds, int anchorId, int anchorIdx)
        {
            int[] strides = { 2, 4, 8, 0xC, 0x10, 0x18, 0x28, 0x30 };
            int hits = 0;
            var seen = new HashSet<uint>();

            ForEachCommittedRegion((buf, p, a) =>
            {
                if (BitConverter.ToUInt16(buf, p) != anchorId) return true;

                foreach (int stride in strides)
                {
                    long tableStart = (long)a - (long)anchorIdx * stride;
                    if (tableStart <= 0) continue;
                    uint key = (uint)tableStart ^ (uint)(stride << 24);
                    if (seen.Contains(key)) continue;
                    seen.Add(key);

                    byte[] raw = Read((uint)tableStart, 16 * stride);
                    if (raw == null) continue;

                    int score = 0;
                    bool valid = true;
                    var ids = new int[16];
                    var distinct = new HashSet<int>();
                    for (int i = 0; i < 16; i++)
                    {
                        int id = BitConverter.ToUInt16(raw, i * stride);
                        ids[i] = id;
                        if (id == 0 || id == 0xFFFF) continue;
                        if (!equippedIds.Contains(id)) { valid = false; break; }
                        score++;
                        distinct.Add(id);
                    }

                    // ≥2 distinct ids: a repeated single id is a cache, not the table.
                    if (!valid || score < 8 || distinct.Count < 2 || ids[anchorIdx] != anchorId) continue;

                    hits++;
                    Console.WriteLine("HIT id-table @0x{0:X8} stride=0x{1:X} score={2}/16", (uint)tableStart, stride, score);
                    var sb = new StringBuilder();
                    for (int i = 0; i < 16; i++)
                    {
                        sb.Append(string.Format(" {0}=#{1}", SlotName(i), ids[i]));
                    }
                    Console.WriteLine("  entries:" + sb);

                    AnalyzeTable(ctx, (uint)tableStart, stride, raw);
                    return hits >= 1 ? false : true; // deep-dive the first good table, then stop
                }
                return true;
            });

            Console.WriteLine(hits == 0 ? "id hunt: no table found" : "id hunt: " + hits + " table(s)");
            return hits == 0 ? 8 : 0;
        }

        // Deep-dive on a confirmed table: full per-entry decode, who points at it from
        // the LuaCore ctx struct, and a process-wide scan for referring pointers.
        static void AnalyzeTable(uint ctx, uint table, int stride, byte[] raw)
        {
            Console.WriteLine("  --- full entry decode (stride 0x{0:X}) ---", stride);
            for (int i = 0; i < 16; i++)
            {
                var w = new StringBuilder();
                for (int k = 0; k + 2 <= stride; k += 2)
                {
                    w.Append(' ').Append(BitConverter.ToUInt16(raw, i * stride + k).ToString("X4"));
                }
                Console.WriteLine("  {0,-6}:{1}", SlotName(i), w);
            }

            uint lo = table - 0x200, hi = table + 0x200;
            byte[] ctxb = Read(ctx, 0x400);
            if (ctxb != null)
            {
                for (int o = 0; o + 4 <= ctxb.Length; o += 4)
                {
                    uint v = BitConverter.ToUInt32(ctxb, o);
                    if (v >= lo && v <= hi)
                    {
                        Console.WriteLine("  ctx+0x{0:X3} = 0x{1:X8} -> table{2:+0x;-0x}", o, v, (long)v - table);
                    }
                }
            }
            else
            {
                Console.WriteLine("  ctx unreadable");
            }

            Console.WriteLine("  scanning for pointers to table window (this takes a bit)...");
            int refs = 0;
            ForEachCommittedRegion((buf, p, a) =>
            {
                if (p % 4 != 0) return true;
                uint v = BitConverter.ToUInt32(buf, p);
                if (v < lo || v > hi) return true;
                Console.WriteLine("  referer @0x{0:X8} = 0x{1:X8} -> table{2:+0x;-0x}", a, v, (long)v - table);
                return ++refs < 32;
            });
            Console.WriteLine("  referrers: {0}", refs);
        }

        [DllImport("kernel32", SetLastError = true)]
        static extern int VirtualQueryEx(IntPtr h, IntPtr addr, out MEMORY_BASIC_INFORMATION mbi, int size);

        [StructLayout(LayoutKind.Sequential)]
        struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress, AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State, Protect, Type;
        }

        // Walks all committed readable regions, invoking cb(buf, position, absoluteAddr).
        // Positions step by 2; buffers carry 0x100 bytes of overlap context.
        static void ForEachCommittedRegion(Func<byte[], int, uint, bool> cb)
        {
            var mbi = new MEMORY_BASIC_INFORMATION();
            int mbiSize = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
            byte[] buf = new byte[0x100000 + 0x100];
            long addr = 0x10000;
            while (addr < 0x7FFF0000)
            {
                if (VirtualQueryEx(hProc, new IntPtr(addr), out mbi, mbiSize) == 0) break;
                long rbase = mbi.BaseAddress.ToInt64();
                long rsize = mbi.RegionSize.ToInt64();
                if (rsize <= 0) break;
                bool ok = mbi.State == 0x1000 && (mbi.Protect & 0x101) == 0;
                if (ok && rsize < 0x10000000)
                {
                    for (long off = 0; off < rsize; off += 0x100000)
                    {
                        int want = (int)Math.Min(0x100000 + 0x100, rsize - off);
                        if (want < 0x100) continue;
                        int got;
                        if (!ReadProcessMemory(hProc, new IntPtr(rbase + off), buf, want, out got) || got < 0x100) continue;
                        for (int p = 0; p + 0x100 <= got; p += 2)
                            if (!cb(buf, p, (uint)(rbase + off + p))) return;
                    }
                }
                addr = rbase + rsize;
                if (addr <= rbase) break;
            }
        }
    }

// maskdump: dumps the LuaCore known-spell / known-ability bitmasks and the recast
// tables so they can be compared against ground truth (in-game menus or
// windower.ffxi.get_spells() / get_abilities()). Diagnosing: Cure III reported
// known on BRD/NIN, and Nightingale/Troubadour reported NOT learned on BRD99.
static class MaskDump
{
    [DllImport("kernel32", SetLastError = true)]
    static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
    [DllImport("kernel32", SetLastError = true)]
    static extern bool ReadProcessMemory(IntPtr h, IntPtr addr, byte[] buf, int size, out int read);
    [DllImport("kernel32")]
    static extern bool CloseHandle(IntPtr h);

    static IntPtr hProc;

    static byte[] Read(uint addr, int size)
    {
        if (addr == 0 || size <= 0) return null;
        var b = new byte[size];
        int r;
        if (!ReadProcessMemory(hProc, (IntPtr)addr, b, size, out r) || r != size) return null;
        return b;
    }

    static uint Read32(uint addr)
    {
        byte[] b = Read(addr, 4);
        return b == null ? 0 : BitConverter.ToUInt32(b, 0);
    }

    static string SetBits(byte[] mask)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < mask.Length * 8; i++)
            if ((mask[i >> 3] & (1 << (i & 7))) != 0) sb.Append(' ').Append(i);
        return sb.ToString();
    }

    // Same bit order as DataSources.BitTest: dword (id>>5), bit (id&31) — identical
    // to the byte order above, but print both orders for the interesting ids so a
    // bit-order mismatch is visible at a glance.
    static string Probe(byte[] mask, string label, params int[] ids)
    {
        var sb = new StringBuilder(label + ":");
        foreach (int id in ids)
        {
            bool byteOrder = id < mask.Length * 8 && (mask[id >> 3] & (1 << (id & 7))) != 0;
            sb.Append(' ').Append(id).Append(byteOrder ? "=1" : "=0");
        }
        return sb.ToString();
    }

    public static int Run(int pid)
    {
        hProc = OpenProcess(0x410, false, pid);
        if (hProc == IntPtr.Zero) { Console.WriteLine("OpenProcess failed (run as admin)"); return 2; }
        try
        {
            uint luaBase = 0;
            foreach (ProcessModule m in Process.GetProcessById(pid).Modules)
                if (m.ModuleName.Equals("LuaCore.dll", StringComparison.OrdinalIgnoreCase))
                    luaBase = (uint)m.BaseAddress.ToInt64();
            if (luaBase == 0) { Console.WriteLine("LuaCore.dll not found — is Windower loaded?"); return 3; }

            uint ctx = Read32(luaBase + 0x1CB710);
            uint obj = Read32(ctx + 4);
            Console.WriteLine("ctx=0x{0:X8} obj=0x{1:X8}", ctx, obj);
            if (obj == 0) { Console.WriteLine("obj null — not logged in?"); return 4; }

            byte[] spells = Read(obj + 0x3335C, 0x80);
            byte[] abilities = Read(obj + 0x3377C, 0x100); // weapon skills 0+, job abilities 512+, pet commands 1024+, traits 1536+
            Console.WriteLine("spell mask {0} bytes, ability mask {1} bytes",
                spells == null ? -1 : spells.Length, abilities == null ? -1 : abilities.Length);

            if (spells != null)
            {
                Console.WriteLine("known SPELL ids:" + SetBits(spells));
                // Cure=1, Cure II=2, Cure III=3, Cure IV=4, Cure V=5, Cure VI=6,
                // Army's Paeon=378, Valor Minuet V=398
                Console.WriteLine(Probe(spells, "spell probes", 1, 2, 3, 4, 5, 6, 378, 398));
            }
            if (abilities != null)
            {
                Console.WriteLine("known native command ids:" + SetBits(abilities));
                // Job abilities, number + 512: Soul Voice=25, Nightingale=163, Troubadour=164,
                // Pianissimo=229, Marcato=284, Clarion Call=332
                Console.WriteLine(Probe(abilities, "ability probes", 537, 675, 676, 741, 796, 844));
            }

            uint times = Read32(ctx + 0x230);
            uint idsArr = Read32(ctx + 0x234);
            Console.WriteLine("recast: times=0x{0:X8} ids=0x{1:X8}", times, idsArr);
            for (int i = 0; i < 32; i++)
            {
                byte[] tb = Read(times + (uint)(i * 4), 4);
                byte[] ib = Read(idsArr + (uint)(i * 8), 4);
                if (tb == null || ib == null) break;
                uint t = BitConverter.ToUInt32(tb, 0);
                uint id = BitConverter.ToUInt32(ib, 0);
                if (t != 0 || id != 0)
                    Console.WriteLine("  recast[{0}]: id={1} (byte0={2}) time={3}", i, id, ib[0], t);
            }
            return 0;
        }
        finally { CloseHandle(hProc); }
    }
}
