// Smoke test for the managed FFXI.Memory rewrite.
// Usage: SmokeTest.exe <pid>   (needs admin; writes SmokeTest.log next to the exe)
using System;
using System.IO;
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

    static int Main(string[] args)
    {
        try { log = new StreamWriter(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SmokeTest.log"), false); } catch { }
        if (args.Length < 1) { L("usage: SmokeTest <pid>"); return 1; }
        int pid = int.Parse(args[0]);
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
            api.ThirdParty.SendString("/echo MANAGEDKBTEST");
            L("SendString queued; waiting 3s for chat feed...");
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
