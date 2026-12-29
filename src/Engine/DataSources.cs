// DataSources: live game-memory readers that back the Engine.Native implementations.
// All chains were verified against the current retail client (see docs/maps.md and
// Dism/getter_semantics.md for the provenance of every offset).
using System;
using System.Text;

namespace FFXI.Memory.Engine
{
    internal static class DataSources
    {
        private static uint U32(byte[] b, int o) { return BitConverter.ToUInt32(b, o); }
        private static ushort U16(byte[] b, int o) { return BitConverter.ToUInt16(b, o); }

        // ---------- party block ----------
        // 0x8B8-byte block inline at gb+0x664C90; member record i at +0x04+i*0x7C;
        // own entity index dword at +0x1C.
        public const int PARTY_RECORD = 0x7C;
        public const int PARTY_COUNT = 18;

        /// <summary>
        /// Bytes of a member record that are read, through Active at +0x76. The block ends 4 bytes before the
        /// nominal end of the last record, so requiring PARTY_RECORD bytes would drop the 18th member.
        /// </summary>
        public const int PARTY_RECORD_USED = 0x77;

        public static byte[] ReadPartyBlock(Instance inst)
        {
            return inst.Mem.Read(inst.Mem.FxBase + Instance.PARTY_BLOCK, 0x8B8);
        }

        // ---------- entity array ----------
        // Entity pointer array is INLINE at gb+0x481CA0 (element 0 is null);
        // E = *(gb+0x481CA0 + index*4); 0x238-byte struct at E. (Live-verified:
        // own-index element resolves to the local player, server id matches party.)
        public const int ENTITY_STRUCT = 0x238;
        public const int ENTITY_OUT = 0xBC;

        public static uint EntityPtr(Instance inst, int index)
        {
            if (index < 0 || index >= 0x900) return 0;
            return inst.Mem.Read32(inst.Mem.FxBase + Instance.NPCMAP + (uint)(index * 4));
        }

        public static byte[] ReadEntity(Instance inst, int index)
        {
            uint e = EntityPtr(inst, index);
            return e != 0 ? inst.Mem.Read(e, ENTITY_STRUCT) : null;
        }

        /// <summary>Resolves the local player's pet owner ID using two independently validated entity records.</summary>
        /// <param name="inst">The attached game instance.</param>
        /// <param name="index">The entity index being read.</param>
        /// <param name="ent">The complete live entity struct for <paramref name="index"/>.</param>
        /// <returns>The owner server ID, or zero when the entity is not the local player's verified pet.</returns>
        /// <remarks>Other players' pets deliberately return zero; packet capture can provide their owner IDs instead.</remarks>
        public static uint ResolveLocalPetOwnerId(Instance inst, int index, byte[] ent)
        {
            if (inst == null || ent == null || ent.Length < ENTITY_STRUCT || index <= 0 || index >= 0x900) return 0;
            byte[] pet = inst.Mem.Read(inst.Mem.FxBase + 0x4840D0, 0x20);
            if (pet == null || pet.Length < 0x20 || U16(pet, 0x10) != index) return 0;

            uint petId = U32(pet, 0x18);
            uint ownerId = U32(pet, 0x0C);
            ushort ownerIndex = U16(pet, 0x0A);
            if (petId == 0 || ownerId == 0 || petId != U32(ent, 0x78)) return 0;

            byte[] owner = ReadEntity(inst, ownerIndex);
            if (owner == null || owner.Length < ENTITY_STRUCT
                || U32(owner, 0x78) != ownerId || U16(owner, 0x1FA) != index) return 0;
            return ownerId;
        }

