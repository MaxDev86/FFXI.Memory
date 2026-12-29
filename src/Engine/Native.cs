// Native: managed replacement entry points for the former P/Invoke surface of
// FFXI.Memory. Each method keeps the exact signature of the original
// [DllImport("EliteAPI.dll")] extern.
//
// Data comes from live game-memory readers (DataSources.cs) wherever a
// current-client source is known (see docs/maps.md). Getters whose native
// source chains could not be located on the current client return the same
// safe defaults the v8 patch stack produced (documented per method).
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace FFXI.Memory.Engine
{
    internal static class Native
    {
        // ---------- instance management ----------

        private static Instance Get(IntPtr apiObject)
        {
            if (apiObject == IntPtr.Zero) return null;
            try { return GCHandle.FromIntPtr(apiObject).Target as Instance; }
            catch { return null; }
        }

        public static IntPtr CreateInstance(int processId)
        {
            GameMemory mem = GameMemory.Attach(processId);
            if (mem == null)
            {
                int err = GameMemory.LastAttachError;
                string message = err == 5
                    ? "Failed to attach to process " + processId + ": access denied (Win32 error 5). " +
                      "The game process is elevated — run this application as administrator."
                    : err == -1
                        ? "Failed to attach to process " + processId + ": FFXiMain.dll not found " +
                          "(not an FFXI client process?)."
                        : "Failed to attach to process " + processId + ": Win32 error " + err + ".";
                throw new InvalidOperationException(message);
            }
            return GCHandle.ToIntPtr(GCHandle.Alloc(new Instance(mem)));
        }

        public static bool Reinitialize(IntPtr apiObject, int processId)
        {
            if (apiObject == IntPtr.Zero) return false;
            GameMemory mem = GameMemory.Attach(processId);
            if (mem == null) return false;
            try
            {
                var h = GCHandle.FromIntPtr(apiObject);
                var old = h.Target as Instance;
                if (old != null) old.Dispose();
                h.Target = new Instance(mem);
                return true;
            }
            catch { return false; }
        }

        public static void DeleteInstance(IntPtr apiObject)
        {
            if (apiObject == IntPtr.Zero) return;
            try
            {
                var h = GCHandle.FromIntPtr(apiObject);
                var inst = h.Target as Instance;
                if (inst != null) inst.Dispose();
                h.Free();
            }
            catch { }
        }

        // ---------- auction house (inert by design - listings live in a packed TRANS blob; no consumer; use Menu API for AH navigation) ----------

        public static int GetAHItemCountLoaded(IntPtr apiObject) { return 0; }
        public static int GetAHItemCount(IntPtr apiObject) { return 0; }
        public static bool IsAHDoneLoadingItems(IntPtr apiObject) { return true; }
        public static bool GetAHItemIds(IntPtr apiObject, byte[] lpBuffer) { return false; }

        // ---------- auto follow (live-verified on current client; see docs/maps.md) ----------
        // v8 layout recovered from native disasm; current-client structs located by
        // toggling /follow in game: state struct at gb+0x489108 (flag byte +0x29,
        // targetIndex +0x04, targetId +0x08, followIndex +0x20, followId +0x24) and
        // destination coords struct at gb+0x48712C (X/Y/Z floats at +0x0C/10/14).

        private static byte[] FollowState(IntPtr apiObject)
        {
            Instance inst = Get(apiObject);
            return inst == null ? null : DataSources.ReadFollowState(inst);
        }

        public static bool IsAutoFollowing(IntPtr apiObject)
        {
            byte[] s = FollowState(apiObject);
            return s != null && s[0x29] != 0;
        }

        public static uint GetAutoFollowTargetIndex(IntPtr apiObject)
        {
            byte[] s = FollowState(apiObject);
            return s == null ? 0 : BitConverter.ToUInt32(s, 0x04);
        }

        public static uint GetAutoFollowTargetId(IntPtr apiObject)
        {
            byte[] s = FollowState(apiObject);
            return s == null ? 0 : BitConverter.ToUInt32(s, 0x08);
        }

        public static uint GetAutoFollowFollowIndex(IntPtr apiObject)
        {
            byte[] s = FollowState(apiObject);
            return s == null ? 0 : BitConverter.ToUInt32(s, 0x20);
        }

        public static uint GetAutoFollowFollowId(IntPtr apiObject)
        {
            byte[] s = FollowState(apiObject);
            return s == null ? 0 : BitConverter.ToUInt32(s, 0x24);
        }

        public static bool SetAutoFollowInfo(IntPtr apiObject, uint tIndex, uint tId, uint fIndex, uint fId)
        {
            Instance inst = Get(apiObject);
            if (inst == null) return false;
            uint a = DataSources.FollowStateAddr(inst);
            bool ok = inst.Mem.Write32(a + 0x04, tIndex);
            ok &= inst.Mem.Write32(a + 0x08, tId);
            ok &= inst.Mem.Write32(a + 0x20, fIndex);
            ok &= inst.Mem.Write32(a + 0x24, fId);
            return ok;
        }

        public static bool SetAutoFollowCoords(IntPtr apiObject, float fX, float fY, float fZ)
        {
            Instance inst = Get(apiObject);
            if (inst == null) return false;
            uint a = DataSources.FollowDestAddr(inst);
            bool ok = inst.Mem.Write(a + 0x0C, BitConverter.GetBytes(fX));
            ok &= inst.Mem.Write(a + 0x10, BitConverter.GetBytes(fY));
            ok &= inst.Mem.Write(a + 0x14, BitConverter.GetBytes(fZ));
            return ok;
        }

        public static bool SetAutoFollow(IntPtr apiObject, bool follow)
        {
            Instance inst = Get(apiObject);
            if (inst == null) return false;
            return inst.Mem.Write(DataSources.FollowStateAddr(inst) + 0x29, new byte[] { follow ? (byte)1 : (byte)0 });
        }

        // ---------- cast bar ----------
        // The cast bar is the "gauge" UI element. Static slot Fx+0x579334 points at its
        // element record; +0x1C = fill ratio float. Live-verified semantics (Stoneskin
        // polls; BRD songs with fast-cast gear and NiTro via SmokeTest castbar mode):
        // reads exactly 1.0 when idle; ramps ~0 -> 1 at the BASE cast time while
        // casting, so a fast-cast-adjusted cast completes mid-ramp and the value then
        // FREEZES (e.g. 0.25) until the next cast starts (reset to ~0) or a slow idle
        // timer returns it to 1.0. Detection: dip < 1 = cast started; frozen mid-ramp
        // = cast completed (fast cast); snap back to 1.0 mid-ramp = interrupted.

        private static float ReadCastBarRatio(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 1f;
            uint elem = inst.Mem.Read32(inst.Mem.FxBase + 0x579334);
            if (elem == 0) return 1f;
            byte[] b = inst.Mem.Read(elem + 0x1C, 4);
            if (b == null) return 1f;
            float v = BitConverter.ToSingle(b, 0);
            if (v < 0f || v > 1f || float.IsNaN(v)) return 1f;
            return v;
        }

        public static float GetCastBarMax(IntPtr apiObject) { return 1f; }
        public static float GetCastBarCount(IntPtr apiObject) { return ReadCastBarRatio(apiObject); }
        public static float GetCastBarPercent(IntPtr apiObject) { return ReadCastBarRatio(apiObject); }

        // ---------- chat (built-in UDP feed, replaces EliteFeed.exe) ----------

        public static int GetChatLineCount(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null ? Chat.GetChatLineCount(inst) : 0;
        }

        public static bool GetChatLineRaw(IntPtr apiObject, int index, byte[] buffer, int size)
        {
            var inst = Get(apiObject);
            return inst != null && Chat.GetChatLineRaw(inst, index, buffer, size);
        }

        // ---------- craft menu ("tskill1" window; layout from client code, see docs/maps.md) ----------

        private static uint CraftWindow(Instance inst)
        {
            return inst != null ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.CraftWindow) : 0;
        }

        private static bool ValidSlot(int index)
        {
            return index >= 0 && index < ClientUi.ITEM_SLOTS;
        }

        public static bool IsCraftMenuOpen(IntPtr apiObject)
        {
            return CraftWindow(Get(apiObject)) != 0;
        }

        public static ushort GetCraftItemId(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ValidSlot(index) ? ClientUi.ReadU16(inst, CraftWindow(inst), ClientUi.CRAFT_IDS + (uint)index * 2) : (ushort)0;
        }

        public static byte GetCraftItemIndex(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ValidSlot(index) ? ClientUi.ReadU8(inst, CraftWindow(inst), ClientUi.CRAFT_INDEXES + (uint)index) : (byte)0;
        }

        public static byte GetCraftItemCount(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ValidSlot(index) ? ClientUi.ReadU8(inst, CraftWindow(inst), ClientUi.CRAFT_COUNTS + (uint)index) : (byte)0;
        }

        public static bool SetCraftItem(IntPtr apiObject, int index, ushort itemId, byte itemIndex, byte itemCount)
        {
            var inst = Get(apiObject);
            if (!ValidSlot(index) || !ClientUi.ValidItem(itemId, itemIndex, itemCount)) return false;
            uint window = CraftWindow(inst);
            return window != 0
                && inst.Mem.Write(window + ClientUi.CRAFT_IDS + (uint)index * 2, BitConverter.GetBytes(itemId))
                && inst.Mem.Write(window + ClientUi.CRAFT_INDEXES + (uint)index, new[] { itemIndex })
                && inst.Mem.Write(window + ClientUi.CRAFT_COUNTS + (uint)index, new[] { itemCount });
        }

        public static bool IsCrafting(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null && ClientUi.IsCrafting(inst);
        }

        // ---------- event dialog ("query" window; layout from client code, see docs/maps.md) ----------

        private static uint DialogWindow(Instance inst)
        {
            return inst != null ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.DialogWindow) : 0;
        }

        // The original library returned the dword at +0x34. In the client that is no id: the low word
        // is the width of the widest line in pixels and the high word the length of the question. It is
        // the same every time the same dialog opens, so it still works for comparing dialogs.
        public static int GetDialogId(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return (int)ClientUi.ReadU32(inst, DialogWindow(inst), ClientUi.DIALOG_ID);
        }

        public static int GetDialogOptionCount(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return (int)ClientUi.ReadU32(inst, DialogWindow(inst), ClientUi.DIALOG_OPTION_COUNT);
        }

        public static ushort GetDialogIndex(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU16(inst, DialogWindow(inst), ClientUi.DIALOG_INDEX);
        }

        // Not in the original library. Positions in the raw text of the options on screen, or null.
        internal static int[] GetVisibleDialogOptions(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return ClientUi.VisibleOptions(inst, DialogWindow(inst));
        }

        // The text buffer keeps the last dialog after it closes, hence the window check.
        public static bool GetDialogString(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            if (lpBuffer == null || lpBuffer.Length == 0 || size <= 0 || DialogWindow(inst) == 0 || inst.Mem.Anchors.DialogText == 0) return false;
            byte[] text = inst.Mem.Read(inst.Mem.Anchors.DialogText, ClientUi.DIALOG_TEXT_SIZE);
            int length = text != null ? Array.IndexOf(text, (byte)0) : -1;
            if (length <= 0) return false;
            length = Math.Min(length, Math.Min(size, lpBuffer.Length) - 1);
            Array.Copy(text, lpBuffer, length);
            lpBuffer[length] = 0;
            return true;
        }

        // ---------- entity ----------

        public static int GetPlayerIndex(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null ? (int)inst.OwnIndex : 0;
        }

        public static bool GetEntity(IntPtr apiObject, int index, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null) return false;
            byte[] ent = DataSources.ReadEntity(inst, index);
            if (ent == null) return false;
            uint ownerId = DataSources.ResolveLocalPetOwnerId(inst, index, ent);
            byte[] o = DataSources.BuildEntityOut(ent, ownerId);
            Array.Copy(o, lpBuffer, Math.Min(o.Length, lpBuffer.Length));
            return true;
        }

        public static int GetEntityPointer(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return inst != null ? (int)DataSources.EntityPtr(inst, index) : 0;
        }

        public static bool GetEntityData(IntPtr apiObject, int index, int offset, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null || offset < 0 || size <= 0) return false;
            uint e = DataSources.EntityPtr(inst, index);
            if (e == 0) return false;
            byte[] b = inst.Mem.Read(e + (uint)offset, size);
            if (b == null) return false;
            Array.Copy(b, lpBuffer, Math.Min(b.Length, lpBuffer.Length));
            return true;
        }

        public static bool SetEntityData(IntPtr apiObject, int index, int offset, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null || offset < 0 || size <= 0 || size > lpBuffer.Length) return false;
            uint e = DataSources.EntityPtr(inst, index);
            if (e == 0) return false;
            var b = new byte[size];
            Array.Copy(lpBuffer, b, size);
            return inst.Mem.Write(e + (uint)offset, b);
        }

        public static bool SetSpeed(IntPtr apiObject, int index, float speed)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityFloat(inst, index, 0x15C, speed);
        }

        public static bool SetStatus(IntPtr apiObject, int index, uint status)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x16C, status);
        }

        public static bool SetRace(IntPtr apiObject, int index, byte raceId)
        {
            return false; // TODO: race source offset unknown (computed field, see docs/maps.md)
        }

        public static bool SetFace(IntPtr apiObject, int index, ushort faceId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0xFC, faceId);
        }

        public static bool SetHead(IntPtr apiObject, int index, ushort headId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0xFE, headId);
        }

        public static bool SetBody(IntPtr apiObject, int index, ushort bodyId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x100, bodyId);
        }

        public static bool SetHands(IntPtr apiObject, int index, ushort handsId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x102, handsId);
        }

        public static bool SetLegs(IntPtr apiObject, int index, ushort legsId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x104, legsId);
        }

        public static bool SetFeet(IntPtr apiObject, int index, ushort feetId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x106, feetId);
        }

        public static bool SetMain(IntPtr apiObject, int index, ushort mainId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x108, mainId);
        }

        public static bool SetSub(IntPtr apiObject, int index, ushort subId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x10A, subId);
        }

        public static bool SetRanged(IntPtr apiObject, int index, ushort rangedId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x10C, rangedId);
        }

        public static bool SetModelSize(IntPtr apiObject, int index, float size)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityFloat(inst, index, 0x204, size);
        }

        public static bool SetCostumeId(IntPtr apiObject, int index, ushort costumeId)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x166, costumeId);
        }

        public static bool SetRenderFlag00(IntPtr apiObject, int index, uint flag)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x120, flag);
        }

        public static bool SetRenderFlag01(IntPtr apiObject, int index, uint flag)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x124, flag);
        }

        public static bool SetRenderFlag02(IntPtr apiObject, int index, uint flag)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x128, flag);
        }

        public static bool SetRenderFlag03(IntPtr apiObject, int index, uint flag)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x12C, flag);
        }

        public static bool SetRenderFlag04(IntPtr apiObject, int index, uint flag)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU32(inst, index, 0x130, flag);
        }

        public static bool SetActionTimer1(IntPtr apiObject, int index, ushort timer)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x11C, timer);
        }

        public static bool SetActionTimer2(IntPtr apiObject, int index, ushort timer)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x11E, timer);
        }

        public static bool SetFishingTimer(IntPtr apiObject, int index, ushort timer)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WriteEntityU16(inst, index, 0x1DC, timer);
        }

        public static bool SetXPosition(IntPtr apiObject, int index, float pos)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WritePositionFloat(inst, index, DataSources.WRAPPER_X, pos);
        }

        public static bool SetYPosition(IntPtr apiObject, int index, float pos)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WritePositionFloat(inst, index, DataSources.WRAPPER_Y, pos);
        }

        public static bool SetZPosition(IntPtr apiObject, int index, float pos)
        {
            var inst = Get(apiObject);
            return inst != null && DataSources.WritePositionFloat(inst, index, DataSources.WRAPPER_Z, pos);
        }

        public static bool SetHPosition(IntPtr apiObject, int index, float pos)
        {
            var inst = Get(apiObject);
            // The client keeps headings within -pi..pi.
            float heading = (float)Math.IEEERemainder(pos, 2 * Math.PI);
            return inst != null && DataSources.WritePositionFloat(inst, index, DataSources.WRAPPER_H, heading);
        }

        // ---------- fish ----------
        // HasFishOnLine is derived from the player entity status (E+0x16C), live-verified
        // 2026-11-13 via FishWatch during real catches: 57 = fish on the hook (the whole
        // fight happens in this state for small fish), 51/52/53 = rod held left/center/right.
        //
        // The other members read the fish record, which exists only while a fight runs: the handler of
        // packet 0x0115 allocates it and the client frees it when the fight ends. Layout from client
        // code, reads live-verified; see docs/maps.md ("Fish record").
        //
        // FightFish: NOT IMPLEMENTED. The original wrote 2 into a second structure whose current
        // counterpart is not proven (candidate: the fight state at Fx+0x489078).

        private static uint ReadOwnEntityStatus(Instance inst)
        {
            byte[] b = inst.Mem.Read(inst.Mem.FxBase + Instance.PARTY_BLOCK + 0x1C, 4);
            if (b == null) return 0;
            uint ownIdx = BitConverter.ToUInt32(b, 0);
            if (ownIdx == 0 || ownIdx >= 4096) return 0;
            uint e = DataSources.EntityPtr(inst, (int)ownIdx);
            if (e == 0) return 0;
            byte[] s = inst.Mem.Read(e + 0x16C, 4);
            return s == null ? 0 : BitConverter.ToUInt32(s, 0);
        }

        public static bool HasFishOnLine(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return false;
            uint st = ReadOwnEntityStatus(inst);
            return st == 57 || (st >= 51 && st <= 53);
        }

        public static int GetFishStamina(IntPtr apiObject)
        {
            return Math.Max(0, ClientUi.FishValue(Get(apiObject), ClientUi.FISH_STAMINA));
        }

        public static bool SetFishStamina(IntPtr apiObject, int stamina)
        {
            var inst = Get(apiObject);
            return stamina >= 0 && stamina <= ClientUi.FishValue(inst, ClientUi.FISH_MAX_STAMINA)
                && ClientUi.WriteFishValue(inst, ClientUi.FISH_STAMINA, stamina);
        }

        public static int GetFishMaxStamina(IntPtr apiObject)
        {
            return ClientUi.FishValue(Get(apiObject), ClientUi.FISH_MAX_STAMINA);
        }

        // Time left in 1/60 s, counting down, as in the original library. (Until 2026-12-24 this
        // returned the elapsed-tick counter at Fx+0x4890A8, which counts up.)
        public static short GetFishFightTime(IntPtr apiObject)
        {
            int time = ClientUi.FishValue(Get(apiObject), ClientUi.FISH_TIME_LEFT);
            return (short)Math.Max(0, Math.Min(time, short.MaxValue));
        }

        public static bool SetFishFightTime(IntPtr apiObject, short time)
        {
            return time >= 0 && ClientUi.WriteFishValue(Get(apiObject), ClientUi.FISH_TIME_LEFT, time);
        }

        // Not item ids: four parameters of the hooked fish that together identify its kind. Same
        // fields and order as the original library.
        public static int GetFishId1(IntPtr apiObject) { return ClientUi.FishValue(Get(apiObject), ClientUi.FISH_MOVE_FREQUENCY); }
        public static int GetFishId2(IntPtr apiObject) { return ClientUi.FishValue(Get(apiObject), ClientUi.FISH_ARROW_DAMAGE); }
        public static int GetFishId3(IntPtr apiObject) { return ClientUi.FishValue(Get(apiObject), ClientUi.FISH_ARROW_DELAY); }
        public static int GetFishId4(IntPtr apiObject) { return ClientUi.FishValue(Get(apiObject), ClientUi.FISH_ARROW_REGEN); }
        public static bool FightFish(IntPtr apiObject) { return false; }

        // ---------- inventory (LuaCore bags) ----------

        public static int GetContainerCount(IntPtr apiObject, int containerId)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            return DataSources.ContainerCount(DataSources.ReadBags(inst), containerId);
        }

        public static int GetContainerMaxCount(IntPtr apiObject, int containerId)
        {
            var inst = Get(apiObject);
            return inst != null ? ClientUi.BagCapacity(inst, containerId) : 0;
        }

        public static bool GetContainerItem(IntPtr apiObject, int containerId, int itemIndex, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null) return false;
            byte[] bags = DataSources.ReadBags(inst);
            if (!DataSources.BagEnabled(bags, containerId)) return false;
            byte[] o = DataSources.BuildContainerItem(bags, containerId, itemIndex);
            Array.Copy(o, lpBuffer, Math.Min(o.Length, lpBuffer.Length));
            return true;
        }

        // ---------- equipment table ----------
        // The client's 16-record equipment table (record layout in DataSources) has no
        // stable pointer chain on the current client, so it is located by content
        // signature: scan for any currently-equipped item id (bag flag 0x05) and
        // validate each candidate table by cross-checking every record against the
        // bag contents. The address is cached per instance; each call lightly
        // revalidates the cache (>= 4 matching records) and a full rescan happens
        // only when the cache goes stale (gear set reallocation, zone change).

        /// <summary>
        /// Scores a candidate equipment table: every non-empty record must name a
        /// valid (bag, slot) whose current bag contents match the record's item id.
        /// Returns the number of matching records, or -1 when structurally invalid.
        /// </summary>
        private static int ValidateEquipmentTable(Instance inst, byte[] bags, uint tableAddr)
        {
            if (bags == null) return -1;
            byte[] t = inst.Mem.Read(tableAddr, DataSources.EQUIP_TABLE_SIZE);
            if (t == null) return -1;
            int score = 0;
            for (int i = 0; i < DataSources.EQUIP_COUNT; i++)
            {
                int bag, slot, id;
                DataSources.ParseEquipmentRecord(t, i, out bag, out slot, out id);
                if (bag == 0 && slot == 0 && id == 0) continue; // empty slot
                if (bag >= DataSources.BAG_COUNT || slot >= DataSources.SLOT_COUNT) return -1;
                int so = bag * DataSources.BAG_STRIDE + slot * DataSources.SLOT_STRIDE;
                if (so + 2 > bags.Length) return -1;
                if (BitConverter.ToUInt16(bags, so) != id) return -1;
                score++;
            }
            return score;
        }

        private static uint FindEquipmentTable(Instance inst, byte[] bags)
        {
            if (inst.EquipTable != 0 && ValidateEquipmentTable(inst, bags, inst.EquipTable) >= 4)
                return inst.EquipTable;
            inst.EquipTable = 0;
            if (inst.EquipScanCooldown > 0) { inst.EquipScanCooldown--; return 0; }

            // Anchors: everything the bags flag as equipped (0x05). The bag0-slot0
            // 0xFFFF sentinel ("empty ammo slot") is not a real item.
            var anchor = new bool[65536];
            int anchors = 0;
            for (int b = 0; b < DataSources.BAG_COUNT; b++)
            {
                for (int s = 0; s < DataSources.SLOT_COUNT; s++)
                {
                    int so = b * DataSources.BAG_STRIDE + s * DataSources.SLOT_STRIDE;
                    if (so + 0xD > bags.Length) break;
                    if (bags[so + 0xC] != 0x05) continue;
                    int id = BitConverter.ToUInt16(bags, so);
                    if (id == 0 || id == 0xFFFF) continue;
                    if (!anchor[id]) { anchor[id] = true; anchors++; }
                }
            }
            if (anchors == 0) return 0;

            // Any anchor id occurrence may be a table record's id word at +6; try the
            // record at every slot index and validate the whole candidate table.
            var seen = new HashSet<uint>();
            uint table = inst.Mem.Scan(2, (buf, p, a) =>
            {
                if (!anchor[BitConverter.ToUInt16(buf, p)]) return 0;
                for (int idx = 0; idx < DataSources.EQUIP_COUNT; idx++)
                {
                    long t = (long)a - idx * DataSources.EQUIP_STRIDE - 6;
                    if (t <= 0 || t >= 0x7FFF0000) continue;
                    if (!seen.Add((uint)t)) continue;
                    if (ValidateEquipmentTable(inst, bags, (uint)t) >= 8) return (uint)t;
                }
                return 0;
            });
            if (table != 0) inst.EquipTable = table;
            else inst.EquipScanCooldown = 50; // don't rescan on every polled call
            return table;
        }

        public static bool GetEquippedItem(IntPtr apiObject, int slotId, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null || slotId < 0 || slotId >= DataSources.EQUIP_COUNT) return false;
            byte[] bags = DataSources.ReadBags(inst);
            if (bags == null) return false;
            uint table = FindEquipmentTable(inst, bags);
            if (table == 0) return false;
            byte[] t = inst.Mem.Read(table + (uint)(slotId * DataSources.EQUIP_STRIDE), DataSources.EQUIP_STRIDE);
            if (t == null) return false;
            int bag, slot, id;
            DataSources.ParseEquipmentRecord(t, 0, out bag, out slot, out id);
            Array.Clear(lpBuffer, 0, Math.Min(0x2C, lpBuffer.Length));
            if (id == 0 && bag == 0 && slot == 0) return true; // empty equipment slot
            byte[] o = DataSources.BuildContainerItem(bags, bag, slot, false);
            Array.Copy(o, lpBuffer, Math.Min(o.Length, lpBuffer.Length));
            return true;
        }

        // ---------- item windows (layouts from client code, see docs/maps.md) ----------

        public static bool SetBazaarPrice(IntPtr apiObject, int price)
        {
            var inst = Get(apiObject);
            uint window = inst != null ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.GilWindow) : 0;
            if (window == 0 || price < 0 || (uint)price > ClientUi.ReadU32(inst, window, ClientUi.GIL_MAX)) return false;
            return inst.Mem.Write32(window + ClientUi.GIL_VALUE, (uint)price);
        }

        // The name comes from the embedded resources: the client builds it from its DAT files.
        public static uint GetSelectedItemName(IntPtr apiObject, StringBuilder lpBuffer, int nSize)
        {
            uint id = GetSelectedItemId(apiObject);
            if (id == 0 || lpBuffer == null || nSize <= 0) return 0;
            string name = Resources.GetItemName(id);
            if (name.Length > nSize) name = name.Substring(0, nSize);
            lpBuffer.Clear();
            lpBuffer.Append(name);
            return (uint)name.Length;
        }

        /// <summary>Open item description window, or 0 when it is closed or describes no item.</summary>
        private static uint ItemInfoWindow(Instance inst, out ushort itemId)
        {
            uint window = inst != null ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.ItemInfoWindow) : 0;
            uint record = ClientUi.ReadU32(inst, window, ClientUi.ITEMINFO_RECORD);
            itemId = ClientUi.ReadU16(inst, record, ClientUi.ITEM_RECORD_ID);
            return itemId != 0 ? window : 0;
        }

        public static uint GetSelectedItemId(IntPtr apiObject)
        {
            ushort itemId;
            ItemInfoWindow(Get(apiObject), out itemId);
            return itemId;
        }

        public static uint GetSelectedItemIndex(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            ushort itemId;
            return ClientUi.ReadU8(inst, ItemInfoWindow(inst, out itemId), ClientUi.ITEMINFO_INDEX);
        }

        private static uint QuantityWindow(Instance inst)
        {
            return inst != null ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.QuantityWindow) : 0;
        }

        public static uint GetShopItemCount(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU8(inst, QuantityWindow(inst), ClientUi.QUANTITY_CURRENT);
        }

        // Same limits as the client's own handler: 1..max.
        public static void SetShopItemCount(IntPtr apiObject, byte value)
        {
            var inst = Get(apiObject);
            uint window = QuantityWindow(inst);
            byte max = ClientUi.ReadU8(inst, window, ClientUi.QUANTITY_MAX);
            if (max == 0) return;
            inst.Mem.Write(window + ClientUi.QUANTITY_CURRENT, new[] { Math.Max((byte)1, Math.Min(value, max)) });
        }

        public static uint GetShopItemCountMax(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU8(inst, QuantityWindow(inst), ClientUi.QUANTITY_MAX);
        }

        // ---------- menu (live-verified 2026-11-12: static ptr -> per-open menu object) ----------

        public static bool IsMenuOpen(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null && inst.MenuObject != 0;
        }

        public static int GetMenuItemsCount(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            uint m = inst != null ? inst.MenuObject : 0;
            if (m == 0) return 0;
            byte[] b = inst.Mem.Read(m + 0x58, 2);
            return b != null ? BitConverter.ToUInt16(b, 0) : 0;
        }

        public static int GetMenuIndex(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            uint m = inst != null ? inst.MenuObject : 0;
            if (m == 0) return 0;
            byte[] b = inst.Mem.Read(m + 0x4C, 2);
            return b != null ? BitConverter.ToUInt16(b, 0) : 0; // 1-based
        }

        public static bool SetMenuIndex(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            uint m = inst != null ? inst.MenuObject : 0;
            if (m == 0 || index < 0 || index > 0xFFFF) return false;
            return inst.Mem.Write(m + 0x4C, BitConverter.GetBytes((ushort)index));
        }

        public static bool GetMenuName(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            uint m = inst != null ? inst.MenuObject : 0;
            if (m == 0) return false;
            uint sub = inst.Mem.Read32(m + 0x04);
            if (sub == 0) return false;
            return DataSources.ReadCString(inst, sub + 0x46, lpBuffer, size);
        }

        // Dialog title/help text (live-verified 2026-11-13 with the revival dialog):
        // the current client keeps dialog strings in pooled text elements; two fixed
        // .data slots point at the active dialog's elements.
        //   Fx+0x579638 -> title element: records at +0x20 stride 0x18 {hash,id,flag,ptr},
        //                  the record with flag==1 holds ptr -> cstring (e.g. "Revival").
        //   Fx+0x5793B0 -> help element:  +0x68 -> ptr -> cstring (e.g. "Accept revival.").
        // Slots go stale when no dialog is open; callers gate on IsMenuOpen.
        public static bool GetMenuHelpName(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            if (inst == null) return false;
            uint elem = inst.Mem.Read32(inst.Mem.FxBase + 0x579638);
            if (elem == 0) return false;
            for (uint rec = elem + 0x20; rec < elem + 0x20 + 24 * 0x18; rec += 0x18)
            {
                byte[] b = inst.Mem.Read(rec, 0x10);
                if (b == null) return false;
                uint hash = BitConverter.ToUInt32(b, 0x00);
                uint id = BitConverter.ToUInt32(b, 0x04);
                uint flag = BitConverter.ToUInt32(b, 0x08);
                uint p = BitConverter.ToUInt32(b, 0x0C);
                if (hash == 0 && id == 0 && flag == 0 && p == 0) break; // end of list
                // NB: non-string separator records sit in the list (id not 0x80xxxxxx) - skip, don't stop
                if (flag == 1 && p != 0)
                    return DataSources.ReadCString(inst, p, lpBuffer, size);
            }
            return false;
        }

        public static bool GetMenuHelpString(IntPtr apiObject, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            if (inst == null) return false;
            uint elem = inst.Mem.Read32(inst.Mem.FxBase + 0x5793B0);
            if (elem == 0) return false;
            uint p = inst.Mem.Read32(elem + 0x68);
            if (p == 0) return false;
            return DataSources.ReadCString(inst, p, lpBuffer, size);
        }

        // ---------- party / player ----------

        public static bool GetAllianceInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null || lpBuffer.Length < 19) return false;
            uint a = inst.AllianceStruct;
            byte[] b = a != 0 ? inst.Mem.Read(a, 0x18) : null;
            if (b == null) return false;
            Array.Copy(b, 0x00, lpBuffer, 0x00, 4);   // AllianceLeaderId
            Array.Copy(b, 0x04, lpBuffer, 0x04, 4);   // Party0LeaderId
            Array.Copy(b, 0x08, lpBuffer, 0x08, 4);   // Party1LeaderId
            Array.Copy(b, 0x0C, lpBuffer, 0x0C, 4);   // Party2LeaderId
            // Visible/count bytes in the alliance struct read 0 on the current client
            // even with a full party, so derive them from the live party block instead.
            byte[] party = DataSources.ReadPartyBlock(inst);
            for (int p = 0; p < 3; p++)
            {
                int count = 0;
                if (party != null)
                {
                    for (int i = p * 6; i < p * 6 + 6; i++)
                    {
                        int rec = 0x04 + i * DataSources.PARTY_RECORD;
                        if (rec + DataSources.PARTY_RECORD_USED <= party.Length && party[rec + 0x76] != 0) count++;
                    }
                }
                bool hasLeader = BitConverter.ToUInt32(b, 0x04 + p * 4) != 0;
                lpBuffer[0x10 + p] = (byte)((count > 0 || hasLeader) ? 1 : 0);   // PartyNVisible
                lpBuffer[0x13 + p] = (byte)count;                                // PartyNCount
            }
            return true;
        }

        public static bool GetPartyMembers(IntPtr apiObject, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null) return false;
            byte[] block = DataSources.ReadPartyBlock(inst);
            if (block == null) return false;
            for (int i = 0; i < DataSources.PARTY_COUNT; i++)
                DataSources.BuildPartyMember(block, i, lpBuffer, i * 56);
            return true;
        }

        public static bool GetPlayerInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null) return false;
            byte[] pb = inst.ReadPlayer();
            if (pb == null) return false;
            byte[] o = DataSources.BuildPlayerInfo(pb);
            byte[] s = inst.Mem.Read(inst.Mem.FxBase + Instance.STATS_BLOCK, 0x438);
            DataSources.OverlayPlayerStats(o, pb, s);
            Array.Copy(o, lpBuffer, Math.Min(o.Length, lpBuffer.Length));
            return true;
        }

        public static EliteAPI.BuffTimeRemaining[] GetBuffTimes(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return null;
            return DataSources.BuildBuffTimes(
                DataSources.ReadBuffBlock(inst), DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        }

        public static int GetPlayerZone(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null ? DataSources.ReadZone(inst) : 0;
        }

        // First-person flag, the byte the client's own camera key toggles and its movement
        // code tests (see docs/maps.md, ViewMode). The old DLL used the same field.
        public static int GetPlayerViewMode(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null || inst.Mem.FirstPersonFlag == 0) return 0;
            byte[] b = inst.Mem.Read(inst.Mem.FirstPersonFlag, 1);
            return b != null && b[0] != 0 ? 1 : 0;
        }

        // Only entering first person is supported: there the client's setter stores the flag
        // and nothing else. Leaving also changes the player's wrapper and the field of view.
        public static bool SetPlayerViewMode(IntPtr apiObject, int viewMode)
        {
            var inst = Get(apiObject);
            if (inst == null || inst.Mem.FirstPersonFlag == 0 || viewMode != 1) return false;
            return inst.Mem.Write(inst.Mem.FirstPersonFlag, new byte[] { 1 });
        }

        public static int GetPlayerServerId(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            byte[] block = DataSources.ReadPartyBlock(inst);
            if (block == null || block.Length < 0x1C) return 0;
            return (int)BitConverter.ToUInt32(block, 0x04 + 0x14); // member 0 ID
        }

        public static int GetPlayerLoginStatus(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            // logged-in flag byte lives at S+0 (S = *(ctx+0x40)); 2 mirrors the
            // original API's "in game" code, 0 = logged out.
            uint s = inst.ZoneWeatherStruct;
            if (s != 0)
            {
                byte[] b = inst.Mem.Read(s, 1);
                if (b != null) return b[0] != 0 ? 2 : 0;
            }
            return inst.ReadPlayer() != null ? 2 : 0;
        }

        public static bool HasKeyItem(IntPtr apiObject, uint id)
        {
            // Key-item bitmask verified live on two clients (user-confirmed anchors incl.
            // id 3063 Mog Kupon A-ASYW): FFXiMain+0x481068, 432 bytes, bit id -> byte id>>3, bit id&7.
            var inst = Get(apiObject);
            if (inst == null || id >= 3456) return false;
            byte[] b = inst.Mem.Read(inst.Mem.FxBase + 0x481068 + (id >> 3), 1);
            return b != null && (b[0] & (1 << (int)(id & 7))) != 0;
        }

        public static bool HasAbility(IntPtr apiObject, uint id)
        {
            // Takes both conventions: the plain job ability id used by Windower (Nightingale = 163,
            // live-verified 2026-11-14) and the native id from the resources (163 + 512 = 675).
            // The original library read ids below 512 as weapon skills; use HasWeaponSkill for those.
            uint nativeId = id < DataSources.MASK_JOB_ABILITIES ? id + DataSources.MASK_JOB_ABILITIES : id;
            return DataSources.HasNativeAbility(Get(apiObject), nativeId);
        }

        public static bool HasSpell(IntPtr apiObject, uint id)
        {
            // NB: "known" means "ever learned on any job" — the client mask is
            // account-wide (Windower's get_spells() exposes the same mask and also
            // lists e.g. Cure III on a BRD who once leveled WHM). Callers must
            // additionally gate on the spell's job/level requirement.
            var inst = Get(apiObject);
            return inst != null && DataSources.BitTest(DataSources.ReadMask(inst, 0x3335C, 0x80), id);
        }

        /// <summary>
        /// Tests a command of one kind, given its native id or its number within that kind (0..511).
        /// Ids that belong to another kind are never reported as known.
        /// </summary>
        private static bool HasCommand(IntPtr apiObject, uint id, uint firstNativeId)
        {
            uint number = id >= firstNativeId ? id - firstNativeId : id;
            return number < DataSources.MASK_KIND_SIZE
                && DataSources.HasNativeAbility(Get(apiObject), firstNativeId + number);
        }

        public static bool HasTrait(IntPtr apiObject, uint id)
        {
            return HasCommand(apiObject, id, DataSources.MASK_TRAITS);
        }

        public static bool HasPetCommand(IntPtr apiObject, uint id)
        {
            return HasCommand(apiObject, id, DataSources.MASK_PET_COMMANDS);
        }

        // Before 2026-12-24 this tested 1024 + id from the start of the job abilities, which is the
        // trait section, so it reported traits as weapon skills.
        public static bool HasWeaponSkill(IntPtr apiObject, uint id)
        {
            return HasCommand(apiObject, id, 0);
        }

        public static bool GetJobPoints(IntPtr apiObject, int jobId, byte[] buffer)
        {
            // Table verified live on two clients: stats block + 0x1FC, 22 jobs,
            // 6-byte records at +jobId*6: CapacityPoints u16, JobPoints u16, SpentJobPoints u16.
            var inst = Get(apiObject);
            if (inst == null || buffer == null || buffer.Length < 6 || jobId < 1 || jobId > 22) return false;
            byte[] rec = inst.Mem.Read(inst.Mem.FxBase + Instance.STATS_BLOCK + 0x1FC + (uint)(jobId * 6), 6);
            if (rec == null) return false;
            Array.Copy(rec, buffer, 6);
            return true;
        }

        public static int GetMeritRank(IntPtr apiObject, int jobId, int meritGroup, int meritIndex)
        {
            var inst = Get(apiObject);
            if (inst == null || jobId < 1 || jobId > 22 || (meritGroup != 1 && meritGroup != 2)
                || meritIndex < 0 || meritIndex >= 0x20) return 0;

            // LuaCore's merit-table builder reads M = *(ctx+0x44). Each job has a
            // 0x20-byte Group I record at M+0xC0 and Group II record at M+0x400.
            uint meritBlock = inst.MeritStruct;
            if (meritBlock == 0) return 0;
            uint offset = (meritGroup == 1 ? 0xC0u : 0x400u)
                + (uint)((jobId - 1) * 0x20 + meritIndex);
            byte[] rank = inst.Mem.Read(meritBlock + offset, 1);
            return rank == null ? 0 : rank[0];
        }

        // ---------- master level (live-verified 2026-11-16 on three clients) ----------
        // Per-job master level is a u8 array at Fx+0x9CE2C0, indexed by job id (1..22;
        // slot 0 unused). Found by signature scan against the in-game Master Levels
        // menu on one test character (WHM=50/THF=22/BRD=44/BLU=33/COR=40/GEO=33);
        // two other clients read consistent distinct sets. Sub-job level cap = 49 + ML(main job).

        public static int GetMasterLevel(IntPtr apiObject, int jobId)
        {
            var inst = Get(apiObject);
            if (inst == null || jobId < 1 || jobId > 22) return 0;
            byte[] b = inst.Mem.Read(inst.Mem.FxBase + 0x9CE2C0 + (uint)jobId, 1);
            return b == null ? 0 : b[0];
        }

        // ---------- exemplar points (live-verified 2026-11-17 on two clients) ----------
        // Cooked current-job exemplar struct: Fx+0x48684C u32 points into the current
        // master level, Fx+0x486850 u32 points needed for the next. Verified against the
        // status panel: RDM main 1,915,452/3,817,561 (50->CAP), then after a job change
        // THF main 904,594/1,379,407 (43->44) — the struct tracks the CURRENT MAIN JOB
        // and refreshes on job change. On a non-mastered main job it goes stale (keeps
        // the previous mastered job's numbers), so callers must gate on the main job
        // being mastered (2100 spent JP).

        public static bool GetExemplarInfo(IntPtr apiObject, out uint current, out uint needed)
        {
            current = 0;
            needed = 0;
            var inst = Get(apiObject);
            if (inst == null) return false;
            byte[] b = inst.Mem.Read(inst.Mem.FxBase + 0x48684C, 8);
            if (b == null) return false;
            current = BitConverter.ToUInt32(b, 0);
            needed = BitConverter.ToUInt32(b, 4);
            return true;
        }

        // ---------- job levels ----------
        // The LuaCore player struct carries joblevels[24] at +0x7C (slot 0 unused,
        // jobs 1..22) — same struct ReadPlayer() already validates and returns.

        public static bool GetJobLevels(IntPtr apiObject, byte[] buffer)
        {
            var inst = Get(apiObject);
            if (inst == null || buffer == null || buffer.Length < 24) return false;
            byte[] pb = inst.ReadPlayer();
            if (pb == null || pb.Length < 0x94) return false;
            Array.Copy(pb, 0x7C, buffer, 0, 24);
            return true;
        }
        // ---------- pet info (live-verified 2026-11-13 with a PUP automaton out) ----------
        // Cooked pet struct at Fx+0x4840D0 (static in FFXiMain .data): +0x08 owner entity
        // index u16, +0x0C owner server id u32, +0x10 pet entity index u16, +0x12 pet HP%
        // u8 and MP% u8, +0x14 pet TP u32 (0..3000, tracks <pettp> exactly), +0x18 pet
        // server id u32, +0x1C pet name chopped to 4 chars (matches XiPackets 0x0067
        // mode-4 copy semantics). Server id slot reads 0 when no pet is out.

        public static uint GetPetTP(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            if (inst.Mem.Read32(inst.Mem.FxBase + 0x4840D0 + 0x18) == 0) return 0;
            return inst.Mem.Read32(inst.Mem.FxBase + 0x4840D0 + 0x14);
        }
        // ---------- blue magic set (live-verified 2026-11-13, BLU main on pid 40956) ----------
        // The 0x0044 extended-job-info buffer for the main job is static at Fx+0x9F4938:
        // +0 JobId, +1 IsSubJob, +2 unk u16, Data[154] at +4. For BLU (JobId 0x10) the set
        // spell list is up to 20 bytes of (spellId-512) at Data+0, zero-padded. Verified by
        // swapping Heat Breath -> Pollen in-game: exactly one byte flipped 0x4F -> 0x25.
        // Gated on the live main job from the stats block so a stale post-job-change buffer
        // is never reported.

        public static bool GetSetBlueMagicSpells(IntPtr apiObject, byte[] buffer)
        {
            var inst = Get(apiObject);
            if (inst == null || buffer == null || buffer.Length < 20) return false;
            byte[] job = inst.Mem.Read(inst.Mem.FxBase + Instance.STATS_BLOCK + 0x08, 1);
            if (job == null || job[0] != 16) return false; // not on BLU main
            byte[] data = inst.Mem.Read(inst.Mem.FxBase + 0x9F4938 + 4, 20);
            if (data == null) return false;
            Array.Copy(data, buffer, 20);
            return true;
        }

        // ---------- recasts ----------

        public static int GetAbilityId(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return inst != null ? DataSources.GetAbilityId(inst, index) : 0;
        }

        public static int GetAbilityRecast(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return inst != null ? DataSources.GetAbilityRecast(inst, index) : 0;
        }

        public static int GetSpellRecast(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return inst != null ? DataSources.GetSpellRecast(inst, index) : 0;
        }

        // ---------- target ----------

        public static bool GetTargetInfo(IntPtr apiObject, byte[] lpBuffer)
        {
            var inst = Get(apiObject);
            if (inst == null || lpBuffer == null) return false;
            byte[] p = DataSources.ReadTargetBlock(inst);
            if (p == null) return false;
            byte[] q = DataSources.ReadSubTargetBlock(inst);
            byte[] o = DataSources.BuildTargetOut(inst, p, q);
            Array.Copy(o, lpBuffer, Math.Min(o.Length, lpBuffer.Length));
            return true;
        }

        /// <summary>
        /// Sets (or with index 0, clears) the main target by calling the game's own
        /// target setter via remote thread — see docs/autotarget-research.md. The setter
        /// takes the game's target-wrapper object (wrapper+0x70 = entity struct), which
        /// we look up by walking the targetable-entity wrapper list; writing the target
        /// triple directly is NOT possible (it is a per-frame mirror and corrupts state).
        /// Returns true when the target block shows the requested index afterwards.
        /// </summary>
        public static bool SetTarget(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            if (inst == null || index < 0 || index >= 0x900) return false;
            GameMemory mem = inst.Mem;
            if (mem.SetTargetFn == 0 || mem.WrapListHead == 0 || mem.TargetObjGlobal == 0) return false;
            uint p = mem.Read32(mem.TargetObjGlobal);
            if (p == 0) return false;

            uint wrapper = 0;
            if (index > 0)
            {
                uint ent = mem.Read32(mem.FxBase + Instance.NPCMAP + (uint)(index * 4));
                if (ent == 0) return false;
                wrapper = FindTargetWrapper(mem, ent);
                if (wrapper == 0) return false; // entity not targetable right now
            }

            byte al;
            if (!mem.CallRemote(mem.SetTargetFn, p, out al, wrapper, 1, 0)) return false;

            // The setter updates the slot synchronously; verify by result rather than
            // trusting al (the clear path returns al=0 even on success).
            uint cur = mem.Read32(p + 0x00);
            return index == 0 ? cur == 0 : cur == (uint)index;
        }

        /// <summary>Finds the wrapper-list node whose entity (node+0x70) is <paramref name="ent"/>.</summary>
        private static uint FindTargetWrapper(GameMemory mem, uint ent)
        {
            var seen = new HashSet<uint>();
            uint node = mem.Read32(mem.WrapListHead);
            for (int i = 0; node != 0 && i < 0x2000 && seen.Add(node); i++)
            {
                if (mem.Read32(node + 0x70) == ent) return node;
                node = mem.Read32(node + 0x54);
            }
            return 0;
        }

        // NB: the target picker/setter DETOURS live in the separate FFXI.Hooks
        // assembly — FFXI.Memory only reads memory and calls game functions, it never
        // patches game code.

        // ---------- trade menu ("handover" window; layout from client code, see docs/maps.md) ----------
        // NPC trades only. Trades between players use a different window.

        private static uint TradeSlot(Instance inst, int index)
        {
            uint window = inst != null && ValidSlot(index)
                ? ClientUi.OpenWindow(inst, inst.Mem.Anchors.TradeWindow) : 0;
            return window != 0 ? window + ClientUi.TRADE_ITEMS + (uint)index * 4 : 0;
        }

        public static bool IsTradeMenuOpen(IntPtr apiObject)
        {
            return TradeSlot(Get(apiObject), 0) != 0;
        }

        public static ushort GetTradeItemId(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU16(inst, TradeSlot(inst, index), 0);
        }

        public static byte GetTradeItemIndex(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU8(inst, TradeSlot(inst, index), 2);
        }

        public static byte GetTradeItemCount(IntPtr apiObject, int index)
        {
            var inst = Get(apiObject);
            return ClientUi.ReadU8(inst, TradeSlot(inst, index), 3);
        }

        public static bool SetTradeItem(IntPtr apiObject, int index, ushort itemId, byte itemIndex, byte itemCount)
        {
            var inst = Get(apiObject);
            if (!ClientUi.ValidItem(itemId, itemIndex, itemCount)) return false;
            uint slot = TradeSlot(inst, index);
            return slot != 0
                && inst.Mem.Write(slot, new[] { (byte)itemId, (byte)(itemId >> 8), itemIndex, itemCount });
        }

        // ---------- weather (via LuaCore zone/weather struct S = *(ctx+0x40)) ----------

        public static int GetCurrentWeather(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            uint s = inst.ZoneWeatherStruct;
            return s != 0 ? (int)inst.Mem.Read32(s + 4) : 0;
        }

        // ---------- resources ----------
        // Served from the embedded database (see Engine/Resources.cs); unknown
        // lookups return pointers to zeroed structs, matching the original's
        // behavior for out-of-range ids (the wrapper never null-checks).

        public static IntPtr GetAbilityById(IntPtr apiObject, uint id)
        {
            return Resources.GetAbilityById(id);
        }

        public static IntPtr GetAbilityByName(IntPtr apiObject, string name, int languageId)
        {
            return Resources.GetAbilityByName(name, languageId);
        }

        public static IntPtr GetAbilityByTimerId(IntPtr apiObject, uint id)
        {
            return Resources.GetAbilityByTimerId(id);
        }

        public static IntPtr GetSpellById(IntPtr apiObject, uint id)
        {
            return Resources.GetSpellById(id);
        }

        public static IntPtr GetSpellByName(IntPtr apiObject, string name, int languageId)
        {
            return Resources.GetSpellByName(name, languageId);
        }

        public static IntPtr GetItemById(IntPtr apiObject, uint id)
        {
            return Resources.GetItemById(id);
        }

        public static IntPtr GetItemByName(IntPtr apiObject, string name, int languageId)
        {
            return Resources.GetItemByName(name, languageId);
        }

        public static IntPtr GetString(IntPtr apiObject, string table, uint index, int languageId)
        {
            return IntPtr.Zero;
        }

        public static uint GetStringIndex(IntPtr apiObject, string table, string name, int languageId)
        {
            return 0;
        }

        // ---------- third party / keyboard / console ----------
        // Keyboard/console go through Windower's per-pid shared-memory sections
        // (see Mmf.cs). Text-object rendering was native DirectX overlay
        // functionality and stays a no-op for now.

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool BlockInput(bool fBlockIt);

        public static void CreateTextObject(IntPtr apiObject, string name) { }
        public static void DeleteTextObject(IntPtr apiObject, string name) { }
        public static void SetText(IntPtr apiObject, string name, string text) { }
        public static void SetVisibility(IntPtr apiObject, string name, bool visible) { }
        public static void SetFont(IntPtr apiObject, string name, string font, int height) { }
        public static void SetColor(IntPtr apiObject, string name, byte a, byte r, byte g, byte b) { }
        public static void SetLocation(IntPtr apiObject, string name, float x, float y) { }
        public static void SetBold(IntPtr apiObject, string name, bool bold) { }
        public static void SetItalic(IntPtr apiObject, string name, bool italic) { }
        public static void SetBGColor(IntPtr apiObject, string name, byte a, byte r, byte g, byte b) { }
        public static void SetBGBorderSize(IntPtr apiObject, string name, float size) { }
        public static void SetBGVisibility(IntPtr apiObject, string name, bool visible) { }
        public static void SetRightJustified(IntPtr apiObject, string name, bool rightjustified) { }
        public static void FlushCommands(IntPtr apiObject) { }   // no-op in v8

        public static void SetKey(IntPtr apiObject, byte key, bool down)
        {
            TrySetKey(apiObject, key, down, out _);
        }

        public static bool TrySetKey(IntPtr apiObject, byte key, bool down, out string error)
        {
            var inst = Get(apiObject);
            if (inst == null)
            {
                error = "Game instance is unavailable";
                return false;
            }

            return Mmf.TrySetKey(inst.KbView, key, down, out error);
        }

        public static void BlockInput(IntPtr apiObject, bool block)
        {
            BlockInput(block);
        }

        public static void SendString(IntPtr apiObject, string str)
        {
            TrySendString(apiObject, str, out _);
        }

        public static bool TrySendString(IntPtr apiObject, string str, out string error)
        {
            var inst = Get(apiObject);
            if (inst == null)
            {
                error = "Game instance is unavailable";
                return false;
            }

            return Mmf.TrySendString(inst.KbView, str, out error);
        }

        public static int ConsoleIsNewCommand(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            if (inst == null) return 0;
            int last = inst.LastConsoleCounter;
            if (!Mmf.IsNewCommand(inst.ConsoleView, ref last)) return 0;
            inst.LastConsoleCounter = last;
            return 1;
        }

        public static int ConsoleGetArgCount(IntPtr apiObject)
        {
            var inst = Get(apiObject);
            return inst != null ? Mmf.GetArgCount(inst.ConsoleView) : 0;
        }

        public static int ConsoleGetArg(IntPtr apiObject, int index, byte[] lpBuffer, int size)
        {
            var inst = Get(apiObject);
            return inst != null ? Mmf.GetArg(inst.ConsoleView, index, lpBuffer, size) : 0;
        }

        // ---------- vanadiel time ----------
        // Computed from the game's own unix-time dword (T = *(ctx+0x0C), same
        // source Windower's get_info uses). The math replicates LuaCore.dll
        // byte-for-byte (RVA 0x58A0 day, 0x5930 moon, 0x57F0/0x5750 time):
        //   V = unix*25 + 0x88010C10  (64-bit vana seconds)
        //   weekday = (V/86400) % 8            (0 = Firesday)
        //   moonpos = (V/86400 + 92) % 84
        //   moonphase = moonpos / 7            (0 = New .. 11)
        //   moonpct   = triangular over 84 days, (x*100+21)/42 rounding
        // Verified live against an independent Vana'diel clock (weekday/moon)
        // and self-consistent with the previous time-of-day output.

        private const ulong VANA_OFFSET = 0x88010C10UL;

        private static ulong RawVana(Instance inst)
        {
            if (inst == null) return 0;
            uint t = inst.TimeStruct;
            if (t == 0) return 0;
            uint unix = inst.Mem.Read32(t);
            if (unix == 0) return 0;
            return unix * 25UL + VANA_OFFSET;
        }

        public static ulong GetRawVanaTime(IntPtr apiObject)
        {
            return RawVana(Get(apiObject));
        }

        public static uint GetCurrentTimestamp(IntPtr apiObject, StringBuilder lpBuffer, int nSize)
        {
            ulong v = RawVana(Get(apiObject));
            if (v == 0 || lpBuffer == null) return 0;
            string s = string.Format("{0:00}:{1:00}:{2:00}", (v / 3600) % 24, (v / 60) % 60, v % 60);
            lpBuffer.Length = 0;
            lpBuffer.Append(s);
            return (uint)s.Length;
        }

        public static uint GetCurrentHour(IntPtr apiObject) { return (uint)((RawVana(Get(apiObject)) / 3600) % 24); }
        public static uint GetCurrentMinute(IntPtr apiObject) { return (uint)((RawVana(Get(apiObject)) / 60) % 60); }
        public static uint GetCurrentSecond(IntPtr apiObject) { return (uint)(RawVana(Get(apiObject)) % 60); }

        public static uint GetCurrentMoonPhase(IntPtr apiObject)
        {
            ulong days = RawVana(Get(apiObject)) / 86400;
            ulong pos = (days + 92) % 84;
            ulong pct = pos <= 42 ? (pos * 100 + 21) / 42 : ((84 - pos) * 100 + 21) / 42;
            // Official phase table is percent-based (ffxiclopedia), thresholds verified
            // against the game's own /clock display. The table's gaps (22-23, 39, 56,
            // 72-73, 89) can never occur with this percent rounding.
            if (pos <= 42)   // waxing
            {
                if (pct <= 5) return 0;
                if (pct <= 21) return 1;
                if (pct <= 38) return 2;
                if (pct <= 55) return 3;
                if (pct <= 71) return 4;
                if (pct <= 88) return 5;
                return 6;
            }
            // waning
            if (pct >= 95) return 6;
            if (pct >= 79) return 7;
            if (pct >= 62) return 8;
            if (pct >= 43) return 9;
            if (pct >= 26) return 10;
            if (pct >= 12) return 11;
            return 0;
        }

        public static uint GetCurrentMoonPercent(IntPtr apiObject)
        {
            ulong pos = (RawVana(Get(apiObject)) / 86400 + 92) % 84;
            ulong tri = pos <= 42 ? pos : 84 - pos;
            return (uint)((tri * 100 + 21) / 42);
        }

        public static uint GetCurrentWeekDay(IntPtr apiObject) { return (uint)((RawVana(Get(apiObject)) / 86400) % 8); }
        public static uint GetCurrentDay(IntPtr apiObject) { return (uint)((RawVana(Get(apiObject)) / 86400) % 30 + 1); }
        public static uint GetCurrentMonth(IntPtr apiObject) { return (uint)((RawVana(Get(apiObject)) / 2592000) % 12 + 1); }
        // Year is 1-based like month/day: verified vs the game's /clock (1516 on
        // 2026-11-12) and lore-consistent (2002-01-01 UTC -> year 886).
        public static uint GetCurrentYear(IntPtr apiObject) { return (uint)(RawVana(Get(apiObject)) / 31104000 + 1); }
    }
}