        /// <summary>Builds the 0xBC-byte EntityEntry image (layout in docs/maps.md).</summary>
        /// <param name="ent">The complete 0x238-byte live entity struct.</param>
        /// <param name="petOwnerId">The resolved local-pet owner server ID, or zero when unavailable.</param>
        public static byte[] BuildEntityOut(byte[] ent, uint petOwnerId)
        {
            var o = new byte[ENTITY_OUT];
            if (ent == null || ent.Length < ENTITY_STRUCT) return o;
            Array.Copy(ent, 0x74, o, 0x00, 4);   // TargetID
            Array.Copy(ent, 0x78, o, 0x04, 4);   // ServerID
            Array.Copy(ent, 0x188, o, 0x08, 4);  // ClaimID
            Array.Copy(ent, 0x1F8, o, 0x0C, 2);  // TargetingIndex
            int nameLen = 0;
            while (nameLen < 24 && 0x7C + nameLen < ent.Length && ent[0x7C + nameLen] != 0) nameLen++;
            Array.Copy(ent, 0x7C, o, 0x0E, nameLen); // Name[25]
            o[0x27] = ent[0xEC];                   // HealthPercent (verified live + emulation)
            o[0x28] = ent[0xED];                   // ManaPercent (native copies this byte; junk for PCs)
            Array.Copy(ent, 0x04, o, 0x2C, 4);   // X
            Array.Copy(ent, 0x08, o, 0x30, 4);   // Y
            Array.Copy(ent, 0x0C, o, 0x34, 4);   // Z
            Array.Copy(ent, 0x18, o, 0x38, 4);   // H
            Array.Copy(ent, 0xD8, o, 0x3C, 4);   // Distance
            Array.Copy(ent, 0x15C, o, 0x40, 4);  // Speed
            Array.Copy(ent, 0x9C, o, 0x44, 4);   // SpeedAnimation
            Array.Copy(ent, 0x16C, o, 0x48, 4);  // Status
            Array.Copy(ent, 0xA0, o, 0x4C, 4);   // WarpPointer
            Array.Copy(BitConverter.GetBytes(petOwnerId), 0, o, 0x50, 4); // Resolved local PetOwnerID
            Array.Copy(ent, 0x1FA, o, 0x54, 2);  // PetIndex
            o[0x56] = ent[0xEE];                   // Type
            o[0x5C] = ent[0xEF];                   // Race
            Array.Copy(ent, 0x1D0, o, 0x58, 4);  // SpawnFlags
            Array.Copy(ent, 0xFC, o, 0x5E, 20);  // Face..Ranged (10 x u16)
            Array.Copy(ent, 0x204, o, 0x70, 4);  // ModelSize
            Array.Copy(ent, 0x166, o, 0x74, 2);  // CostumeID
            Array.Copy(ent, 0x120, o, 0x78, 20); // Render0000..Render0004
            Array.Copy(ent, 0x11C, o, 0x8C, 2);  // ActionTimer1
            Array.Copy(ent, 0x11E, o, 0x8E, 2);  // ActionTimer2
            Array.Copy(ent, 0x1DC, o, 0x90, 2);  // FishingTimer
            Array.Copy(ent, 0x190, o, 0x92, 40); // Animations
            return o;
        }

        // ---------- target ----------
        // P = *(gb+0x579924). Current client (live-verified 2026-11-12 while targeting):
        //   main target triple at P+0x00 index u32, P+0x04 server id u32 (= entity
        //   ServerID at ent+0x78), P+0x08 entity ptr;
        //   untargeted state: index=0, id=0x04000000.
        //   lock-on flag: u32 at P+0x5C (1=locked; live-verified 2026-11-17 by
        //   diffing locked vs unlocked on the same target).
        //   NOTE: this block is a per-frame mirror of the authoritative target
        //   state - writing it does NOT change the client's target (probe-tested).
        //   v8 read the main target at Q+0x28 of the sub-struct - stale on this client.
        // Q = *(P+0x2F4): sub-target struct; triple at Q+0x00/+0x04/+0x08,
        //   sentinel 0x80FFFFFF when no sub-target.
        public static byte[] ReadTargetBlock(Instance inst)
        {
            uint p = inst.Mem.Read32(inst.Mem.FxBase + Instance.TARGET_ARR);
            return p != 0 ? inst.Mem.Read(p, 0x100) : null;
        }

        public static byte[] ReadSubTargetBlock(Instance inst)
        {
            uint p = inst.Mem.Read32(inst.Mem.FxBase + Instance.TARGET_ARR);
            if (p == 0) return null;
            uint q = inst.Mem.Read32(p + 0x2F4);
            return q != 0 ? inst.Mem.Read(q, 0x78) : null;
        }

        private const uint TARGET_SENTINEL = 0x80FFFFFF;

        /// <summary>Builds the 0x50-byte TargetInfo image (layout in docs/maps.md).</summary>
        public static byte[] BuildTargetOut(Instance inst, byte[] p, byte[] q)
        {
            var o = new byte[0x50];
            if (p == null || p.Length < 0x40) return o;
            uint targetIndex = U32(p, 0x00);
            if (targetIndex == 0 || targetIndex == TARGET_SENTINEL) return o; // no target
            Array.Copy(p, 0x00, o, 0x00, 12);    // TargetIndex/TargetId/TargetEntryPointer
            FillTargetEntity(inst, targetIndex, o, 0x0C, 0x25);
            if (p.Length >= 0x60)
            {
                o[0x4F] = (byte)(U32(p, 0x5C) != 0 ? 1 : 0); // LockedOn (live-verified 2026-11-17)
            }
            if (q != null && q.Length >= 0x78)
            {
                uint subIndex = U32(q, 0x00);
                if (subIndex != 0 && subIndex != TARGET_SENTINEL)
                {
                    Array.Copy(q, 0x00, o, 0x28, 12); // SubTarget triple
                    FillTargetEntity(inst, subIndex, o, 0x34, 0x4D);
                    o[0x4E] = 1;                       // HasSubTarget
                }
            }
            return o;
        }

        private static void FillTargetEntity(Instance inst, uint index, byte[] o, int nameOff, int hppOff)
        {
            if (index == 0 || index >= 0x900) return;
            byte[] ent = ReadEntity(inst, (int)index);
            if (ent == null) return;
            int nameLen = 0;
            while (nameLen < 24 && ent[0x7C + nameLen] != 0) nameLen++;
            Array.Copy(ent, 0x7C, o, nameOff, nameLen);
            o[hppOff] = ent[0xEC]; // HealthPercent (same source as GetEntity)
        }

        // ---------- zone ----------
        // Zone of the local player = member 0's zone word in the party block.
        public static int ReadZone(Instance inst)
        {
            byte[] block = ReadPartyBlock(inst);
            if (block == null || block.Length < 0x34) return 0;
            return U16(block, 0x04 + 0x2E);
        }

        // ---------- LuaCore-backed readers ----------
        public static uint Ctx(Instance inst) { return inst.Ctx; }

        /// <summary>
        /// Known-ability mask: the payload of the client's 0x00AC packet, 0x100 bytes at obj+0x3377C
        /// (the 4-byte packet header is at +0x33778). Bits are the client's native command ids; each
        /// kind has 512: weapon skills from 0, job abilities from 512, pet commands from 1024, traits
        /// from 1536.
        /// </summary>
        public const uint ABILITY_MASK = 0x3377C;
        public const int ABILITY_MASK_SIZE = 0x100;
        public const uint MASK_JOB_ABILITIES = 512;
        public const uint MASK_PET_COMMANDS = 1024;
        public const uint MASK_TRAITS = 1536;
        public const uint MASK_KIND_SIZE = 512;

        /// <summary>Tests one native command id in the known-ability mask.</summary>
        public static bool HasNativeAbility(Instance inst, uint nativeId)
        {
            return inst != null && nativeId < ABILITY_MASK_SIZE * 8
                && BitTest(ReadMask(inst, ABILITY_MASK, ABILITY_MASK_SIZE), nativeId);
        }

        /// <summary>spell mask 0x80 bytes at obj+0x3335C / ability mask at obj+ABILITY_MASK, obj=*(ctx+4)</summary>
        public static byte[] ReadMask(Instance inst, uint objOff, int size)
        {
            uint ctx = inst.Ctx;
            if (ctx == 0) return null;
            uint obj = inst.Mem.Read32(ctx + 4);
            return obj != 0 ? inst.Mem.Read(obj + objOff, size) : null;
        }

        public static bool BitTest(byte[] mask, uint id)
        {
            if (mask == null) return false;
            int idx = (int)(id >> 5);
            if (idx < 0 || idx + 4 > mask.Length) return false;
            return (U32(mask, idx * 4) & (1u << (int)(id & 31))) != 0;
        }

        // ---------- recasts ----------
        // times: 32 x dword at *(ctx+0x230); ids: 32 x 8 at *(ctx+0x234), id byte at +0;
        // spell recast word array at *(ctx+0x238), indexed by spellId.
        public static int GetAbilityId(Instance inst, int index)
        {
            if (index < 0 || index >= 32) return 0;
            uint ctx = inst.Ctx;
            if (ctx == 0) return 0;
            uint arr = inst.Mem.Read32(ctx + 0x234);
            byte[] b = arr != 0 ? inst.Mem.Read(arr + (uint)(index * 8), 1) : null;
            return b != null ? b[0] : 0;
        }

        // Raw value is in 1/60 s units: the client stores time = 60 * packet_seconds
        // and displays (value + 59) / 60 (XiPackets 0x0119). Same rounding here so the
        // returned seconds match the in-game menu (e.g. raw 35950 -> 600 s = 10 min).
        public static int GetAbilityRecast(Instance inst, int index)
        {
            if (index < 0 || index >= 32) return 0;
            uint ctx = inst.Ctx;
            if (ctx == 0) return 0;
            uint arr = inst.Mem.Read32(ctx + 0x230);
            byte[] b = arr != 0 ? inst.Mem.Read(arr + (uint)(index * 4), 4) : null;
            return b != null ? (int)((U32(b, 0) + 59) / 60) : 0;
        }

        public static int GetSpellRecast(Instance inst, int index)
        {
            if (index < 0 || index >= 0x400) return 0;
            uint ctx = inst.Ctx;
            if (ctx == 0) return 0;
            uint arr = inst.Mem.Read32(ctx + 0x238);
            byte[] b = arr != 0 ? inst.Mem.Read(arr + (uint)(index * 2), 2) : null;
            return b != null ? U16(b, 0) : 0;
        }

        // ---------- inventory ----------
        // bag base = *(ctx+0x50); 18 bags stride 0xCA8; 81 slots stride 0x28;
        // enabled byte at bagBase+0x19540+bag.
        public const int BAG_COUNT = 18;
        public const int BAG_STRIDE = 0xCA8;
        public const int SLOT_COUNT = 81;
        public const int SLOT_STRIDE = 0x28;

        public static bool BagEnabled(byte[] bags, int bag)
        {
            return bags != null && bag >= 0 && bag < BAG_COUNT && bags[0x19540 + bag] != 0;
        }

        public static byte[] ReadBags(Instance inst)
        {
            uint ctx = inst.Ctx;
            if (ctx == 0) return null;
            uint bagBase = inst.Mem.Read32(ctx + 0x50);
            return bagBase != 0 ? inst.Mem.Read(bagBase, 0x19560) : null;
        }

        public static int ContainerCount(byte[] bags, int bag)
        {
            if (!BagEnabled(bags, bag)) return 0;
            int n = 0;
            for (int s = 1; s < SLOT_COUNT; s++) // slot 0 only holds a placeholder
            {
                int so = bag * BAG_STRIDE + s * SLOT_STRIDE;
                if (so + 2 > bags.Length) break;
                if (bags[so] != 0 || bags[so + 1] != 0) n++;
            }
            return n;
        }

        /// <summary>Builds the 0x2C-byte InventoryItem image for one slot.</summary>
        public static byte[] BuildContainerItem(byte[] bags, int bag, int slot, bool requireEnabled = true)
        {
            var o = new byte[0x2C];
            if (requireEnabled && !BagEnabled(bags, bag)) return o;
            if (bag < 0 || bag >= BAG_COUNT || slot < 0 || slot >= SLOT_COUNT) return o;
            int so = bag * BAG_STRIDE + slot * SLOT_STRIDE;
            if (so + SLOT_STRIDE > bags.Length) return o;
            Array.Copy(bags, so, o, 0, 2);        // Id
            Array.Copy(bags, so + 2, o, 2, 2);    // Index
            Array.Copy(bags, so + 4, o, 4, 4);    // Count
            o[8] = bags[so + 0xC];                // Flag (low byte)
            Array.Copy(bags, so + 8, o, 0xC, 4);  // Price
            Array.Copy(bags, so + 0xD, o, 0x10, 0x18); // Extra (first 24 of 28 bytes)
            return o;
        }

        // ---------- equipment table ----------
        // 16 records x 0xC bytes: u16 bag @+0, u16 zero @+2, u16 slot @+4, u16 itemId @+6,
        // u16 zero @+8, u16 zero @+0xA; an all-zero record is an empty slot. Record N maps
        // to EquipmentSlot N (Main=0 .. Back=15). No stable pointer chain to the table was
        // found on the current client, so it is located by content-signature scan
        // (Engine.Native.FindEquipmentTable) and validated against the bag contents.
        // Live-verified 2026-11-14 (D:\Code\tmp\equiphunt4.txt): 15/15 records matched a
        // GearSwap export, including gear equipped straight out of a wardrobe bag.
        public const int EQUIP_COUNT = 16;
        public const int EQUIP_STRIDE = 0xC;
        public const int EQUIP_TABLE_SIZE = EQUIP_COUNT * EQUIP_STRIDE;

        public static void ParseEquipmentRecord(byte[] t, int i, out int bag, out int slot, out int id)
        {
            int o = i * EQUIP_STRIDE;
            bag = U16(t, o);
            slot = U16(t, o + 4);
            id = U16(t, o + 6);
        }

        // ---------- local buff expiry times ----------
        // Incoming 0x63 type 9 copies 0xC0 bytes to BUFF_BLOCK. The first 0x40
        // bytes are 32 u16 ids; the remaining 0x80 bytes are 32 u32 expiry
        // timestamps on the 60 Hz Vana'diel clock. Verified against the client UI
        // code and live Valor Minuet IV (buff 198) on PID 92524.
        public static byte[] ReadBuffBlock(Instance inst)
        {
            byte[] ready = inst.Mem.Read(inst.Mem.BuffReadyFlags, 1);
            if (ready == null || (ready[0] & 0x10) == 0) return null;
            return inst.Mem.Read(inst.Mem.BuffBlock, 0xC0);
        }

        public static EliteAPI.BuffTimeRemaining[] BuildBuffTimes(byte[] block, long unixSeconds)
        {
            if (block == null || block.Length < 0xC0) return null;
            uint nowTicks = unchecked((uint)((unixSeconds - 1009810800L) * 60L));
            var result = new System.Collections.Generic.List<EliteAPI.BuffTimeRemaining>(32);
            for (int i = 0; i < 32; i++)
            {
                uint timestamp = U32(block, 0x40 + i * 4);
                if (timestamp == 0) break;
                ushort id = U16(block, i * 2);
                if (id == 0xFF) continue;
                int ticks = unchecked((int)(timestamp - nowTicks));
                result.Add(new EliteAPI.BuffTimeRemaining
                {
                    BuffId = (short)id,
                    Seconds = Math.Max(0, ticks / 60),
                });
            }
            return result.ToArray();
        }

        // ---------- player info ----------
        /// <summary>Builds the 0x10E-byte PlayerInfo image from the LuaCore player struct.</summary>
        public static byte[] BuildPlayerInfo(byte[] pb)
        {
            var o = new byte[0x10E];
            if (pb == null || pb.Length < 0xA4) return o;
            Array.Copy(pb, 0x60, o, 0x00, 4);     // HPMax
            Array.Copy(pb, 0x6C, o, 0x04, 4);     // MPMax
            o[0x08] = pb[0x94];                   // MainJob
            o[0x09] = pb[0x98];                   // MainJobLevel
            o[0x0A] = pb[0x9C];                   // SubJob
            o[0x0B] = pb[0xA0];                   // SubJobLevel
            Array.Copy(pb, 0x1C, o, 0xCE, 0x40);  // Buffs short[32]
            return o;
        }

        // ---------- extended player info (stats/mods/atk/def/elements/skills) ----------
        /// <summary>
        /// Overlays the extended PlayerInfo fields from the live 0x438-byte struct at
        /// FFXiMain+STATS_BLOCK. Field map was extracted from v8's copy code by marker
        /// emulation (out+N holds the marker of struct word it was copied from).
        /// Validated by matching job bytes against the LuaCore player struct.
        /// </summary>
        public static void OverlayPlayerStats(byte[] o, byte[] pb, byte[] s)
        {
            if (o == null || o.Length < 0x10E || pb == null || s == null || s.Length < 0x438) return;
            if (s[0x08] != pb[0x94] || s[0x0A] != pb[0x9C]) return;   // not the same player / stale
            Array.Copy(s, 0x0C, o, 0x0C, 4);      // ExpCurrent/ExpNeeded
            Array.Copy(s, 0x10, o, 0x10, 0x1C);   // Stats + StatsModifiers (7+7 i16)
            Array.Copy(s, 0x2C, o, 0x2C, 4);      // Attack/Defense
            Array.Copy(s, 0x30, o, 0x30, 0x10);   // Elements (8 i16)
            Array.Copy(s, 0x40, o, 0x40, 6);      // Title/Rank/RankPoints
            o[0x46] = s[0x4C];                    // Nation
            o[0x47] = s[0x4D];                    // Residence
            Array.Copy(s, 0x46, o, 0x48, 4);      // Homepoint
            Array.Copy(s, 0x6C, o, 0x4C, 0x60);   // CombatSkills 48 x u16
            Array.Copy(s, 0xCC, o, 0xAC, 0x1E);   // CraftSkills 15 x u16
            Array.Copy(s, 0x1EE, o, 0xCA, 2);     // LimitPoints
            o[0xCC] = s[0x1F0];                   // MeritPoints (v8 used s+0xF0 - stale on current client)
            o[0xCD] = s[0x1F1];                   // LimitMode (best-guess: FFACE points cluster)
        }

        // ---------- party member output ----------
        /// <summary>Builds one 56-byte PartyMember image from a party record.</summary>
        public static void BuildPartyMember(byte[] block, int i, byte[] o, int outOff)
        {
            int rec = 0x04 + i * PARTY_RECORD;
            if (block == null || rec + PARTY_RECORD_USED > block.Length) return;
            o[outOff + 0] = block[rec];                 // Index
            o[outOff + 1] = (byte)i;                    // MemberNumber
            Array.Copy(block, rec + 2, o, outOff + 2, 18);   // Name
            Array.Copy(block, rec + 0x14, o, outOff + 0x14, 4);  // ID
            Array.Copy(block, rec + 0x18, o, outOff + 0x18, 4);  // TargetIndex
            Array.Copy(block, rec + 0x20, o, outOff + 0x1C, 4);  // CurrentHP
            Array.Copy(block, rec + 0x24, o, outOff + 0x20, 4);  // CurrentMP
            Array.Copy(block, rec + 0x28, o, outOff + 0x24, 4);  // CurrentTP
            o[outOff + 0x28] = block[rec + 0x2C];       // CurrentHPP
            o[outOff + 0x29] = block[rec + 0x2D];       // CurrentMPP
            Array.Copy(block, rec + 0x2E, o, outOff + 0x2A, 2);  // Zone
            Array.Copy(block, rec + 0x34, o, outOff + 0x2C, 4);  // FlagMask
            o[outOff + 0x30] = block[rec + 0x69];       // MainJob
            o[outOff + 0x31] = block[rec + 0x6A];       // MainJobLvl
            o[outOff + 0x32] = block[rec + 0x6B];       // SubJob
            o[outOff + 0x33] = block[rec + 0x6C];       // SubJobLvl
            o[outOff + 0x34] = block[rec + 0x76];       // Active
        }

        // ---------- autofollow ----------
        // State struct inline at gb+FOLLOW_STATE (verified live by toggling /follow):
        // flag byte +0x29 flips 1/0, targetId +0x08 gains 0x04000000 when inactive,
        // followIndex/followId at +0x20/+0x24 mirror targetIndex/targetId while active.
        // Destination struct inline at gb+FOLLOW_DEST tracks the auto-move waypoint
        // (followee position while following) as X/Y/Z floats at +0x0C/10/14.
        public static uint FollowStateAddr(Instance inst) { return inst.Mem.FxBase + Instance.FOLLOW_STATE; }
        public static uint FollowDestAddr(Instance inst) { return inst.Mem.FxBase + Instance.FOLLOW_DEST; }

        public static byte[] ReadFollowState(Instance inst)
        {
            return inst.Mem.Read(FollowStateAddr(inst), 0x30);
        }

        // ---------- entity setters ----------
        public static bool WriteEntityFloat(Instance inst, int index, int entOff, float value)
        {
            uint e = EntityPtr(inst, index);
            return e != 0 && inst.Mem.Write(e + (uint)entOff, BitConverter.GetBytes(value));
        }

        public static bool WriteEntityU32(Instance inst, int index, int entOff, uint value)
        {
            uint e = EntityPtr(inst, index);
            return e != 0 && inst.Mem.Write32(e + (uint)entOff, value);
        }

        public static bool WriteEntityU16(Instance inst, int index, int entOff, ushort value)
        {
            uint e = EntityPtr(inst, index);
            return e != 0 && inst.Mem.Write(e + (uint)entOff, BitConverter.GetBytes(value));
        }

        // The client copies an entity's position from its wrapper object (Q=*(E+0xA0)) into the
        // entity struct, so position writes go to the wrapper. See docs/maps.md, "Position setters".
        public const int WRAPPER_X = 0x34;
        public const int WRAPPER_Y = 0x38;
        public const int WRAPPER_Z = 0x3C;
        public const int WRAPPER_H = 0x48;
        private const int WRAPPER_ENTITY = 0x70;
        private const float MaxPositionLag = 5f;

        /// <summary>
        /// Writes one position float of an entity's wrapper object. The wrapper's neighbouring
        /// fields are list pointers, and overwriting one crashes the client, so nothing is written
        /// unless the wrapper points back to the entity and holds the entity's position.
        /// </summary>
        public static bool WritePositionFloat(Instance inst, int index, int wrapperOff, float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return false;
            uint e = EntityPtr(inst, index);
            if (e == 0) return false;
            uint q = inst.Mem.Read32(e + 0xA0);
            if (q == 0) return false;

            byte[] entity = inst.Mem.Read(e + 0x04, 12);
            byte[] wrapper = inst.Mem.Read(q, WRAPPER_ENTITY + 4);
            if (entity == null || wrapper == null) return false;
            if (BitConverter.ToUInt32(wrapper, WRAPPER_ENTITY) != e) return false;
            for (int i = 0; i < 12; i += 4)
            {
                float lag = BitConverter.ToSingle(wrapper, WRAPPER_X + i) - BitConverter.ToSingle(entity, i);
                if (!(Math.Abs(lag) <= MaxPositionLag)) return false; // also rejects NaN
            }

            return inst.Mem.Write(q + (uint)wrapperOff, BitConverter.GetBytes(value));
        }

        /// <summary>Reads a null-terminated string from the game into lpBuffer (zeroed first).</summary>
        public static bool ReadCString(Instance inst, uint addr, byte[] lpBuffer, int size)
        {
            if (inst == null || addr == 0 || lpBuffer == null || size <= 0) return false;
            Array.Clear(lpBuffer, 0, Math.Min(size, lpBuffer.Length));
            byte[] b = inst.Mem.Read(addr, 64);
            if (b == null) return false;
            int len = 0;
            while (len < b.Length && b[len] != 0) len++;
            if (len > size - 1) len = size - 1;
            if (len <= 0) return false;
            Array.Copy(b, lpBuffer, len);
            return true;
        }
    }
}
